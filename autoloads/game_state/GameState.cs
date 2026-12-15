using Godot;

namespace Game.Autoloads;

[Tool]
public partial class GameState : Node
{
    public GameState()
    {
        Instance = this;
    }
    
    public static GameState Instance { get; private set; }
}
