using Godot;
using Game.Entities;
using System;

namespace Game.Bullets;

public partial class TestNpcTeam2WithGunWeaponComponent : Node3D
{
    [ExportGroup("Dependencies From NPC Scene")]
    [Export]
    private TestNpcTeam2WithGun TestNPCTeam2WithGun { get; set; }

    [Export]
    private Marker3D BulletSpawnPositionAndLaunchDirectionAnchorMarker3D { get; set; }

    [ExportGroup("Dependencies From Component Scene")]
    [Export]
    private Timer FireRateTimer { get; set; }

    [ExportGroup("Weapon Settings")]
    [Export]
    private float SecondsBetweenShots { 
        get => field;

        set
        {
            field = Math.Max(value, 0.0f);
        }
    } = 0.5f;

    public override void _Ready()
    {
        FireRateTimer.Timeout += OnFireRateTimerTimeout;
        FireRateTimer.Start(SecondsBetweenShots);
    }

    private void CreateThenLaunchBullet()
    {
        var bullet = TestNpcTeam2WithGunWeaponBullet.Create(TestNPCTeam2WithGun, 3.0f);

        AddChild(bullet);

        bullet.LaunchAtDirection(
            BulletSpawnPositionAndLaunchDirectionAnchorMarker3D.GlobalPosition,
            -BulletSpawnPositionAndLaunchDirectionAnchorMarker3D.GlobalBasis.Z.Normalized(),
            50.0f
        );
    }

    private void OnFireRateTimerTimeout()
    {
        CreateThenLaunchBullet();
    }
}
