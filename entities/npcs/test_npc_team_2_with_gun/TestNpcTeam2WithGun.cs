using Game.Entities.Components;
using Game.Entities.Components.Health;
using Godot;

namespace Game.Entities;

[Tool]
public partial class TestNpcTeam2WithGun : StaticBody3D, INPC
{
    public PhysicsBody3D Body => this;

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

    public override string[] _GetConfigurationWarnings()
    {
        return EntityUtils.GetConfigurationWarnings(this);
    }
}
