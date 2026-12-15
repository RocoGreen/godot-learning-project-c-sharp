using Godot;

namespace Game.Entities.Statuses;

[GlobalClass]
public partial class EntityStatusRequesterSource : Resource
{
    public static readonly EntityStatusRequesterSource Placeholder =
        GD.Load<EntityStatusRequesterSource>("uid://o1b88i4djsha");
}