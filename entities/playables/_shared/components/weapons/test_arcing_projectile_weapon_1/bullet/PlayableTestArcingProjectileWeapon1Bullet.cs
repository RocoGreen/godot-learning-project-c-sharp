using Godot;

namespace Game.Bullets;

public partial class PlayableTestArcingProjectileWeapon1Bullet : ProjectileBullet
{
    public PlayableTestArcingProjectileWeapon1Bullet()
    {
        Launched += OnLaunched;
        Collided += OnCollided;
    }

    private static readonly PackedScene BulletScene = GD.Load<PackedScene>("res://entities/playables/_shared/components/weapons/test_arcing_projectile_weapon_1/bullet/playable_test_arcing_projectile_weapon_1_bullet.tscn");

    private PhysicsBody3D PlayableBody { get; set; }

    private float LifetimeDurationSeconds { get; set; }

    public static PlayableTestArcingProjectileWeapon1Bullet Create(
        PhysicsBody3D playableBody, 
        float lifetimeDurationSeconds
    )
    {
        var bullet = BulletScene.Instantiate<PlayableTestArcingProjectileWeapon1Bullet>();

        bullet.LifetimeDurationSeconds = lifetimeDurationSeconds;
        bullet.PlayableBody = playableBody;

        return bullet;
    }
    
    public override void _Ready()
    {
        AddCollisionExceptionWith(PlayableBody);
    }

    private async void OnLaunched() 
    {
        await ToSignal(
            GetTree().CreateTimer(LifetimeDurationSeconds), 
            SceneTreeTimer.SignalName.Timeout
        );
        
        QueueFree();
    }

    private void OnCollided(KinematicCollision3D collision) 
    {
        GD.Print($"Hit: {collision.GetCollider()}");
    }
}
