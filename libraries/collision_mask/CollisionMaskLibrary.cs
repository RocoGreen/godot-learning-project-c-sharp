using Godot;

namespace Game.Libraries.CollisionMask;

[GlobalClass]
public partial class CollisionMaskLibrary : RefCounted
{
    private static readonly CollisionMaskLibraryDatabase _database = GD.Load("res://libraries/collision_mask/database/collision_mask_library_database.tres") as CollisionMaskLibraryDatabase;

    public static uint EntitiesAndObstacles 
    {
        get
        {
            return _database is not null ? _database.EntitiesAndObstacles : 0;
        }
    }

    public static uint Entities 
    {
        get
        {
            return _database is not null ? _database.Entities : 0;
        }
    }
    
    public static uint Obstacles 
    {
        get
        {
            return _database is not null ? _database.Obstacles : 0;
        }
    }
}