using System.Collections.Generic;
using Game.Entities.Statuses.DamageBoost;
using Godot;

namespace Game.Entities.Components;

[GlobalClass, Tool]
public partial class EntityStatusReceiverHubComponent : Node
{
    private PhysicsBody3D _entityBody;

    private EntityDamageBoostStatusReceiver _damageBoostReceiver;
    
    [ExportGroup("Dependencies From Entity Scene")]
    [Export]
    public PhysicsBody3D EntityBody
    {
        get => _entityBody;

        private set
        {
            _entityBody = value;

            UpdateConfigurationWarnings();
        }
    }
    
    [ExportGroup("Dependencies From Component Scene")]
    [ExportSubgroup("Receivers")]
    [Export]
    public EntityDamageBoostStatusReceiver DamageBoostReceiver { 
        get => _damageBoostReceiver;
        
        private set
        {
            _damageBoostReceiver = value;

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

            if (DamageBoostReceiver is null)
            {
                GD.PushError("Property `DamageBoostReceiver` is null.");
            }
        }

        if (EntityBody is IEntity entity)
        {
            entity.StatusReceiverHubComponent = this;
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
        
        if (DamageBoostReceiver is null)
        {
            warnings.Add("Property `DamageBoostReceiver` is null.");
        }
        
        return warnings.ToArray();
    }
}
