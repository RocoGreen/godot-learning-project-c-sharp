using Godot;

namespace Game.Entities.Components.Health;

[GlobalClass]
public partial class EntityDamageInfo(
    float finalAmount,
    float oldHealth,
    float newHealth,
    EntityHealthDamageRequest byRequest
) : EntityHealthChangeInfo(finalAmount, oldHealth, newHealth, byRequest)
{
    public EntityHealthDamageRequest ByDamageRequest => byRequest;
}