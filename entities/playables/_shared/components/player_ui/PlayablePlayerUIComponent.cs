using Godot;
using Game.Entities.Components.Health;
using System.Collections.Generic;

namespace Game.Entities.Components;

[GlobalClass, Tool]
public partial class PlayablePlayerUIComponent : Control
{
    private EntityHealthComponent _healthComponent;

    private Label _healthLabel;
    private ProgressBar _healthProgressBar;

    [ExportGroup("Dependencies From Playable Scene")]
    [Export] 
    private EntityHealthComponent HealthComponent { 
        get => _healthComponent;

        set 
        {
            _healthComponent = value;

            UpdateHealthLabelAndProgressBar();
            UpdateConfigurationWarnings();
        }
    }

    [ExportGroup("Dependencies From Component Scene")]
    [Export]
    private Label HealthLabel { 
        get => _healthLabel;
        
        set 
        {
            _healthLabel = value;
            
            UpdateHealthLabel();
            UpdateConfigurationWarnings();
        }
    }
    
    [Export]
    private ProgressBar HealthProgressBar { 
        get => _healthProgressBar;
        
        set 
        {
            _healthProgressBar = value;
            
            UpdateProgressBar();
            UpdateConfigurationWarnings();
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

        if (HealthComponent is not null)
        {
            HealthComponent.HealthChanged += OnHealthChanged;
        }

        UpdateHealthLabelAndProgressBar();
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

    private void UpdateHealthLabelAndProgressBar()
    {
        UpdateHealthLabel();
        UpdateProgressBar();
    }

    private void UpdateHealthLabel()
    {
        if (HealthComponent is null | HealthLabel is null ) return;

        var currentHealth = HealthComponent.CurrentHealth;
        var maximumHealth = HealthComponent.MaximumHealth;
        
        HealthLabel.Text = $"{(int)currentHealth}/{(int)maximumHealth}";
    }

    private void UpdateProgressBar() 
    {
        if (HealthComponent is null | HealthProgressBar is null) return;

        var currentHealth = HealthComponent.CurrentHealth;
        var maximumHealth = HealthComponent.MaximumHealth;

        HealthProgressBar.MaxValue = maximumHealth;
        HealthProgressBar.Value = currentHealth;
    }

    private void OnHealthChanged(float oldHealth, float newHealth) {
        UpdateHealthLabelAndProgressBar();
    }
}
