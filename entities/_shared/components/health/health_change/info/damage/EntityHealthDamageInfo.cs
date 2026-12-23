using Godot;

namespace Game.Entities.Components.Health;

[GlobalClass]
public partial class EntityHealthDamageInfo(
    IEntity receiverEntity,

    float finalAmount,
    float oldHealth,
    float newHealth,

    EntityHealthDamageRequest byRequest
) : EntityHealthChangeInfo(receiverEntity, finalAmount, oldHealth, newHealth, byRequest)
{
    public EntityHealthDamageRequest ByDamageRequest => byRequest;
}