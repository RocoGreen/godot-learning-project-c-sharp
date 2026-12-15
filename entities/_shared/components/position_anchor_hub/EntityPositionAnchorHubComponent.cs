using System.Collections.Generic;
using Game.Libraries.CollisionMask;
using Godot;

namespace Game.Entities.Components;

[GlobalClass, Tool]
public partial class EntityPositionAnchorHubComponent : Node3D
{
    [ExportGroup("Dependencies From Entity Scene")]
    [Export]
    private PhysicsBody3D EntityBody
    {
        get => field;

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
    
    [Export]
    public Marker3D ModelCenterAnchor {
        get => field;

        private set
        {
            field = value;
            UpdateConfigurationWarnings();
        } 
    }

    [Export]
    private Marker3D[] AnchorsToCheckIfEntityModelSeesAoE {
        get => field;

        set
        {
            if (value is not null)
            {
                field = value;
            }
            else
            {
                field = [];
            }

            UpdateConfigurationWarnings();
        } 
    } = [];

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

            if (ModelCenterAnchor is null)
            {
                GD.PushError("Property `ModelCenterAnchor` is null.");
            }

            if (AnchorsToCheckIfEntityModelSeesAoE.Length == 0) 
            {
                GD.PushError("Array property `AnchorsToCheckIfEntityModelSeesAoE` is empty.");
            }
        }

        if (EntityBody is IEntity entity)
        {
            entity.PositionAnchorHubComponent = this;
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

        if (ModelCenterAnchor is null)
        {
            warnings.Add("Property `ModelCenterAnchor` is null.");
        }

        if (AnchorsToCheckIfEntityModelSeesAoE.Length == 0) 
        {
            warnings.Add("Array property `AnchorsToCheckIfEntityModelSeesAoE` is empty.");
        }      

        return warnings.ToArray();
    }

    public bool IsAoEVisibleToEntityModel(Vector3 originPosition)
    {
        if (AnchorsToCheckIfEntityModelSeesAoE.Length == 0) 
        {
            GD.PushError("Array property `AnchorsToCheckIfEntityModelSeesAoE` is empty.");
            return false;
        }

        PhysicsDirectSpaceState3D spaceState = GetWorld3D().DirectSpaceState;

        foreach (Marker3D anchor in AnchorsToCheckIfEntityModelSeesAoE)
        {
            if (anchor is null) 
            {
                GD.PushError("Local variable `anchor` is null.");
                continue;
            }

            Vector3 rayStart = anchor.GlobalPosition;
            float rayLength = rayStart.DistanceTo(originPosition) + 1.0f;
            Vector3 rayEnd = rayStart + (rayStart.DirectionTo(originPosition) * rayLength);

            var rayQuery = PhysicsRayQueryParameters3D.Create(
                rayStart,
                rayEnd,
                CollisionMaskLibrary.Entities
            );

            if (rayQuery is null) 
            {
                GD.PushError("Local variable `rayQuery` is null.");
                continue;
            }

            Godot.Collections.Dictionary rayResults = spaceState.IntersectRay(rayQuery);

            if (rayResults.Count == 0) 
            {
                return true;
            }
        }

        return false;
    }
}