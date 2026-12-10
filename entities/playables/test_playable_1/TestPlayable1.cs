using System.Collections.Generic;
using Game.Entities.Components;
using Game.Entities.Components.Health;
using Godot;

namespace Game.Entities;

[Tool]
public partial class TestPlayable1 : CharacterBody3D, IPlayable
{
    private string _debugName = "Test Playable 1";
    private EntityTeam _team = EntityTeam.Team1;

    public PhysicsBody3D Body => this;
    public CharacterBody3D CharacterBody => this;

    public EntityHealthComponent HealthComponent { get; set; }

    public EntityPositionAnchorHubComponent PositionAnchorHubComponent { get; set; }

    public EntityStatusReceiverHubComponent StatusReceiverHubComponent { get; set; }

    [ExportGroup("Entity Settings")]
    [Export]
    public string DebugName { 
        get => _debugName;

        private set {
            _debugName = value;

            UpdateConfigurationWarnings();
        } 
    }

    [Export]
    public EntityTeam Team { 
        get => _team;

        private set {
            _team = value;

            UpdateConfigurationWarnings();
        } 
    }

    public override void _Ready()
    {
        if (!Engine.IsEditorHint()) return;
        
        var editorInspector = EditorInterface.Singleton.GetInspector();

        editorInspector.PropertyEdited += OnEditorInspectorPropertyUpdated;
    }

    public override string[] _GetConfigurationWarnings()
    {
        return EntityUtils.GetConfigurationWarnings(this);
    }

    private void OnEditorInspectorPropertyUpdated(string property)
    {
        var editorInspector = EditorInterface.Singleton.GetInspector();

        if (editorInspector.GetEditedObject() != this) return;

        if (property == "collision_layer" | property == "collision_mask")
        {
            UpdateConfigurationWarnings();
        } 
    }
}
