using System.Collections.Generic;
using Godot;

namespace Game.Autoloads;

[Tool]
public partial class GameState : Node
{
    public GameState()
    {
        Instance = this;
    }

    [Signal]
    public delegate void GUIDisplayedEventHandler();
    [Signal]
    public delegate void NoGUIDisplayedEventHandler();
    
    public static GameState Instance { get; private set; }

    public bool HideImGuiWindows { get; set; } = false;

    private readonly List<GUIDisplayRequest> _guiDisplayRequests = [];

    public bool AddDisplayGUIRequest(GUIDisplayRequest request)
    {
        _guiDisplayRequests.Add(request);

        if (_guiDisplayRequests.Count == 1)
        {
            EmitSignal(SignalName.GUIDisplayed);
        }

        return true;
    }

    public void RemoveDisplayGUIRequest(GUIDisplayRequest request)
    {
        _guiDisplayRequests.Remove(request);

        if (_guiDisplayRequests.Count == 0)
        {
            EmitSignal(SignalName.NoGUIDisplayed);
        }
    }

    public bool IsGUIDisplayed()
    {
        if (_guiDisplayRequests.Count > 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }
}