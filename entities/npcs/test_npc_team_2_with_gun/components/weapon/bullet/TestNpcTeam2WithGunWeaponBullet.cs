using Game.Entities;
using Game.Entities.Components.Health;
using Godot;

namespace Game.Bullets;

public partial class TestNpcTeam2WithGunWeaponBullet : ProjectileBullet
{
    public TestNpcTeam2WithGunWeaponBullet()
    {
        Launched += OnLaunched;
        Collided += OnCollided;
    }

    private static readonly PackedScene BulletScene = GD.Load<PackedScene>("res://entities/npcs/test_npc_team_2_with_gun/components/weapon/bullet/test_npc_team_2_with_gun_weapon_bullet.tscn");

    [ExportGroup("Dependencies From Bullet Scene")]
    [Export]
    private EntityHealthChangeRequesterSource PlaceholderHealthChangeRequesterSource;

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

        return bullet;
    }

    public override void _Ready()
    {
        AddCollisionExceptionWith(TestNPCTeam2WithGun.Body);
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
            
            if (collider is not IEntity colliderEntity) continue;

            collidedWithAnEntity = true;

            if (colliderEntity.HealthComponent is null) continue;

            var healthDamageRequest = new EntityHealthDamageRequest(
                10.0f,
                TestNPCTeam2WithGun,
                PlaceholderHealthChangeRequesterSource
            );

            if (!colliderEntity.HealthComponent.CanRequestDamage(healthDamageRequest)) continue;

            colliderEntity.HealthComponent.Damage(healthDamageRequest);
        }

        if (collidedWithAnEntity) 
        {
            QueueFree();
        }
    }
}
