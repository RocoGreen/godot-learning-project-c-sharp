using Godot;

namespace Game.Entities.Statuses;

public abstract partial class EntityStatusRequest(
    IEntity fromEntity,
    EntityStatusRequesterSource bySource
) : RefCounted
{
    public IEntity FromEntity { get; protected set; } = fromEntity;
    public EntityStatusRequesterSource BySource { get; protected set; } = bySource;

    public virtual bool IsValid(bool pushErrorIfInvalid = true)
    {
        if (FromEntity is null)
        {
            if (pushErrorIfInvalid)
            {
                GD.PushError("Property `FromEntity` is null.");
            }

            return false;
        }
        
        if (BySource is null)
        {
            if (pushErrorIfInvalid)
            {
                GD.PushError("Property `BySource` is null.");
            }

            return false;
        }

        return true;
    }
}