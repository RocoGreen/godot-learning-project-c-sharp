namespace Game.Entities.Components.Health;

public partial class EntityHealthHealingRequest(
    float amount,

    IEntity fromEntity,
    EntityHealthChangeRequesterSource bySource, 
    
    bool healAnyEntity = false
) : EntityHealthChangeRequest(amount, fromEntity, bySource)
{
    public bool HealAnyEntity { get; private set; } = healAnyEntity;
}