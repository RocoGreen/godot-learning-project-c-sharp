using System.Collections.Generic;
using Game.Libraries.CollisionMask;
using Godot;

namespace Game.Entities.Components;

[GlobalClass, Tool]
public partial class EntityPositionAnchorHubComponent : Node3D
{
    private PhysicsBody3D _entityBody;
    
    private Marker3D _modelCenterAnchor;

    private Marker3D[] _anchorsToCheckIfEntityModelSeesAoE = [];

    [ExportGroup("Dependencies From Entity Scene")]
    [Export]
    private PhysicsBody3D EntityBody
    {
        get => _entityBody;

        set
        {
            _entityBody = value;

            UpdateConfigurationWarnings();
        }
    }
    
    [Export]
    public Marker3D ModelCenterAnchor {
        get => _modelCenterAnchor;

        private set
        {
            _modelCenterAnchor = value;

            if (!Engine.IsEditorHint()) return;

            UpdateConfigurationWarnings();
        } 
    }

    [Export]
    private Marker3D[] AnchorsToCheckIfEntityModelSeesAoE {
        get => _anchorsToCheckIfEntityModelSeesAoE;

        set
        {
            _anchorsToCheckIfEntityModelSeesAoE = value;

            if (!Engine.IsEditorHint()) return;

            UpdateConfigurationWarnings();
        } 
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

            if (ModelCenterAnchor is null)
            {
                GD.PushError("Property `ModelCenterAnchor` is null.");
            }

            if (AnchorsToCheckIfEntityModelSeesAoE is null)
            {
                GD.PushError("Property `AnchorsToCheckIfEntityModelSeesAoE` is null.");
            } 
            else if (AnchorsToCheckIfEntityModelSeesAoE.Length == 0) 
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

        if (AnchorsToCheckIfEntityModelSeesAoE is null)
        {
            warnings.Add("Property `AnchorsToCheckIfEntityModelSeesAoE` is null.");

        } 
        else if (AnchorsToCheckIfEntityModelSeesAoE.Length == 0) 
        {
            warnings.Add("Array property `AnchorsToCheckIfEntityModelSeesAoE` is empty.");
        }      

        return warnings.ToArray();
    }

    public bool IsAoEVisibleToEntityModel(Vector3 originPosition)
    {
        if (AnchorsToCheckIfEntityModelSeesAoE is null)
        {
            GD.PushError("Property `AnchorsToCheckIfEntityModelSeesAoE` is null.");
            return false;

        } 
        else if (AnchorsToCheckIfEntityModelSeesAoE.Length == 0) 
        {
            GD.PushError("Array property `AnchorsToCheckIfEntityModelSeesAoE` is empty.");
            return false;
        }

        var spaceState = GetWorld3D().DirectSpaceState;

        foreach (Marker3D anchor in AnchorsToCheckIfEntityModelSeesAoE)
        {
            if (anchor is null) 
            {
                GD.PushError("Local variable `anchor` is null.");
                continue;
            }

            var rayStart = anchor.GlobalPosition;
            var rayLength = rayStart.DistanceTo(originPosition) + 1.0f;
            var rayEnd = rayStart + (rayStart.DirectionTo(originPosition) * rayLength);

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