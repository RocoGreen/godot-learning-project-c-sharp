using Godot;

namespace Game.Entities.Statuses.DamageBoost;

[GlobalClass, Tool]
public partial class EntityDamageBoostStatusReceiver
    : EntityStatusReceiver<EntityDamageBoostStatusRequest>
{
    public EntityDamageBoostStatusReceiver()
    {
        StatusRequestAdded += OnStatusRequestAdded;
        StatusRequestRemoved += OnStatusRequestRemoved;

        Activated += OnActivated;
        Deactivated += OnDeactivated;
    }

    public byte GetTotalDamageBoostPercentage()
    {
        byte finalPercentage = 0;

        foreach (EntityDamageBoostStatusRequest request in StatusRequests)
        {
            finalPercentage += request.HowMuchInPercentage;
        }

        if (finalPercentage > 100)
        {
            finalPercentage = 100;
        }

        return finalPercentage;
    }

    private void OnStatusRequestAdded(EntityDamageBoostStatusRequest addedRequest)
    {
        if (Hub.EntityBody is null)
        {
            GD.PushError("Property `Hub.EntityBody` is null.");
            return;
        }

        if (Hub.EntityBody is not IEntity entity)
        {
            GD.PushError("Property `Hub.EntityBody` is not an `IEntity`.");
            return;
        }

        GD.Print(
            $"{entity.DebugName} received a {addedRequest.HowMuchInPercentage}% " +
            $"damage boost from {addedRequest.FromEntity.DebugName} !"
		);
    }

    private void OnStatusRequestRemoved(EntityDamageBoostStatusRequest removedRequest)
    {
        if (Hub.EntityBody is null)
        {
            GD.PushError("Property `Hub.EntityBody` is null.");
            return;
        }

        if (Hub.EntityBody is not IEntity entity)
        {
            GD.PushError("Property `Hub.EntityBody` is not an `IEntity`.");
            return;
        }

        GD.Print(
            $"{removedRequest.FromEntity.DebugName} revoked it's " +
            $"{removedRequest.HowMuchInPercentage}% damage boost from " +
            $"{entity.DebugName}..."
        );
    }

    private void OnActivated(EntityDamageBoostStatusRequest byRequest)
    {
        if (Hub.EntityBody is null)
        {
            GD.PushError("Property `Hub.EntityBody` is null.");
            return;
        }

        if (Hub.EntityBody is not IEntity entity)
        {
            GD.PushError("Property `Hub.EntityBody` is not an `IEntity`.");
            return;
        }

        GD.Print($"{entity.DebugName} is now damage boosted !");
    }

    private void OnDeactivated(EntityDamageBoostStatusRequest lastRequest)
    {
        if (Hub.EntityBody is null)
        {
            GD.PushError("Property `Hub.EntityBody` is null.");
            return;
        }

        if (Hub.EntityBody is not IEntity entity)
        {
            GD.PushError("Property `Hub.EntityBody` is not an `IEntity`.");
            return;
        }

        GD.Print($"{entity.DebugName} is not damage boosted anymore...");
    }
}
