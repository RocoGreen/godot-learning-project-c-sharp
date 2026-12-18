using Godot;

namespace Game.Libraries.CollisionMask;

[Tool]
public partial class CollisionMaskLibraryDatabase : Resource
{
    [Export(PropertyHint.Layers3DPhysics)]
    public uint EntitiesAndObstacles { get; private set; }

    [Export(PropertyHint.Layers3DPhysics)]
    public uint Entities { get; private set; }

    [Export(PropertyHint.Layers3DPhysics)]
    public uint Obstacles { get; private set; }
}