using Godot;
using Game.Entities.Components.Health;
using System.Collections.Generic;
using Game.Autoloads;

namespace Game.Entities.Components;

[GlobalClass, Tool]
public partial class PlayablePlayerUIComponent : Control
{
    [ExportGroup("Dependencies From Playable Scene")]
    [Export] 
    private EntityHealthComponent HealthComponent { 
        get => field;

        set 
        {
            field = value;
            UpdateConfigurationWarnings();
        }
    }

    [ExportGroup("Dependencies From Component Scene")]
    [Export]
    private Label HealthLabel { 
        get => field;
        
        set 
        {
            field = value;
            
            UpdateHealthLabel();
            UpdateConfigurationWarnings();
        }
    }
    
    [Export]
    private ProgressBar HealthProgressBar { 
        get => field;
        
        set 
        {
            field = value;
            
            UpdateProgressBar();
            UpdateConfigurationWarnings();
        }
    }

    public override void _EnterTree()
    {
        if (!Engine.IsEditorHint())
        {
            HealthComponent?.HealthChanged += OnHealthChanged;

            GameState.Instance.GUIDisplayed += OnGUIDisplayed;
            GameState.Instance.NoGUIDisplayed += OnNoGUIDisplayed;
        }
    }
    
    public override void _Ready()
    {
        if (!Engine.IsEditorHint())
        {
            if (HealthComponent is null)
            {
                GD.PushError("Property `HealthComponent` is null.");
            }

            if (HealthLabel is null)
            {
                GD.PushError("Property `HealthLabel` is null.");
            }

            if (HealthProgressBar is null)
            {
                GD.PushError("Property `HealthProgressBar` is null.");
            }
        }

        if (!Engine.IsEditorHint())
        {
            UpdateHealthLabelAndProgressBar();
        }
    }

    public override string[] _GetConfigurationWarnings()
    {
        var editedSceneInEditorRootNode = EditorInterface.Singleton.GetEditedSceneRoot();
        List<string> warnings = [];

        if (editedSceneInEditorRootNode != this) 
        {
            if (HealthComponent is null)
            {
                warnings.Add("Property `HealthComponent` is null.");
            }
        }

        if (HealthLabel is null)
        {
            warnings.Add("Property `HealthLabel` is null.");
        }

        if (HealthProgressBar is null)
        {
            warnings.Add("Property `HealthProgressBar` is null.");
        }
        
        return warnings.ToArray();
    }

    public override void _ExitTree()
    {
        if (!Engine.IsEditorHint())
        {
            HealthComponent?.HealthChanged -= OnHealthChanged;

            GameState.Instance.GUIDisplayed -= OnGUIDisplayed;
            GameState.Instance.NoGUIDisplayed -= OnNoGUIDisplayed;
        }
    }

    private void UpdateHealthLabelAndProgressBar()
    {
        UpdateHealthLabel();
        UpdateProgressBar();
    }

    private void UpdateHealthLabel()
    {
        if (Engine.IsEditorHint())
        {
            return;
        }

        if (HealthComponent is null | HealthLabel is null)
        {
            return;
        }

        float currentHealth = HealthComponent.CurrentHealth;
        float maximumHealth = HealthComponent.MaximumHealth;
        
        HealthLabel.Text = $"{(int)currentHealth}/{(int)maximumHealth}";
    }

    private void UpdateProgressBar() 
    {
        if (Engine.IsEditorHint())
        {
            return;
        }

        if (HealthComponent is null | HealthProgressBar is null)
        {
            return;
        }

        float currentHealth = HealthComponent.CurrentHealth;
        float maximumHealth = HealthComponent.MaximumHealth;

        HealthProgressBar.MaxValue = maximumHealth;
        HealthProgressBar.Value = currentHealth;
    }

    private void OnHealthChanged(EntityHealthChangeInfo healthChangeInfo) 
    {
        UpdateHealthLabelAndProgressBar();
    }

    private void OnGUIDisplayed()
    {
        Visible = false;
    }

    private void OnNoGUIDisplayed()
    {
        Visible = true;
    }
}
