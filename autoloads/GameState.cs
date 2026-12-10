using Godot;
using Game.Entities;
using System.Collections.Generic;

namespace Game.Autoloads;

[Tool]
public partial class GameState : Node
{
    public GameState()
    {
        Instance = this;
    }
    
    public static GameState Instance { get; private set; }

    public readonly List<IEntity> EntitiesVisibleOnScreen = [];
}
