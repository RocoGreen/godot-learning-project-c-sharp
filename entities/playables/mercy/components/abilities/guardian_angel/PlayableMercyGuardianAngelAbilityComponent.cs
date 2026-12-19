using Game.Entities.Components;
using Game.Entities.Playables.Mercy.Components.Weapons.Staff;
using Game.Libraries.CollisionMask;
using Game.RequestSystem;
using Game.Utils;
using Godot;
using Godot.Collections;

namespace Game.Entities.Playables.Mercy.Components.Abilities;

public partial class PlayableMercyGuardianAngelAbilityComponent : Node
{
    [ExportGroup("Dependencies from Mercy Scene")]
    [Export]
    private PlayableMercy PlayableMercy { get; set; }

    [ExportSubgroup("Components")]
    [Export]
    private PlayablePlayerCameraComponent PlayerCameraComponent { get; set; }

    [Export]
    private PlayableCharacterBodyUtilsComponent CharacterBodyUtilsComponent { get; set; }

    [Export]
    private PlayableMercyStaffWeaponComponent StaffWeaponComponent { get; set; }

    [Export]
    private PlayableMercyUltimateComponent UltimateComponent { get; set; }

    [ExportGroup("Dependencies from Component Scene")]
    [Export]
    private RayCast3D TargetFinderRayCast { get; set; }

    [ExportGroup("Ability Settings")]
    [ExportSubgroup("Target Finder")]
    [Export]
    private float TargetFinderMaximumRangeMeters { get; set; } = 30.0f;

    [Export]
    private byte TargetFinderMaximumRangeIncreasePercentageWhenUlting { get; set; } = 100;

    [ExportSubgroup("Flying To Target")]
    [Export]
    private float FlyingToTargetTravelSpeedMeters { get; set; } = 30.0f;

    [Export]
    private float FlyingToTargetTravelSpeedMetersWhenUlting { get; set; } = 40.0f;

    [Export]
    private float EndIfDistanceToTargetOfFlyingToTargetIsLessThanMeters { get; set; } = 4.0f;

    [ExportSubgroup("Slingshot")]
    [Export]
    private float ImpulseForceMetersOfSlingshot { get; set; } = 50.0f;

    [Export]
    private float EndIfRemainingImpulseForceMetersOfSlingshotIsLessThanMeters { get; set; } = 2.0f;

    [ExportSubgroup("Super Jump")]
    [Export]
    private float ImpulseForceMetersOfSuperJump { get; set; } = 50.0f;

    [Export]
    private float EndIfRemainingImpulseForceMetersOfSuperJumpIsLessThanMeters { get; set; } = 2.0f;

    [ExportSubgroup("Input Actions")]
    [Export(PropertyHint.InputName)]
    private StringName AbilityInputAction { get; set; } = new("ability_1");

    private bool Active { get; set; } = false;

    private bool FindingATarget { get; set; } = false;
    
    private bool FlyingToATarget { get; set; } = false;
    private Vector3 GlobalPositionToFlyTo { get; set; } = Vector3.Zero;

    private Request CharacterBodyUtilsDisableRequest { get; set; } = new();

    private bool Slingshotting { get; set; } = false;
    private bool SuperJumping { get; set; } = false;

    public override void _Ready()
    {
        UltimateComponent.Starting += OnUltimateStarting;
    }

    public override void _PhysicsProcess(double delta)
    {
        if (Engine.IsEditorHint())
        {
            return;
        }

        bool abilityGotReset = HandleResetters();

        if (abilityGotReset)
        {
            return;
        }

        bool somethingGotStarted = HandleStarters();

        if (somethingGotStarted)
        {
            return;
        }

        HandleHandlers(delta);
    }

    private bool HandleResetters()
    {
        var abilityGotReset = false;

        if (Active & Input.IsActionJustPressed(AbilityInputAction))
        {
            EndAndReset();
            abilityGotReset = true;
        }
        else if (FindingATarget & !Input.IsActionPressed(AbilityInputAction))
        {
            EndAndReset();
            abilityGotReset = true;
        }
        
        return abilityGotReset;
    }

    private bool HandleStarters()
    {
        bool somethingGotStarted = false;

        if (FlyingToATarget)
        {
            if (Input.IsActionJustPressed("jump"))
            {
                FlyingToATarget = false;

                StartSlingshot();
                somethingGotStarted = true;
            }
            else if (Input.IsActionPressed("crouch"))
            {
                FlyingToATarget = false;

                StartSuperJump();
                somethingGotStarted = true;
            }
        }
        else if (
            Input.IsActionJustPressed(AbilityInputAction)
            |
            (Input.IsActionPressed(AbilityInputAction) & UltimateComponent.Activating)
        )
        {
            Active = true;

            StartTargetFinding();
            somethingGotStarted = true;
        }
        
        return somethingGotStarted;
    }

    private void HandleHandlers(double delta)
    {
        if (FindingATarget)
        {
            HandleTargetFinding();
        }
        else if (FlyingToATarget)
        {
            HandleFlyingToTarget();
        }
        else if (Slingshotting)
        {
            HandleSlingshot(delta);
        }
        else if (SuperJumping)
        {
            HandleSuperJump(delta);
        }
    }

    private void StartTargetFinding()
    {
        FindingATarget = true;
        HandleTargetFinding();
    }

    private void HandleTargetFinding()
    {
        if (UltimateComponent.Activating)
        {
            return;
        }

        IEntity targetEntity = null;
        IEntity entityPlayerAimsAt = GetEntityPlayerAimsAt();

        if (entityPlayerAimsAt is not null)
        {
            targetEntity = entityPlayerAimsAt;
        }
        else if (StaffWeaponComponent.BeamTargetEntity is not null)
        {
            targetEntity = StaffWeaponComponent.BeamTargetEntity;
        }

        if (targetEntity is null)
        {
            return;
        }
        else if (targetEntity == StaffWeaponComponent.BeamTargetEntity)
        {
            TargetFinderRayCast.CollisionMask = CollisionMaskLibrary.Entities;

            TargetFinderRayCast.TargetPosition = TargetFinderRayCast.TargetPosition with 
                {
                    Z = -1000.0f
                };
        }
        else
        {
            TargetFinderRayCast.CollisionMask = CollisionMaskLibrary.EntitiesAndObstacles;

            float finalTargetFinderMaximumRangeMeters = TargetFinderMaximumRangeMeters;

            if (UltimateComponent.Activated)
            {
                finalTargetFinderMaximumRangeMeters += NumberUtils.GetPercentageOfFloat(
                    TargetFinderMaximumRangeIncreasePercentageWhenUlting,
                    finalTargetFinderMaximumRangeMeters
                );
            }

            TargetFinderRayCast.TargetPosition = TargetFinderRayCast.TargetPosition with 
                {
                    Z = -finalTargetFinderMaximumRangeMeters
                };
        }

        TargetFinderRayCast.LookAtFromPosition(
            PlayableMercy.GlobalPosition,
            targetEntity.Body.GlobalPosition
        );

        TargetFinderRayCast.ForceRaycastUpdate();

        var foundNewGlobalPositionToFlyTo = false;
        Vector3 newGlobalPositionToFlyTo = Vector3.Zero;

        while(TargetFinderRayCast.IsColliding())
        {
            GodotObject colliderObject = TargetFinderRayCast.GetCollider();

            if (colliderObject is not IEntity colliderEntity)
            {
                if (TargetFinderRayCast.CollisionMask == CollisionMaskLibrary.Entities)
                {
                    GD.PushError(
                        "A non-entity (`IEntity`) object having `entities` " +
                        "layer in it's collision layer has been found."
                    );
                }
                break;
            }
            else if (colliderEntity == targetEntity)
            {
                foundNewGlobalPositionToFlyTo = true;
                newGlobalPositionToFlyTo = TargetFinderRayCast.GetCollisionPoint();
                break;
            }

            TargetFinderRayCast.AddException(colliderEntity.Body);
            TargetFinderRayCast.ForceRaycastUpdate();
        }

        TargetFinderRayCast.ClearExceptions();
        TargetFinderRayCast.AddException(PlayableMercy);

        if (foundNewGlobalPositionToFlyTo)
        {
            FindingATarget = false;
            StartFlyingToTarget(newGlobalPositionToFlyTo);
        }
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

    private void StartFlyingToTarget(Vector3 newGlobalPositionToFlyTo)
    {
        CharacterBodyUtilsComponent.DisableRequestsHandler.AddRequest(
            CharacterBodyUtilsDisableRequest
        );

        GlobalPositionToFlyTo = newGlobalPositionToFlyTo;

        HandleFlyingToTarget();
        FlyingToATarget = true;
    }

    private void HandleFlyingToTarget()
    {
        if (
            PlayableMercy.GlobalPosition.DistanceTo(GlobalPositionToFlyTo) 
            <= 
            EndIfDistanceToTargetOfFlyingToTargetIsLessThanMeters
        )
        {
            EndAndReset();
        }
        else
        {
            float finalFlyingSpeedMeters = FlyingToTargetTravelSpeedMeters;

            if (UltimateComponent.Activated)
            {
                finalFlyingSpeedMeters = FlyingToTargetTravelSpeedMetersWhenUlting;
            }
            
            PlayableMercy.Velocity = PlayableMercy
                .GlobalPosition
                .DirectionTo(GlobalPositionToFlyTo) 
                * finalFlyingSpeedMeters;
            
            PlayableMercy.MoveAndSlide();
        }
    }

    private void StartSlingshot()
    {
        Vector3 PlayableMercyForwardVector = -PlayableMercy.GlobalBasis.Z.Normalized();

        PlayableMercy.Velocity = PlayableMercyForwardVector * ImpulseForceMetersOfSlingshot;
        PlayableMercy.MoveAndSlide();

        Slingshotting = true;
    }

    private void HandleSlingshot(double delta)
    {
        PlayableMercy.Velocity = PlayableMercy.Velocity.MoveToward(
            Vector3.Zero, 
            ImpulseForceMetersOfSlingshot * (float)delta
        );

        PlayableMercy.MoveAndSlide();

        if (
            PlayableMercy.Velocity.Length() 
            <=
            EndIfRemainingImpulseForceMetersOfSlingshotIsLessThanMeters
        )
        {
            EndAndReset();
        }
    }

    private void StartSuperJump()
    {
        PlayableMercy.Velocity = Vector3.Zero;
        PlayableMercy.Velocity = PlayableMercy.Velocity with
            {
                Y = ImpulseForceMetersOfSuperJump
            };
        
        PlayableMercy.MoveAndSlide();
        SuperJumping = true;

        GD.Print("Super jumping!");
    }

    private void HandleSuperJump(double delta)
    {
        PlayableMercy.Velocity = PlayableMercy.Velocity.MoveToward(
            Vector3.Zero, 
            ImpulseForceMetersOfSuperJump * (float)delta
        );

        PlayableMercy.MoveAndSlide();

        if (
            PlayableMercy.Velocity.Length() 
            <=
            EndIfRemainingImpulseForceMetersOfSuperJumpIsLessThanMeters
        )
        {
            EndAndReset();
        }
    }
    
    private void EndAndReset()
    {
        Active = false;
        FindingATarget = false;
        FlyingToATarget = false;
        Slingshotting = false;
        SuperJumping = false;
        
        GlobalPositionToFlyTo = Vector3.Zero;

        if (CharacterBodyUtilsComponent.DisableRequestsHandler.Requests.Contains(CharacterBodyUtilsDisableRequest))
        {
            CharacterBodyUtilsComponent.DisableRequestsHandler.RemoveRequest(
                CharacterBodyUtilsDisableRequest
            );
        }
    }

    private void OnUltimateStarting()
    {
        EndAndReset();
    }
}
