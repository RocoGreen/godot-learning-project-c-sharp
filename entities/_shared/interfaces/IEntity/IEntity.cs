using Godot;
using Game.Entities.Components;
using Game.Entities.Components.Health;

namespace Game.Entities;

public interface IEntity
{
    public PhysicsBody3D Body { get; }

    public EntityHealthComponent HealthComponent { get; set; }
    public EntityPositionAnchorHubComponent PositionAnchorHubComponent { get; set; }
    public EntityStatusReceiverHubComponent StatusReceiverHubComponent { get; set; }

    public string DebugName { get; }
    
    public EntityTeam Team { get; }
}

public static class EntityExtensions
{
    public static bool IsAlly(this IEntity entityA, IEntity entityB)
    {
        if (entityA.Team is EntityTeam.InvalidTeam)
        {
            GD.PushError("Property `entityA.Team` is `EntityTeam.InvalidTeam`.");
            return false;
        }

        if (entityB.Team is EntityTeam.InvalidTeam)
        {
            GD.PushError("Property `entityB.Team` is `EntityTeam.InvalidTeam`.");
            return false;
        }

        if (entityA.Team == entityB.Team)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public static bool IsEnemy(this IEntity entityA, IEntity entityB)
    {
        if (entityA.Team is EntityTeam.InvalidTeam)
        {
            GD.PushError("Property `entityA.Team` is `EntityTeam.InvalidTeam`.");
            return false;
        }

        if (entityB.Team is EntityTeam.InvalidTeam)
        {
            GD.PushError("Property `entityB.Team` is `EntityTeam.InvalidTeam`.");
            return false;
        }

        if (entityA.Team != entityB.Team)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}