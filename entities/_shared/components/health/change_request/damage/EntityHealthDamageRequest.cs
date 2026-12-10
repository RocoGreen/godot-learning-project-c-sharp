namespace Game.Entities.Components.Health;

public partial class EntityHealthDamageRequest(
    float amount,
    
    IEntity fromEntity,
    EntityHealthChangeRequesterSource bySource, 
 
    bool damageAnyEntity = false
) : EntityHealthChangeRequest(amount, fromEntity, bySource)
{
    public bool DamageAnyEntity { get; private set; } = damageAnyEntity;
}