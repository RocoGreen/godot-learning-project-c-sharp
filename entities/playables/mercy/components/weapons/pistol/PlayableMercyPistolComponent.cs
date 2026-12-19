using Game.Entities.Components;
using Godot;

namespace Game.Entities.Playables.Mercy.Components.Weapons.Pistol;

[Tool]
public partial class PlayableMercyPistolComponent : Node3D
{
    [ExportGroup("Dependencies from Mercy Scene")]
    [Export]
    private PlayableMercy PlayableMercy { get; set; }

    [ExportSubgroup("Components")]
    [Export]
    private PlayablePlayerCameraComponent PlayerCameraComponent { get; set; }

    [Export]
    private PlayableMercyWeaponsManagerComponent WeaponsManagerComponent { get; set; }

    [ExportGroup("Dependencies from Component Scene")]
    [Export]
    private MeshInstance3D MeshInstance { get; set; }

    [Export]
    private Marker3D BulletSpawnPositionAnchorMarker3D { get; set; }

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

    public override void _Ready()
    {
        MeshInstance.Hide();

        if (WeaponsManagerComponent is not null)
        {
            if (WeaponsManagerComponent.WeaponHeld is PlayableMercyWeapon.Pistol)
            {
                Hold();
            }
        }

        WeaponsManagerComponent?.SwappedToStaff += OnSwappedToStaffWeapon;
        WeaponsManagerComponent?.SwappedToPistol += OnSwappedToPistolWeapon;
    }
    
    public override void _Process(double delta)
    {
        if (Engine.IsEditorHint())
        {
            return;
        }

        if (WeaponsManagerComponent is null)
        {
            return;
        }

        if (WeaponsManagerComponent.WeaponHeld is not PlayableMercyWeapon.Pistol)
        {
            return;
        }

        if (!Input.IsActionPressed("primary_fire"))
        {
            return;
        }
        
        if (!FireRateTimer.IsStopped())
        {
            return;
        }

        CreateThenLaunchBullet();
    }

    private void CreateThenLaunchBullet()
    {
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

    private void Hold()
    {
        MeshInstance.Show();
    }

    private void Unhold()
    {
        MeshInstance.Hide();
    }

    private void OnSwappedToStaffWeapon()
    {
        Unhold();
    }

    private void OnSwappedToPistolWeapon()
    {
        Hold();
    }
}
