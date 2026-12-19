using Godot;
using Game.Entities.Components.Health;
using Game.Entities.Components;
using Godot.Collections;
using Game.Libraries.CollisionMask;
using Game.Utils;
using Game.Entities.Statuses.DamageBoost;
using Game.Entities.Statuses;
using System;

namespace Game.Entities.Playables.Mercy.Components.Weapons.Staff;

public enum BeamMode
{
    Healing,
    DamageBoost
}

[GlobalClass, Tool]
public partial class PlayableMercyStaffWeaponComponent : Node3D
{
    [ExportGroup("Dependencies from Mercy Scene")]
    [Export]
    private PlayableMercy PlayableMercy { get; set; }

    [ExportSubgroup("Components")]
    [Export]
    private PlayablePlayerCameraComponent PlayerCameraComponent { get; set; }

    [Export]
    private EntityHealthComponent HealthComponent { get; set; }

    [Export]
    private PlayableMercyWeaponsManagerComponent WeaponsManagerComponent { get; set; }

    [Export]
    private PlayableMercyUltimateComponent UltimateComponent { get; set; }

    [ExportGroup("Dependencies from Component Scene")]
    [Export]
    private MeshInstance3D MeshInstance { get; set; }

    [Export]
    private RayCast3D BeamTargetEntityFinderRayCast { get; set; }

    [Export]
    private Timer BeamLingerEffectTimer { get; set; }

    [Export]
    private Timer TimeToHoldWeaponTimer { get; set; }

    [Export(PropertyHint.NodeType, "DebugDraw3D")]
    private Node3D DebugDraw { get; set; }

    [ExportGroup("Weapon Settings")]
    [Export]
    private float TimeSecondsToHoldWeapon
    { 
        get => field; 

        set
        {
            field = Math.Max(value, 0.0f);
        }
    } = 0.5f;

    [ExportGroup("Beam Settings")]
    [Export]
    private float BeamRangeMeters 
    { 
        get => field; 

        set
        {
            field = Math.Max(value, 0.0f);
        }
    } = 15.0f;

    [Export(PropertyHint.Range, "0,100")]
    private byte BeamRangeIncreasePercentageWhenUlting 
    { 
        get => field; 

        set
        {
            field = Math.Clamp(value, (byte)0, (byte)100);
        }
    } = 100;

    [Export]
    private float BeamLingerEffectDurationSeconds 
    { 
        get => field; 

        set
        {
            field = Math.Max(value, 0.0f);
        }
    } = 1.3f;

    [ExportSubgroup("Healing Beam")]
    [Export]
    private float BeamHealingPerSecond 
    { 
        get => field; 

        set
        {
            field = Math.Max(value, 0.0f);
        }
    } = 55.0f;

    [Export]
    private float BeamHealingPerSecondWhenUlting 
    { 
        get => field; 

        set
        {
            field = Math.Max(value, 0.0f);
        }
    } = 65.0f;

    [ExportSubgroup("Damage Boost Beam")]
    [Export]
    private byte BeamDamageBoostPercentage 
    { 
        get => field; 

        set
        {
            field = Math.Clamp(value, (byte)0, (byte)100);
        }
    } = 30;

    public IEntity BeamTargetEntity { get; private set; }

    private bool Active { get; set; } = false;
    private BeamMode BeamMode { get; set; } = BeamMode.Healing;
    private EntityDamageBoostStatusRequest BeamTargetEntityDamageBoostStatusRequest { get; set; }

    private bool InHoldingWeaponProcess { get; set; } = false;

    [ExportGroup("Input Settings")]
    [Export(PropertyHint.InputName)]
    private StringName InputActionToStartHealBeam = new("primary_fire");

    [Export(PropertyHint.InputName)]
    private StringName InputActionToStartDamageBoostBeam = new("secondary_fire");
    
    public override void _Ready()
    {
        if (!Engine.IsEditorHint())
        {
            BeamTargetEntityFinderRayCast.AddException(PlayableMercy);

            BeamLingerEffectTimer.Timeout += OnBeamLingerEffectTimerTimeout;
        }

        MeshInstance.Hide();
        
        if (WeaponsManagerComponent.WeaponHeld is PlayableMercyWeapon.Staff)
        {
            Hold(true);
        }

        TimeToHoldWeaponTimer.Timeout += OnTimeToHoldWeaponTimerTimeout;

        WeaponsManagerComponent.SwappedToStaff += OnSwappedToStaffWeapon;
        WeaponsManagerComponent.SwappedToPistol += OnSwappedToPistolWeapon;
    }

    public override void _Process(double delta)
    {
        if (Engine.IsEditorHint())
        {
            return;
        }

        if (!Active)
        {
            return;
        }

        DisplayBeamVFX();
    }

    public override void _PhysicsProcess(double delta)
    {
        if (Engine.IsEditorHint())
        {
            return;
        }

        if (WeaponsManagerComponent.WeaponHeld is not PlayableMercyWeapon.Staff)
        {
            return;
        }

        if (InHoldingWeaponProcess)
        {
            return;
        }

        if (Active)
        {
            if (
                !Input.IsActionPressed(InputActionToStartHealBeam) 
                & 
                !Input.IsActionPressed(InputActionToStartDamageBoostBeam)
            )
            {
                EndAndReset();
                return;
            }

            if (IsSwitchFromDamageBoostToHealingBeamRequested())
            {
                StartHealingBeamToEntity(BeamTargetEntity, delta);
            }
            else if (IsSwitchFromHealingToDamageBoostBeamRequested())
            {
                StartDamageBoostToEntity(BeamTargetEntity);
            }
            else if (BeamMode is BeamMode.Healing)
            {
                HealBeamTarget(delta);
            }

            if (IsEntityVisibleAndInRange(BeamTargetEntity))
            {
                if (!BeamLingerEffectTimer.IsStopped())
                {
                    BeamLingerEffectTimer.Stop();
                }
            }
            else if (BeamLingerEffectTimer.IsStopped())
            {
                BeamLingerEffectTimer.Start(BeamLingerEffectDurationSeconds);
            }
        }
        else
        {
            if (Input.IsActionPressed(InputActionToStartHealBeam))
            {
                StartHealingBeamToEntityPlayerAimsAt(delta);
            }
            else if (Input.IsActionPressed(InputActionToStartDamageBoostBeam))
            {
                StartDamageBoostToEntityPlayerAimsAt();
            }
        }
    }

    private void Hold(bool skipTimeToHoldWeapon = false)
    {
        MeshInstance.Show();

        InHoldingWeaponProcess = true;

        if (!skipTimeToHoldWeapon)
        {
            TimeToHoldWeaponTimer.Start(TimeSecondsToHoldWeapon);
        }
        else
        {
            ContinueHoldingWeaponProcessAfterTimeToHold();
        }
    }

    private void ContinueHoldingWeaponProcessAfterTimeToHold()
    {
        InHoldingWeaponProcess = false;
    }

    private void Unhold()
    {
        if (!Engine.IsEditorHint())
        {
            EndAndReset();
        }
        
        MeshInstance.Hide();
    }

    private void EndAndReset()
    {
        if (Active & BeamMode is BeamMode.DamageBoost)
        {
            EndDamageBoostToBeamTarget();
        }

        Active = false;
        BeamTargetEntity = null;
    }

    private void StartHealingBeamToEntityPlayerAimsAt(double delta)
    {
        IEntity entityAimedAt = GetEntityPlayerAimsAt();
        
        if (entityAimedAt is null)
        {
            return;
        }

        if (!IsEntityVisibleAndInRange(entityAimedAt))
        {
            return;
        }
        
        StartHealingBeamToEntity(entityAimedAt, delta);
    }

    private void StartHealingBeamToEntity(IEntity entity, double delta)
    {
        if (Active & BeamMode is BeamMode.DamageBoost)
        {
            EndDamageBoostToBeamTarget();
        }

        if (!Active)
        {
            Active = true;
        }

        BeamTargetEntity = entity;
        BeamMode = BeamMode.Healing;

        HealBeamTarget(delta);
    }

    private void HealBeamTarget(double delta)
    {
        if (BeamTargetEntity.HealthComponent is null)
        {
            return;
        }
        
        float finalBeamHealingPerSecond = BeamHealingPerSecond;
        
        if (UltimateComponent.Activated)
        {
            finalBeamHealingPerSecond = BeamHealingPerSecondWhenUlting;
        }

        finalBeamHealingPerSecond *= (float)delta;

        var healingRequest = new EntityHealthHealingRequest(
            finalBeamHealingPerSecond,
            PlayableMercy,
            EntityHealthChangeRequesterSource.Placeholder
        );

        if (!BeamTargetEntity.HealthComponent.CanRequestHeal(healingRequest))
        {
            return;
        }
        
        BeamTargetEntity.HealthComponent.Heal(healingRequest);
    }

    private void StartDamageBoostToEntityPlayerAimsAt()
    {
        IEntity entityAimedAt = GetEntityPlayerAimsAt();
        
        if (entityAimedAt is null)
        {
            return;
        }

        if (!IsEntityVisibleAndInRange(entityAimedAt))
        {
            return;
        }

        StartDamageBoostToEntity(entityAimedAt);
    }

    private void StartDamageBoostToEntity(IEntity entity)
    {
        if (!Active)
        {
            Active = true;
        }

        BeamTargetEntity = entity;
        BeamMode = BeamMode.DamageBoost;

        if (entity.StatusReceiverHubComponent is null)
        {
            return;
        }

        var entityDamageBoostStatusReceiver = entity.StatusReceiverHubComponent.DamageBoostReceiver;

        if (entityDamageBoostStatusReceiver is null)
        {
            return;
        }

        var damageBoostRequest = new EntityDamageBoostStatusRequest(
            PlayableMercy,
            EntityStatusRequesterSource.Placeholder,
            BeamDamageBoostPercentage
        );

        entityDamageBoostStatusReceiver.AddStatusRequest(damageBoostRequest);
        BeamTargetEntityDamageBoostStatusRequest = damageBoostRequest;
    }

    private void EndDamageBoostToBeamTarget()
    {
        BeamTargetEntity.StatusReceiverHubComponent.DamageBoostReceiver.RemoveStatusRequest(
            BeamTargetEntityDamageBoostStatusRequest
        );

        BeamTargetEntityDamageBoostStatusRequest = null;
    }

    private bool IsEntityVisibleAndInRange(IEntity entity)
    {
        if (entity.PositionAnchorHubComponent is null)
        {
            return false;
        }

        if (entity.PositionAnchorHubComponent.ModelCenterAnchor is null)
        {
            return false;
        }

        Vector3 entityModelCenterGlobalPosition = entity
            .PositionAnchorHubComponent
            .ModelCenterAnchor
            .GlobalPosition;

        BeamTargetEntityFinderRayCast.LookAt(entityModelCenterGlobalPosition);

        float finalBeamRangeMeters = BeamRangeMeters;

        if (UltimateComponent.Activated)
        {
            finalBeamRangeMeters += NumberUtils.GetPercentageOfFloat(
                BeamRangeIncreasePercentageWhenUlting,
                finalBeamRangeMeters
            );
        }

        BeamTargetEntityFinderRayCast.TargetPosition = BeamTargetEntityFinderRayCast.TargetPosition with
            {
                Z = -finalBeamRangeMeters
            };

        BeamTargetEntityFinderRayCast.ForceRaycastUpdate();

        var entityVisibleAndInRange = false;

        while(BeamTargetEntityFinderRayCast.IsColliding())
        {
            GodotObject colliderObject = BeamTargetEntityFinderRayCast.GetCollider();

            if (colliderObject is not IEntity colliderEntity)
            {
                break;
            }
            else if (colliderEntity == entity)
            {
                entityVisibleAndInRange = true;
                break;
            }

            BeamTargetEntityFinderRayCast.AddException(colliderEntity.Body);
            BeamTargetEntityFinderRayCast.ForceRaycastUpdate();
        }

        BeamTargetEntityFinderRayCast.ClearExceptions();
        BeamTargetEntityFinderRayCast.AddException(PlayableMercy);
        
        return entityVisibleAndInRange;
    }

    private bool IsSwitchFromHealingToDamageBoostBeamRequested()
    {
        if (
            Input.IsActionPressed(InputActionToStartHealBeam) 
            & 
            Input.IsActionJustPressed(InputActionToStartDamageBoostBeam)
        )
        {
            return true;
        }

        if (
            BeamMode is BeamMode.Healing 
            & 
            Input.IsActionPressed(InputActionToStartDamageBoostBeam) 
            &
            !Input.IsActionPressed(InputActionToStartHealBeam)
        )
        {
            return true;
        }

        return false;
    }
    
    private bool IsSwitchFromDamageBoostToHealingBeamRequested()
    {
        if (
            Input.IsActionPressed(InputActionToStartDamageBoostBeam) 
            & 
            Input.IsActionJustPressed(InputActionToStartHealBeam)
        )
        {
            return true;
        }

        if (
            BeamMode is BeamMode.DamageBoost 
            & 
            Input.IsActionPressed(InputActionToStartHealBeam)
            &
            !Input.IsActionPressed(InputActionToStartDamageBoostBeam)
        )
        {
            return true;
        }

        return false;
    }

    private IEntity GetEntityPlayerAimsAt()
    {
        Dictionary rayToHitObjectAimedAtInfo = PlayerCameraComponent.RayToHitObjectAimedAt(
            CollisionMaskLibrary.EntitiesAndObstacles
        );

        if (!rayToHitObjectAimedAtInfo.ContainsKey("collider"))
        {
            return null;
        }

        rayToHitObjectAimedAtInfo.TryGetValue("collider", out Variant objectAimedAt);
        
        if (objectAimedAt.AsGodotObject() is not IEntity entityAimedAt)
        {
            return null;
        }
        
        return entityAimedAt;
    }

    private void DisplayBeamVFX()
    {
        if (BeamTargetEntity.PositionAnchorHubComponent is null)
        {
            return;
        }

        if (BeamTargetEntity.PositionAnchorHubComponent.ModelCenterAnchor is null)
        {
            return;
        }

        Vector3 entityModelCenterGlobalPosition = BeamTargetEntity
            .PositionAnchorHubComponent
            .ModelCenterAnchor
            .GlobalPosition;
        
        DebugDraw.Call(
            "draw_line",
            
            DebugDraw.Call("to_local", BeamTargetEntityFinderRayCast.GlobalPosition),
            DebugDraw.Call("to_local", entityModelCenterGlobalPosition),
            BeamMode is BeamMode.Healing ? Colors.Yellow : Colors.SkyBlue,
            3.0
        ); 
    }

    private void OnBeamLingerEffectTimerTimeout()
    {
        EndAndReset();
    }

    private void OnTimeToHoldWeaponTimerTimeout()
    {
        ContinueHoldingWeaponProcessAfterTimeToHold();
    }

    private void OnSwappedToStaffWeapon()
    {
        Hold();
    }

    private void OnSwappedToPistolWeapon()
    {
        Unhold();
    }
}
