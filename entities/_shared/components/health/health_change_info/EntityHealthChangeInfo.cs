using Godot;

namespace Game.Entities.Components.Health;

[GlobalClass]
public abstract partial class EntityHealthChangeInfo(
    float finalAmount,
    float oldHealth,
    float newHealth,
    EntityHealthChangeRequest byRequest
) : RefCounted
{
    public float FinalAmount => finalAmount;
    public float OldHealth => oldHealth;
    public float NewHealth => newHealth;
    public EntityHealthChangeRequest ByRequest => byRequest;
}
