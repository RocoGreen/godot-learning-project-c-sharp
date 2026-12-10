using System;
using System.Collections.Generic;
using Game.Libraries.CollisionMask;
using Godot;
using Godot.Collections;

namespace Game.Entities.Components;

[GlobalClass, Tool]
public partial class PlayablePlayerCameraComponent : Marker3D
{
    private PhysicsBody3D _playableBody;

    private float _followingSmoothness = 0.5f;

    private SpringArm3D _cameraPivotSpringArm;
    private Camera3D _camera3D;

    [ExportGroup("Dependencies From Playable Scene")]
    [Export]
    private PhysicsBody3D PlayableBody 
    { 
        get => _playableBody;
        
        set 
        {
            _playableBody = value;

            UpdateConfigurationWarnings();
        }
    }

    [ExportGroup("Dependencies From Component Scene")]
    [Export]
    private SpringArm3D CameraPivotSpringArm 
    {
        get => _cameraPivotSpringArm;
        
        set 
        {
            _cameraPivotSpringArm = value;

            UpdateConfigurationWarnings();
        }
    }
    [Export]
    private Camera3D Camera3D
    {
        get => _camera3D;
        
        set 
        {
            _camera3D = value;

            UpdateConfigurationWarnings();
        }
    }

    [ExportGroup("Settings")]
    [Export]
    private float FollowingSmoothness
    {
        get => _followingSmoothness;
        
        set 
        {
            _followingSmoothness = MathF.Max(0.0f, value);
        }
    }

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

        if (Camera3D is null | CameraPivotSpringArm is null)
        {
            return;
        }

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

    public override void _PhysicsProcess(double delta)
    {
        if (Engine.IsEditorHint()) return;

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
        Array<Rid> rayExclusionsByRid = null
    )
    {
        if (rayCollisionMask == 0)
        {
            rayCollisionMask = CollisionMaskLibrary.EntitiesAndObstacles;
        }

        rayExclusionsByRid ??= [];

        PhysicsDirectSpaceState3D spaceState = GetWorld3D().DirectSpaceState;
        
        var rayStart = Camera3D.GlobalPosition;
        var cameraForwardVector = -Camera3D.GlobalTransform.Basis.Z.Normalized();
        var rayLength = 1000.0f;
        var rayEnd = rayStart + (cameraForwardVector * rayLength);

        if (excludePlayableFromRay)
        {
            rayExclusionsByRid.Add(PlayableBody.GetRid());
        }
        
        var rayQuery = PhysicsRayQueryParameters3D.Create(
            from: rayStart,
            to: rayEnd,
            collisionMask: rayCollisionMask,
            exclude: rayExclusionsByRid
        );
        
        Dictionary rayInfo = spaceState.IntersectRay(rayQuery);
        
        return rayInfo;
    }

    public Godot.Vector3 GetPositionToPointAtAimDirection(
        bool fallbackOnly = false,
        uint rayCollisionMask = 0,
        bool excludePlayableFromRay = true,
        Array<Rid> rayExclusionsByRid = null
    )
    {
        if (rayCollisionMask == 0)
        {
            rayCollisionMask = CollisionMaskLibrary.EntitiesAndObstacles;
        }

        rayExclusionsByRid ??= [];

        var cameraForwardVector = -Camera3D.GlobalTransform.Basis.Z.Normalized();

        var positionToPointAtAimDirection = Camera3D.GlobalPosition + (cameraForwardVector * 1000.0f);

        if (!fallbackOnly)
        {
            Dictionary rayToHitObjectAimedAtInfo = RayToHitObjectAimedAt(
                rayCollisionMask, 
                excludePlayableFromRay, 
                rayExclusionsByRid
            );

            if (rayToHitObjectAimedAtInfo.ContainsKey("position")) {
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

        List<IEntity> entitiesInView = EntityVisibleOnScreenNotifierComponent
            .GetEntitiesVisibleOnScreen();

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
            
            if (candidateEntity.PositionAnchorHubComponent is null)
            {
                continue;
            }

            Marker3D candidateEntityModelCenterPositionAnchor = candidateEntityPositionAnchorHubComponent
                .ModelCenterAnchor;
            
            if (candidateEntityModelCenterPositionAnchor is null)
            {
                continue;
            }

            var cameraForwardVector = -Camera3D.GlobalTransform.Basis.Z.Normalized();

            var candidateEntityModelCenterPosition = candidateEntityModelCenterPositionAnchor
                .GlobalPosition;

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