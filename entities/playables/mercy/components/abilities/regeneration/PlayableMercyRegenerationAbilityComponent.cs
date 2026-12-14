using Game.Entities.Components.Health;
using Godot;

namespace Game.Entities.Playables.Mercy.Components;

[GlobalClass]
public partial class PlayableMercyRegenerationAbilityComponent : Node
{
    [ExportGroup("Dependencies from Mercy Scene")]
    [Export]
    private PlayableMercy PlayableMercy { get; set; }

    [Export]
    private EntityHealthComponent HealthComponent { get; set; }

    [Export]
    private PlayableMercyUltimateComponent UltimateComponent { get; set; }

    [ExportGroup("Dependencies from Component Scene")]
    [Export]
    private Timer StartWithDelayTimer { get; set; }

    [ExportGroup("Ability Settings")]
    [Export]
    private float HealingAmountPerSecond { get; set; } = 20.0f;

    [Export]
    private float TimeSecondsToActivate { get; set; } = 3.0f;

    private bool Active { get; set; } = false;

    public override void _Ready()
    {
        StartWithDelayTimer.Timeout += OnStartWithDelayTimerTimeout;
        HealthComponent.Damaged += OnDamaged;
    }

    public override void _Process(double delta)
    {
        if (UltimateComponent.Active & !HealthComponent.IsHealthFull())
        {
            ApplyHealing(delta);
            return;
        }

        if (Active)
        {
            if (!HealthComponent.IsHealthFull()) {
                ApplyHealing(delta);
            }
            else
            {
                Active = false;
            }
        }
        else if (StartWithDelayTimer.IsStopped() & !HealthComponent.IsHealthFull())
        {
            StartWithDelayTimer.Start(TimeSecondsToActivate);
        }
    }

    private void ApplyHealing(double delta)
    {
        var healthHealingRequest = new EntityHealthHealingRequest(
            HealingAmountPerSecond * (float)delta,
            PlayableMercy,
            new EntityHealthChangeRequesterSource()
        );

        if (!HealthComponent.CanRequestHeal(healthHealingRequest)) return;

        HealthComponent.Heal(healthHealingRequest);
    }

    private void OnDamaged(
        float finalAmount, float oldHealth, 
        float newHealth, EntityHealthDamageRequest request
    )
    {
        StartWithDelayTimer.Stop();

        Active = false;

        if (HealthComponent.IsHealthFull()) return;
        
        StartWithDelayTimer.Start(TimeSecondsToActivate);
    }

    private void OnStartWithDelayTimerTimeout()
    {
        if (HealthComponent.IsHealthFull()) return;

        Active = true;
    }
}
