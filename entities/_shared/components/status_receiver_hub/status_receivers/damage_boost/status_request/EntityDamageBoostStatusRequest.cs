using Godot;

namespace Game.Entities.Statuses.DamageBoost;

public partial class EntityDamageBoostStatusRequest : EntityStatusRequest
{
    public byte HowMuchInPercentage { get; private set; } = 0;

    public EntityDamageBoostStatusRequest(
        IEntity fromEntity,
        EntityStatusRequesterSource bySource,
        
        byte howMuchInPercentage
    ) : base(fromEntity, bySource)
    {
        if (howMuchInPercentage > 0 & howMuchInPercentage <= 100)
        {
            HowMuchInPercentage = howMuchInPercentage;
        }
    }

    public override bool IsValid(bool pushErrorIfInvalid = true)
    {
        if (!base.IsValid(pushErrorIfInvalid))
        {
            return false;
        }

        if (HowMuchInPercentage == 0 | HowMuchInPercentage > 100)
        {
            if (pushErrorIfInvalid)
            {
                GD.PushError("Property `HowMuchInPercentage` must be between 1 and 100.");
            }

            return false;
        }

        return true;
    }
}
