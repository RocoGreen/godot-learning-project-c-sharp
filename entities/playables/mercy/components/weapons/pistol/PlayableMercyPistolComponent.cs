using Game.Entities.Components;
using Godot;

namespace Game.Entities.Playables.Mercy.Components.Pistol;

[GlobalClass]
public partial class PlayableMercyPistolComponent : Node3D
{
    [ExportGroup("Dependencies from Mercy Scene")]
    [Export]
    private PlayableMercy PlayableMercy { get; set; }

    [Export]
    private PlayablePlayerCameraComponent PlayerCameraComponent { get; set; }

    [Export]
    private Marker3D BulletSpawnPositionAnchorMarker3D { get; set; }

    [ExportGroup("Dependencies from Component Scene")]
    [Export]
    private Timer FireRateTimer { get; set; }

    [ExportGroup("Pistol Settings")]
    [Export]
    private float FireRatePerSecond { get; set; } = 0.2f;

    [ExportGroup("Bullet Settings")]
    [Export]
    private float BulletDamagePerHit { get; set; } = 10.0f;

    [Export]
    private float BulletSpeedMetersPerSecond { get; set; } = 100.0f;

    [Export]
    private float BulletLifetimeSeconds { get; set; } = 10.0f;
    
    public override void _Process(double delta)
    {
        if (!Input.IsActionPressed("primary_fire")) return;
        if (!FireRateTimer.IsStopped()) return;

        var bullet = PlayableMercyPistolBullet.Create(
            PlayableMercy,
            BulletDamagePerHit,
            BulletLifetimeSeconds
        );

        AddChild(bullet);

        bullet.Launch(
            BulletSpawnPositionAnchorMarker3D.GlobalPosition,
            PlayerCameraComponent.GetPositionToPointAtAimDirection(),
            BulletSpeedMetersPerSecond
        );

        FireRateTimer.Start(FireRatePerSecond);
    }
}
