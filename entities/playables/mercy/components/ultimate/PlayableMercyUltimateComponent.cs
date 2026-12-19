using Game.Entities.Components;
using Godot;
using Game.RequestSystem;

namespace Game.Entities.Playables.Mercy.Components;

[GlobalClass, Tool]
public partial class PlayableMercyUltimateComponent : Node
{
    public delegate void StartingDelegate();
    public delegate void StartedDelegate();
    public delegate void EndedDelegate();

    public event StartingDelegate Starting;
    public event StartedDelegate Started;
    public event EndedDelegate Ended;

    public bool Activating { get; private set; } = false;
    public bool Activated { get; private set; } = false;

    [ExportGroup("Dependencies from Mercy Scene")]
    [Export]
    private PlayableCharacterBodyUtilsComponent CharacterBodyUtilsComponent { get; set; }

    [ExportGroup("Dependencies from Component Scene")]
    [Export]
    private Timer ActivationTimeTimer { get; set; }

    [Export]
    private Timer DurationTimer { get; set; }

    [ExportGroup("Ultimate Settings")]
    [Export]
    private float TimeInSecondsToActivate { get; set; } = 0.5f;

    [Export]
    private float DurationSeconds { get; set; } = 10.0f;

    private Request CharacterBodyUtilsFlyingRequest { get; set; } = new();

    public override void _Ready()
    {
        if (Engine.IsEditorHint())
        {
            return;
        }

        ActivationTimeTimer.Timeout += OnActivationTimeTimerTimeout;
        DurationTimer.Timeout += OnDurationTimerTimeout;
    }

    public override void _Process(double delta)
    {
        if (Engine.IsEditorHint())
        {
            return;
        }

        if (!Input.IsActionJustPressed("ultimate"))
        {
            return;
        }

        if (Activating | Activated) 
        {
            return;
        }

        Activate();
    }

    private void Activate()
    {
        Activating = true;

        CharacterBodyUtilsComponent.FlyingRequestsHandler.AddRequest(CharacterBodyUtilsFlyingRequest);

        ActivationTimeTimer.Start(TimeInSecondsToActivate);
        Starting?.Invoke();

        GD.Print("Mercy's Ultimate is activating...");
    }

    private void ContinueActivationAfterActivationTime()
    {
        Activating = false;

        DurationTimer.Start(DurationSeconds);
        Activated = true;
        Started?.Invoke();
        
        GD.Print("Mercy's Ultimate is activated!");
    }

    private void Deactivate()
    {
        CharacterBodyUtilsComponent.FlyingRequestsHandler.RemoveRequest(CharacterBodyUtilsFlyingRequest);

        Activated = false;
        Ended?.Invoke();
        
        GD.Print("Mercy's Ultimate has ended.");
    }

    private void OnActivationTimeTimerTimeout()
    {
        ContinueActivationAfterActivationTime();
    }

    private void OnDurationTimerTimeout()
    {
        Deactivate();
    }
}
