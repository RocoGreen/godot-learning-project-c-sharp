using System.Collections.Generic;
using Game.Entities.Components;
using Game.Entities.Components.Health;
using Godot;

namespace Game.Entities;

[Tool]
public partial class PlayableTemplate : CharacterBody3D, IPlayable
{
    public PhysicsBody3D Body => this;
    public CharacterBody3D CharacterBody => this;

    public EntityHealthComponent HealthComponent { get; set; }

    public EntityPositionAnchorHubComponent PositionAnchorHubComponent { get; set; }

    public EntityStatusReceiverHubComponent StatusReceiverHubComponent { get; set; }

    [ExportGroup("Entity Settings")]
    [Export]
    public string DebugName { 
        get => field;

        private set 
        {
            field = value;
            UpdateConfigurationWarnings();
        } 
    }

    [Export]
    public EntityTeam Team { 
        get => field;

        private set 
        {
            field = value;
            UpdateConfigurationWarnings();
        } 
    }

    public override void _Ready()
    {
        if (!Engine.IsEditorHint())
        {
            return;
        }
        
        var editorInspector = EditorInterface.Singleton.GetInspector();

        editorInspector.PropertyEdited += OnPropertyUpdatedInEditorInspector;
    }

    public override string[] _GetConfigurationWarnings()
    {
        return EntityUtils.GetConfigurationWarnings(this, true);
    }

    private void OnPropertyUpdatedInEditorInspector(string property)
    {
        var editorInspector = EditorInterface.Singleton.GetInspector();

        if (editorInspector.GetEditedObject() != this)
        {
            return;
        }

        if (property == "collision_layer" | property == "collision_mask")
        {
            UpdateConfigurationWarnings();
        } 
    }
}
