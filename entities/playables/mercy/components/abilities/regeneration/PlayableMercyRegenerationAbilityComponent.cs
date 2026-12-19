using Game.Entities.Components.Health;
using Godot;

namespace Game.Entities.Playables.Mercy.Components.Abilities;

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
    private Timer ActivationTimeTimer { get; set; }

    [ExportGroup("Ability Settings")]
    [Export]
    private float HealingAmountPerSecond { get; set; } = 20.0f;

    [Export]
    private float TimeInSecondsToActivate { get; set; } = 3.0f;

    private bool Activating { get; set; } = false;
    private bool Activated { get; set; } = false;

    public override void _Ready()
    {
        ActivationTimeTimer.Timeout += OnActivationTimeTimerTimeout;
        HealthComponent.Damaged += OnDamaged;
    }

    public override void _Process(double delta)
    {
        if (UltimateComponent.Activated & !HealthComponent.IsHealthFull())
        {
            ApplyHealing(delta);
            return;
        }

        if (Activated)
        {
            if (!HealthComponent.IsHealthFull()) {
                ApplyHealing(delta);
            }
            else
            {
                Deactivate();
            }
        }
        else if (!Activating)
        {
            Activate();
        }
    }

    private void ApplyHealing(double delta)
    {
        var healthHealingRequest = new EntityHealthHealingRequest(
            HealingAmountPerSecond * (float)delta,
            PlayableMercy,
            new EntityHealthChangeRequesterSource()
        );

        if (!HealthComponent.CanRequestHeal(healthHealingRequest)) 
        {
            return;
        }

        HealthComponent.Heal(healthHealingRequest);
    }

    private void Activate()
    {
        if (HealthComponent.IsHealthFull()) 
        {
            return;
        }

        Activating = true;
        ActivationTimeTimer.Start(TimeInSecondsToActivate);
    }

    private void ContinueActivationAfterActivationTime()
    {
        Activating = false;
        Activated = true;
    }

    private void StopActivation()
    {
        if (!ActivationTimeTimer.IsStopped())
        {
            ActivationTimeTimer.Stop();
        }
        
        Activating = false;
    }

    private void Deactivate()
    {
        Activated = false;
    }

    private void OnDamaged(
        float finalAmount, float oldHealth, 
        float newHealth, EntityHealthDamageRequest request
    )
    {
        if (Activated)
        {
            Deactivate();
        }
        else if (Activating)
        {
            StopActivation();
        }
        
        Activate();
    }

    private void OnActivationTimeTimerTimeout()
    {
        ContinueActivationAfterActivationTime();
    }
}
