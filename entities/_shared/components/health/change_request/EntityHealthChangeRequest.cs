using Godot;

namespace Game.Entities.Components.Health;

public abstract partial class EntityHealthChangeRequest(
    float amount,

    IEntity fromEntity,
    EntityHealthChangeRequesterSource bySource
)
{
    public float Amount { get; private set; } = amount;

    public IEntity FromEntity { get; private set; } = fromEntity;

    public EntityHealthChangeRequesterSource BySource { get; private set; } = bySource;
    
    public virtual bool IsValid(bool pushErrorIfInvalid = true)
    {
        if (Amount <= 0.0f)
        {
            if (pushErrorIfInvalid)
            {
                GD.PushError("Property `Amount` must be greater than 0.");
            }

            return false;
        }
        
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