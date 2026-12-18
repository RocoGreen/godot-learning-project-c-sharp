using System;
using System.Collections.Generic;
using Godot;

namespace Game.Entities.Components.Health;

[GlobalClass, Tool]
public partial class EntityHealthComponent : Node
{
    [Signal]
    public delegate void HealthChangedEventHandler(float oldHealth, float newHealth);

    [Signal]
    public delegate void HealedEventHandler(
        float finalAmount, float oldHealth, 
        float newHealth, EntityHealthHealingRequest request
    );
 
    [Signal]
    public delegate void DamagedEventHandler(
        float finalAmount, float oldHealth, 
        float newHealth, EntityHealthDamageRequest request
    );

    [ExportGroup("Health Settings")]
    [Export]
    public float CurrentHealth { 
        get => field;

        private set
        {
            field = Math.Max(value, 0.0f);
        }
    } = 100.0f;

    [Export]
    public float MaximumHealth { 
        get => field; 

        private set
        {
            field = Math.Max(value, 0.0f);
        }
    } = 200.0f;

    [ExportGroup("Dependencies From Entity Scene")]
    [Export]
    private PhysicsBody3D EntityBody
    {
        get;

        set
        {
            if (Engine.IsEditorHint() & value is not IEntity)
            {
                GD.PrintErr("Provided `PhysicsBody3D` is not an `IEntity`.");
                return;
            }

            field = value;
            UpdateConfigurationWarnings();
        }
    }

    public override void _EnterTree()
    {
        Healed += OnHealed;
        Damaged += OnDamaged;
    }

    public override void _Ready()
    {
        if (!Engine.IsEditorHint())
        {
            if (EntityBody is null)
            {
                GD.PushError("Property `EntityBody` is null.");
            }
            else if (EntityBody is not IEntity)
            {
                GD.PushError("Property `EntityBody` is not an `IEntity`.");
            }
        }

        if (EntityBody is IEntity entity)
        {
            entity.HealthComponent = this;
        }
    }

    public override string[] _GetConfigurationWarnings()
    {
        var editedSceneInEditorRootNode = EditorInterface.Singleton.GetEditedSceneRoot();
        List<string> warnings = [];

        if (editedSceneInEditorRootNode != this) 
        {
            if (EntityBody is null)
            {
                warnings.Add("Property `EntityBody` is null.");
            }
            else if (EntityBody is not IEntity)
            {
                warnings.Add("Property `EntityBody` is not an `IEntity`.");
            }
        }
        
        return warnings.ToArray();
    }

    public override void _ExitTree()
    {
        Healed -= OnHealed;
        Damaged -= OnDamaged;
    }

    public void Heal(EntityHealthHealingRequest byRequest)
    {
        if (!CanRequestHeal(byRequest)) 
        {
            return;
        }

        float oldHealth = CurrentHealth;
        float newHealth = Math.Clamp(CurrentHealth + byRequest.Amount, 0.0f, MaximumHealth);

        if (oldHealth == newHealth) 
        {
            GD.PushError("Local variables `oldHealth` and `newHealth` are equal.");
            return;
        }

        CurrentHealth = newHealth;

        float finalAmount = newHealth - oldHealth;

        EmitSignal(SignalName.HealthChanged, oldHealth, newHealth);
        EmitSignal(SignalName.Healed, finalAmount, oldHealth, newHealth, byRequest);
    }

    public void Damage(EntityHealthDamageRequest byRequest)
    {
        if (!CanRequestDamage(byRequest)) 
        {
            return;
        }

        float oldHealth = CurrentHealth;
        float newHealth = Math.Clamp(CurrentHealth - byRequest.Amount, 0.0f, MaximumHealth);

        if (oldHealth == newHealth) 
        {
            GD.PushError("Local variables `oldHealth` and `newHealth` are equal.");
            return;
        }

        CurrentHealth = newHealth;

        float finalAmount = oldHealth - newHealth;

        EmitSignal(SignalName.HealthChanged, oldHealth, newHealth);
        EmitSignal(SignalName.Damaged, finalAmount, oldHealth, newHealth, byRequest);
    }

    public bool CanRequestHeal(EntityHealthHealingRequest request)
    {
        if (request is null)
        {
            GD.PushError("Parameter `request` is null.");
            return false;
        }

        if (!request.IsValid())
        {
            GD.PushError("Parameter `request` is invalid.");
            return false;
        }

        if (EntityBody is null)
        {
            GD.PushError("Property `EntityBody` is null.");
            return false;
        }

        if (EntityBody is not IEntity entity)
        {
            GD.PushError("Property `EntityBody` is not an `IEntity`.");
            return false;
        }

        if (!request.HealAnyEntity & entity.IsEnemy(request.FromEntity)) 
        {
            return false;
        }

        if (IsHealthFull())
        {
            return false;
        }

        return true;
    }

    public bool CanRequestDamage(EntityHealthDamageRequest request)
    {
        if (request is null)
        {
            GD.PushError("Parameter `request` is null.");
            return false;
        }

        if (!request.IsValid())
        {
            GD.PushError("Parameter `request` is invalid.");
            return false;
        }

        if (EntityBody is null)
        {
            GD.PushError("Property `EntityBody` is null.");
            return false;
        }

        if (EntityBody is not IEntity entity)
        {
            GD.PushError("Property `EntityBody` is not an `IEntity`.");
            return false;
        }

        if (!request.DamageAnyEntity & entity.IsAlly(request.FromEntity))
        {
            return false;
        }

        if (IsHealthEmpty())
        {
            return false;
        }

        return true;
    }

    public bool IsHealthFull()
    {
        if (CurrentHealth >= MaximumHealth)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public bool IsHealthEmpty()
    {
        if (CurrentHealth <= 0.0f)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
    
    private void OnHealed(
        float finalAmount, float oldHealth, 
        float newHealth, EntityHealthHealingRequest request
    )
    {
        if (EntityBody is null)
        {
            GD.PushError("Property `EntityBody` is null.");
            return;
        }

        if (EntityBody is not IEntity entity)
        {
            GD.PushError("Property `EntityBody` is not an `IEntity`.");
            return;
        }

        GD.Print(
			"=== ENTITY HEALED DEBUG ===\n" +
			$"- Healer: {request.FromEntity.DebugName}\n" +
			$"- Receiver: {entity.DebugName}\n" +
			$"- Healing received: {finalAmount}\n" +
			$"- Current health: {CurrentHealth} / {MaximumHealth}\n\n"
	    );
    }

    private void OnDamaged(
        float finalAmount, float oldHealth, 
        float newHealth, EntityHealthDamageRequest request
    )
    {
        if (EntityBody is null)
        {
            GD.PushError("Property `EntityBody` is null.");
            return;
        }

        if (EntityBody is not IEntity entity)
        {
            GD.PushError("Property `EntityBody` is not an `IEntity`.");
            return;
        }

        GD.Print(
			"=== ENTITY DAMAGED DEBUG ===\n" +
			$"- Attacker: {request.FromEntity.DebugName}\n" +
			$"- Attacked: {entity.DebugName}\n" +
			$"- Damage taken: {finalAmount}\n" +
			$"- Current health: {CurrentHealth} / {MaximumHealth}\n\n"
	    );
    }
}
