using System;
using System.Collections.Generic;
using Godot;

namespace Game.Entities.Components.Health;

[GlobalClass, Tool]
public partial class EntityHealthComponent : Node
{
    [Signal]
    public delegate void HealthChangedEventHandler(EntityHealthChangeInfo healthChangeInfo);

    [Signal]
    public delegate void HealedEventHandler(EntityHealthHealInfo healthHealInfo);
 
    [Signal]
    public delegate void DamagedEventHandler(EntityHealthDamageInfo healthDamageInfo);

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

    public bool Heal(EntityHealthHealRequest byRequest)
    {
        if (EntityBody is not IEntity entity)
        {
            GD.PushError("Property `EntityBody` is not an `IEntity`.");
            return false;
        }

        if (!CanRequestHeal(byRequest)) 
        {
            return false;
        }

        float oldHealth = CurrentHealth;
        float newHealth = Math.Clamp(CurrentHealth + byRequest.Amount, 0.0f, MaximumHealth);

        if (oldHealth == newHealth) 
        {
            GD.PushError("Local variables `oldHealth` and `newHealth` are equal.");
            return false;
        }

        CurrentHealth = newHealth;

        float finalAmount = newHealth - oldHealth;

        var healthHealInfo = new EntityHealthHealInfo(
            entity,
            finalAmount,
            oldHealth,
            newHealth,
            byRequest
        );

        EmitSignal(SignalName.HealthChanged, healthHealInfo);
        EmitSignal(SignalName.Healed, healthHealInfo);
        
        return true;
    }

    public bool Damage(EntityHealthDamageRequest byRequest)
    {
        if (EntityBody is not IEntity entity)
        {
            GD.PushError("Property `EntityBody` is not an `IEntity`.");
            return false;
        }

        if (!CanRequestDamage(byRequest)) 
        {
            return false;
        }

        float oldHealth = CurrentHealth;
        float newHealth = Math.Clamp(CurrentHealth - byRequest.Amount, 0.0f, MaximumHealth);

        if (oldHealth == newHealth) 
        {
            GD.PushError("Local variables `oldHealth` and `newHealth` are equal.");
            return false;
        }

        CurrentHealth = newHealth;

        float finalAmount = oldHealth - newHealth;

        var healthDamageInfo = new EntityHealthDamageInfo(
            entity,
            finalAmount,
            oldHealth,
            newHealth,
            byRequest
        );

        EmitSignal(SignalName.HealthChanged, healthDamageInfo);
        EmitSignal(SignalName.Damaged, healthDamageInfo);
        
        return true;
    }

    public bool CanRequestHeal(EntityHealthHealRequest request)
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
    
    private void OnHealed(EntityHealthHealInfo healthHealInfo)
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
			$"- Healer: {healthHealInfo.ByRequest.FromEntity.DebugName}\n" +
			$"- Receiver: {entity.DebugName}\n" +
			$"- Healing received: {healthHealInfo.FinalAmount}\n" +
			$"- Current health: {CurrentHealth} / {MaximumHealth}\n\n"
	    );
    }

    private void OnDamaged(EntityHealthDamageInfo healthDamageInfo)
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
			$"- Attacker: {healthDamageInfo.ByRequest.FromEntity.DebugName}\n" +
			$"- Attacked: {entity.DebugName}\n" +
			$"- Damage taken: {healthDamageInfo.FinalAmount}\n" +
			$"- Current health: {CurrentHealth} / {MaximumHealth}\n\n"
	    );
    }
}
