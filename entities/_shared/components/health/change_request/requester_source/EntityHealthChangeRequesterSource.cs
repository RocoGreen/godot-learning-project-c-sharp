using Godot;

namespace Game.Entities.Components.Health;

[GlobalClass]
public partial class EntityHealthChangeRequesterSource : Resource
{
    public static readonly EntityHealthChangeRequesterSource Placeholder = 
        GD.Load<EntityHealthChangeRequesterSource>("uid://dnxmknc186l01");
}