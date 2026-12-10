using Godot;

namespace Game.Libraries.CollisionMask;

[Tool]
public partial class CollisionMaskLibraryDatabase : Resource
{
    [Export(PropertyHint.Layers3DPhysics)]
    public uint EntitiesAndObstacles;

    [Export(PropertyHint.Layers3DPhysics)]
    public uint Entities;

    [Export(PropertyHint.Layers3DPhysics)]
    public uint Obstacles;
}