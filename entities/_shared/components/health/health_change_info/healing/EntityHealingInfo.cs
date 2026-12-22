using Godot;

namespace Game.Entities.Components.Health;

[GlobalClass]
public partial class EntityHealingInfo(
    float finalAmount,
    float oldHealth,
    float newHealth,
    EntityHealthHealingRequest byRequest
) : EntityHealthChangeInfo(finalAmount, oldHealth, newHealth, byRequest)
{
    public EntityHealthHealingRequest ByHealingRequest => byRequest;
}