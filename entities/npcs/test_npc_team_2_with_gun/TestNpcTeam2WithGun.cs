using Game.Entities.Components;
using Game.Entities.Components.Health;
using Godot;

namespace Game.Entities;

[Tool]
public partial class TestNpcTeam2WithGun : StaticBody3D, INPC
{
    private string _debugName = "Test NPC Team 2 With Gun";
    private EntityTeam _team = EntityTeam.Team2;

    public PhysicsBody3D Body => this;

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

    public override string[] _GetConfigurationWarnings()
    {
        return EntityUtils.GetConfigurationWarnings(this);
    }
}
