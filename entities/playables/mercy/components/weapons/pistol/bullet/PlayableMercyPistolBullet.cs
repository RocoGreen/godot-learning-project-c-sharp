using Godot;
using Game.Entities.Components.Health;
using Game.Bullets;

namespace Game.Entities.Playables.Mercy.Components.Weapons.Pistol;

public partial class PlayableMercyPistolBullet : ProjectileBullet
{
    private static readonly PackedScene BulletPackedScene = GD.Load<PackedScene>("uid://c7il2vsi83jb6");

    private PlayableMercy PlayableMercy { get; set; }

    private float DamagePerHit { get; set; }

    private float LifetimeSeconds { get; set; }

    public static PlayableMercyPistolBullet Create(
        PlayableMercy playableMercy,
        float damagePerHit,
        float lifetimeSeconds
    ) 
    {
        var bullet = BulletPackedScene.Instantiate<PlayableMercyPistolBullet>();

        bullet.PlayableMercy = playableMercy;
        bullet.AddCollisionExceptionWith(playableMercy.Body);

        bullet.DamagePerHit = damagePerHit;
        bullet.LifetimeSeconds = lifetimeSeconds;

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
            GetTree().CreateTimer(LifetimeSeconds), 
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
                DamagePerHit,
                PlayableMercy,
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
