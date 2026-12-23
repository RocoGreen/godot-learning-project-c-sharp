using Godot;

namespace Game.Entities.Components.Health;

[GlobalClass]
public partial class EntityHealthHealInfo(
    IEntity receiverEntity,

    float finalAmount,
    float oldHealth,
    float newHealth,

    EntityHealthHealRequest byRequest
) : EntityHealthChangeInfo(receiverEntity, finalAmount, oldHealth, newHealth, byRequest)
{
    public EntityHealthHealRequest ByHealRequest => byRequest;
}