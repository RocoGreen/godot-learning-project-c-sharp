using Game.Entities.Components;
using Godot;

namespace Game.Entities.Playables.Mercy.Components;

[GlobalClass]
public partial class PlayableMercyUltimateComponent : Node
{
    public delegate void OnStartingWithDelayDelegate();
    public delegate void OnStartedDelegate();
    public delegate void OnEndedDelegate();

    public event OnStartingWithDelayDelegate OnStartingWithDelay;
    public event OnStartedDelegate OnStarted;
    public event OnEndedDelegate OnEnded;

    public bool StartingWithDelay { get; private set; } = false;
    public bool Active { get; private set; } = false;

    [ExportGroup("Dependencies from Mercy Scene")]
    [Export]
    private PlayableCharacterBodyUtilsComponent CharacterBodyUtilsComponent { get; set; }

    [ExportGroup("Dependencies from Component Scene")]
    [Export]
    private Timer StartDelayTimer { get; set; }

    [Export]
    private Timer DurationTimer { get; set; }

    [ExportGroup("Ultimate Settings")]
    [Export]
    private float DurationSeconds { get; set; } = 10.0f;

    [Export]
    private float TimeSecondsToActivate { get; set; } = 0.5f;

    private PlayableCharacterBodyUtilsComponent.FlyingRequest CharacterBodyUtilsFlyingRequest { 
        get; set; 
    }

    public override void _Ready()
    {
        StartDelayTimer.Timeout += OnStartDelayTimerTimeout;
        DurationTimer.Timeout += OnDurationTimerTimeout;
    }

    public override void _Process(double delta)
    {
        if (!Input.IsActionJustPressed("ultimate")) return;
        if (StartingWithDelay | Active) return;

        StartingWithDelay = true;
        OnStartingWithDelay?.Invoke();

        StartDelayTimer.Start(TimeSecondsToActivate);

        GD.Print("Mercy Ultimate is now starting with delay !");
    }

    private void OnStartDelayTimerTimeout()
    {
        StartingWithDelay = false;
        Active = true;

        CharacterBodyUtilsFlyingRequest = new PlayableCharacterBodyUtilsComponent.FlyingRequest();
        CharacterBodyUtilsComponent.AddFlyingRequest(CharacterBodyUtilsFlyingRequest);

        OnStarted?.Invoke();
        
        DurationTimer.Start(DurationSeconds);

        GD.Print("Mercy Ultimate is now active!");
    }

    private void OnDurationTimerTimeout()
    {
        StartingWithDelay = false;
        Active = false;

        CharacterBodyUtilsComponent.RemoveFlyingRequest(CharacterBodyUtilsFlyingRequest);
        CharacterBodyUtilsFlyingRequest = null;

        OnEnded?.Invoke();
        
        GD.Print("Mercy Ultimate has ended!");
    }
}
