using Godot;

namespace Game.Libraries.CollisionMask;

[GlobalClass]
public partial class CollisionMaskLibrary : RefCounted
{
    static CollisionMaskLibrary()
    {
        if (Database is null)
        {
            GD.PushError("Property `Database` is null.");
        }
    }

    private static readonly CollisionMaskLibraryDatabase Database = 
        GD.Load<CollisionMaskLibraryDatabase>("uid://ca7g7uk6k1b8d");

    public static uint EntitiesAndObstacles 
    {
        get
        {
            if (Database is not null)
            {
                return Database.EntitiesAndObstacles;
            }
            else
            {
                GD.PushError("Property `Database` is null.");
                return 0;
            }
        }
    }

    public static uint Entities 
    {
        get
        {
            if (Database is not null)
            {
                return Database.Entities;
            }
            else
            {
                GD.PushError("Property `Database` is null.");
                return 0;
            }
        }
    }
    
    public static uint Obstacles 
    {
        get
        {
            if (Database is not null)
            {
                return Database.Obstacles;
            }
            else
            {
                GD.PushError("Property `Database` is null.");
                return 0;
            }
        }
    }
}