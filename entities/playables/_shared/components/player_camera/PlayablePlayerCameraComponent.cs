using System;
using System.Collections.Generic;
using Game.Libraries.CollisionMask;
using Godot;
using Godot.Collections;

namespace Game.Entities.Components;

[GlobalClass, Tool]
public partial class PlayablePlayerCameraComponent : Marker3D
{
    [ExportGroup("Dependencies From Playable Scene")]
    [Export]
    private PhysicsBody3D PlayableBody 
    { 
        get;
        
        set 
        {
            if (Engine.IsEditorHint() & value is not IPlayable)
            {
                GD.PrintErr("Provided `PhysicsBody3D` is not an `IPlayable`.");
                return;
            }

            field = value;
            UpdateConfigurationWarnings();
        }
    }

    [ExportGroup("Dependencies From Component Scene")]
    [Export]
    private SpringArm3D CameraPivotSpringArm 
    {
        get => field;
        
        set 
        {
            field = value;
            UpdateConfigurationWarnings();
        }
    }
    [Export]
    private Camera3D Camera3D
    {
        get => field;
        
        set 
        {
            field = value;
            UpdateConfigurationWarnings();
        }
    }

    [ExportGroup("Settings")]
    [Export]
    private float FollowingSmoothness
    {
        get => field;
        
        set 
        {
            field = Math.Max(0.0f, value);
        }
    } = 0.5f;

    public override void _Ready()
    {
        if (!Engine.IsEditorHint())
        {
            if (PlayableBody is null)
            {
                GD.PushError("Property `PlayableBody` is null.");
            }
            else if (PlayableBody is not IPlayable)
            {
                GD.PushError("Property `PlayableBody` is not an `IPlayable`.");
            }

            if (Camera3D is null)
            {
                GD.PushError("Property `Camera3D` is null.");
            }

            if (CameraPivotSpringArm is null)
            {
                GD.PushError("Property `CameraPivotSpringArm` is null.");
            }
        }

        if (Camera3D is not null & CameraPivotSpringArm is not null)
        {
            if (Engine.IsEditorHint())
            {
                CameraPivotSpringArm.TopLevel = false;
                CameraPivotSpringArm.GlobalTransform = GlobalTransform;
            } 
            else 
            {
                CameraPivotSpringArm.AddExcludedObject(PlayableBody.GetRid());
            }
        } 
    }

    public override void _PhysicsProcess(double delta)
    {
        if (Engine.IsEditorHint())
        {
            return;
        }

        CameraPivotSpringArm.GlobalTransform = CameraPivotSpringArm.GlobalTransform.InterpolateWith(
            GlobalTransform,
            FollowingSmoothness
        );
    }

    public override string[] _GetConfigurationWarnings()
    {
        var editedSceneInEditorRootNode = EditorInterface.Singleton.GetEditedSceneRoot();
        List<string> warnings = [];

        if (editedSceneInEditorRootNode != this) 
        {
            if (PlayableBody is null)
            {
                warnings.Add("Property `PlayableBody` is null.");
            }
            else if (PlayableBody is not IPlayable)
            {
                warnings.Add("Property `PlayableBody` is not an `IPlayable`.");
            }
        }
            
        if (Camera3D is null)
        {
            warnings.Add("Property `Camera3D` is null.");
        }

        if (CameraPivotSpringArm is null)
        {
            warnings.Add("Property `CameraPivotSpringArm` is null.");
        }
        
        return warnings.ToArray();
    }

    public Dictionary RayToHitObjectAimedAt(
        uint rayCollisionMask = 0,
        bool excludePlayableFromRay = true,
        Array<Rid> rayExclusionsByObjectRid = null
    )
    {
        if (rayCollisionMask == 0)
        {
            rayCollisionMask = CollisionMaskLibrary.EntitiesAndObstacles;
        }

        rayExclusionsByObjectRid ??= [];

        PhysicsDirectSpaceState3D spaceState = GetWorld3D().DirectSpaceState;
        
        Vector3 rayStart = Camera3D.GlobalPosition;
        var cameraForwardVector = -Camera3D.GlobalTransform.Basis.Z.Normalized();
        var rayLength = 1000.0f;
        Vector3 rayEnd = rayStart + (cameraForwardVector * rayLength);

        if (excludePlayableFromRay)
        {
            rayExclusionsByObjectRid.Add(PlayableBody.GetRid());
        }
        
        var rayQuery = PhysicsRayQueryParameters3D.Create(
            rayStart,
            rayEnd,
            rayCollisionMask,
            rayExclusionsByObjectRid
        );
        
        Dictionary rayInfo = spaceState.IntersectRay(rayQuery);
        
        return rayInfo;
    }

    public Vector3 GetPositionToPointAtAimDirection(
        bool fallbackOnly = false,
        uint rayCollisionMask = 0,
        bool excludePlayableFromRay = true,
        Array<Rid> rayExclusionsByObjectRid = null
    )
    {
        if (rayCollisionMask == 0)
        {
            rayCollisionMask = CollisionMaskLibrary.EntitiesAndObstacles;
        }

        rayExclusionsByObjectRid ??= [];

        var cameraForwardVector = -Camera3D.GlobalTransform.Basis.Z.Normalized();

        Vector3 positionToPointAtAimDirection = 
            Camera3D.GlobalPosition + (cameraForwardVector * 1000.0f);

        if (!fallbackOnly)
        {
            Dictionary rayToHitObjectAimedAtInfo = RayToHitObjectAimedAt(
                rayCollisionMask, 
                excludePlayableFromRay, 
                rayExclusionsByObjectRid
            );

            if (rayToHitObjectAimedAtInfo.ContainsKey("position")) 
            {
                rayToHitObjectAimedAtInfo.TryGetValue("position", out var rayCollisionPoint);

                positionToPointAtAimDirection = rayCollisionPoint.AsVector3();
            }
        }

        return positionToPointAtAimDirection;
    }

    public IEntity GetEntityClosestToViewCenter(
        float maximumAngleDegrees = 180.0f,
        bool excludePlayable = true,
        List<IEntity> excludedEntities = null
    )
    {
        maximumAngleDegrees = Math.Clamp(maximumAngleDegrees, 0.0f, 180.0f);

        excludedEntities ??= [];

        IEntity closestEntity = null;
        float dotProductOfViewCenterAndClosestEntity = -1.0f;

        List<IEntity> entitiesInView = EntityVisibleOnScreenNotifierComponent.EntitiesVisibleOnScreen;

        foreach (IEntity candidateEntity in entitiesInView)
        {
            if (excludePlayable & candidateEntity == PlayableBody)
            {
                continue;
            }

            if (excludedEntities.Contains(candidateEntity))
            {
                continue;
            }

            var candidateEntityPositionAnchorHubComponent = candidateEntity.PositionAnchorHubComponent;
            
            if (candidateEntityPositionAnchorHubComponent is null)
            {
                continue;
            }

            var candidateEntityModelCenterPositionAnchorMarker3D = 
                candidateEntityPositionAnchorHubComponent.ModelCenterAnchor;
            
            if (candidateEntityModelCenterPositionAnchorMarker3D is null)
            {
                continue;
            }

            var cameraForwardVector = -Camera3D.GlobalTransform.Basis.Z.Normalized();

            var candidateEntityModelCenterPosition = 
                candidateEntityModelCenterPositionAnchorMarker3D.GlobalPosition;

            float dotProductOfViewCenterAndCandidateEntity = cameraForwardVector.Dot(
                Camera3D.GlobalPosition.DirectionTo(candidateEntityModelCenterPosition)
            );

            var maximumAngleRadians = Mathf.DegToRad(maximumAngleDegrees);

            if (dotProductOfViewCenterAndCandidateEntity < MathF.Cos(maximumAngleRadians))
            {
                continue;
            }

            if (dotProductOfViewCenterAndCandidateEntity < dotProductOfViewCenterAndClosestEntity)
            {
                continue;
            }
            
            closestEntity = candidateEntity;
            dotProductOfViewCenterAndClosestEntity = dotProductOfViewCenterAndCandidateEntity;
        }
        
        return closestEntity;
    }
}