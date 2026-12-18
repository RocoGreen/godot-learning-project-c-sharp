using Godot;

namespace Game.Bullets;

public partial class PlayableTestArcingProjectileWeapon1Bullet : ProjectileBullet
{
    private static readonly PackedScene BulletScene = GD.Load<PackedScene>("uid://c5k8aldwoo6wm");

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

        bullet.AddCollisionExceptionWith(playableBody);

        return bullet;
    }

    public override void _EnterTree()
    {
        Launched += OnLaunched;
        Collided += OnCollided;
    }

    public override void _ExitTree()
    {
        Launched -= OnLaunched;
        Collided -= OnCollided;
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
