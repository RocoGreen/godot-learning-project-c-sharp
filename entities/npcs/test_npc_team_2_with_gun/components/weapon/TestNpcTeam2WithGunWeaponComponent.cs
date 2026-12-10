using Godot;
using Game.Entities;

namespace Game.Bullets;

public partial class TestNpcTeam2WithGunWeaponComponent : Node3D
{
    [ExportGroup("Dependencies From NPC Scene")]
    [Export]
    private TestNpcTeam2WithGun TestNPCTeam2WithGun { get; set; }

    [Export]
    private Marker3D BulletSpawnTransformAnchorMarker3D { get; set; }

    [ExportGroup("Dependencies From Component Scene")]
    [Export]
    private Timer FireRateTimer { get; set; }

    public override void _Ready()
    {
        FireRateTimer.Timeout += OnFireRateTimerTimeout;
    }

    private void OnFireRateTimerTimeout()
    {
        var bullet = TestNpcTeam2WithGunWeaponBullet.Create(TestNPCTeam2WithGun, 3.0f);

        AddChild(bullet);

        bullet.LaunchAtDirection(
            BulletSpawnTransformAnchorMarker3D.GlobalPosition,
            -BulletSpawnTransformAnchorMarker3D.GlobalBasis.Z.Normalized(),
            50.0f
        );
    }
}
