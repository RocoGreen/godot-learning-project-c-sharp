using Game.Entities;
using Game.Entities.Components.Health;
using Godot;

namespace Game.Bullets;

public partial class TestNpcTeam2WithGunWeaponBullet : ProjectileBullet
{
    private static readonly PackedScene BulletScene = GD.Load<PackedScene>("uid://b1drpeod5pich");

    private TestNpcTeam2WithGun TestNPCTeam2WithGun { get; set; }

    private float LifetimeDurationSeconds;

    public static TestNpcTeam2WithGunWeaponBullet Create(
        TestNpcTeam2WithGun testNPCTeam2WithGun, 
        float lifetimeDurationSeconds
    ) 
    {
        var bullet = BulletScene.Instantiate<TestNpcTeam2WithGunWeaponBullet>();

        bullet.TestNPCTeam2WithGun = testNPCTeam2WithGun;
        bullet.LifetimeDurationSeconds = lifetimeDurationSeconds;

        bullet.AddCollisionExceptionWith(testNPCTeam2WithGun.Body);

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
        var collidedWithAnEntity = false;

        for(int collisionIndex = 0; collisionIndex < collision.GetCollisionCount(); collisionIndex++)
        {
            GodotObject collider = collision.GetCollider(collisionIndex);
            
            if (collider is not IEntity colliderEntity)
            {
                continue;
            }

            collidedWithAnEntity = true;

            if (colliderEntity.HealthComponent is null)
            {
                continue;
            }

            var healthDamageRequest = new EntityHealthDamageRequest(
                10.0f,
                TestNPCTeam2WithGun,
                EntityHealthChangeRequesterSource.Placeholder
            );

            if (!colliderEntity.HealthComponent.CanRequestDamage(healthDamageRequest))
            {
                continue;
            }

            colliderEntity.HealthComponent.Damage(healthDamageRequest);
        }

        if (collidedWithAnEntity) 
        {
            QueueFree();
        }
    }
}
