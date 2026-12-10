using System;
using Godot;
using Game.Entities.Components.Health;
using System.Collections.Generic;

namespace Game.Entities.Components;

[GlobalClass, Tool]
public partial class EntityHealthBar3DComponent : Node3D
{
    private PhysicsBody3D _entityBody;

    private EntityHealthComponent _healthComponent;
    
    private Node _progressBar3D;
    private Label3D _healthLabel3D;

    private Color _backgroundColor = Colors.Black;
    private Color _healthRemainingColor = Colors.Green;

    private float _widthSize = 1.0f;
    private float _heightSize = 0.1f;

    private float _remainingHealthInEditor = 100.0f;
    private float _maximumHealthInEditor = 200.0f;

    [ExportGroup("Dependencies From Entity Scene")]
    [Export]
    private PhysicsBody3D EntityBody
    {
        get => _entityBody;

        set
        {
            _entityBody = value;

            UpdateConfigurationWarnings();
        }
    }

    [Export]
    private EntityHealthComponent HealthComponent
    {
        get => _healthComponent;

        set
        {
            _healthComponent = value;

            if (Engine.IsEditorHint())
            {
                UpdateConfigurationWarnings();

                if (IsNodeReady())
                {
                    UpdateProgressBar3D();
                    UpdateHealthLabel3D();
                }
            }
        }
    }
    [ExportGroup("Dependencies From Component Scene")]
    [Export(PropertyHint.NodeType, "ProgressBar3D")]
    private Node ProgressBar3D
    {
        get => _progressBar3D;

        set
        {
            _progressBar3D = value;

            if (Engine.IsEditorHint())
            {
                UpdateConfigurationWarnings();

                if (IsNodeReady())
                {
                    UpdateProgressBar3D();
                }
            }
        }
    }

    [Export]
    private Label3D HealthLabel3D
    {
        get => _healthLabel3D;

        set
        {
            _healthLabel3D = value;

            if (Engine.IsEditorHint())
            {
                UpdateConfigurationWarnings();

                if (IsNodeReady())
                {
                    UpdateHealthLabel3D();
                }
            }
        }
    }

    [ExportGroup("Health Bar Settings")]
    [Export]
    private Color BackgroundColor
    {
        get => _backgroundColor;

        set
        {
            _backgroundColor = value;

            if (Engine.IsEditorHint() & IsNodeReady())
            {
                UpdateProgressBar3D();
            }
        }
    }

    [Export]
    private Color HealthRemainingColor
    {
        get => _healthRemainingColor;

        set
        {
            _healthRemainingColor = value;

            if (Engine.IsEditorHint() & IsNodeReady())
            {
                UpdateProgressBar3D();
            }
        }
    }
    
    [Export]
    private float WidthSize
    {
        get => _widthSize;

        set
        {
            _widthSize = value;

            if (Engine.IsEditorHint() & IsNodeReady())
            {
                UpdateProgressBar3D();
            }
        }
    }
    
    [Export]
    private float HeightSize
    {
        get => _heightSize;

        set
        {
            _heightSize = value;

            if (Engine.IsEditorHint() & IsNodeReady())
            {
                UpdateProgressBar3D();
            }
        }
    }

    [Export]
    private float RemainingHealthInEditor
    {
        get => _remainingHealthInEditor;

        set
        {
            _remainingHealthInEditor = Math.Clamp(value, 0.0f, MaximumHealthInEditor);

            if (Engine.IsEditorHint() & IsNodeReady())
            {
                UpdateProgressBar3D();
                UpdateHealthLabel3D();
            }
        }
    }

    [Export]
    private float MaximumHealthInEditor
    {
        get => _maximumHealthInEditor;

        set
        {
            _maximumHealthInEditor = MathF.Max(value, RemainingHealthInEditor);
            _maximumHealthInEditor = MathF.Max(0.0f, _maximumHealthInEditor);

            if (Engine.IsEditorHint() & IsNodeReady())
            {
                UpdateProgressBar3D();
                UpdateHealthLabel3D();
            }
        }
    }

    [ExportGroup("Editor Actions")]
    [ExportToolButton("Update Health Bar")]
    private Callable UpdateProgressBarButton => Callable.From(UpdateProgressBar3D);

    public override void _Ready()
    {
        if (!Engine.IsEditorHint())
        {
            if (EntityBody is null)
            {
                GD.PushError("Property `EntityBody` is null.");
            }
            else if (EntityBody is not IEntity)
            {
                GD.PushError("Property `EntityBody` is not an `IEntity`.");
            }

            if (HealthComponent is null)
            {
                GD.PushError("Property `HealthComponent` is null.");
            }

            if (ProgressBar3D is null)
            {
                GD.PushError("Property `ProgressBar3D` is null.");
            }

            if (HealthLabel3D is null)
            {
                GD.PushError("Property `HealthLabel3D` is null.");
            }
        }

        if (!Engine.IsEditorHint())
        {
            if (EntityBody is IPlayable)
            {
                Visible = false;
            }

            if (HealthComponent is not null)
            {
                HealthComponent.HealthChanged += OnEntityHealthChanged;
            }
        }
        
        UpdateProgressBar3D();
        UpdateHealthLabel3D();
    }

    public override string[] _GetConfigurationWarnings()
    {
        var editedSceneInEditorRootNode = EditorInterface.Singleton.GetEditedSceneRoot();
        List<string> warnings = [];

        if (editedSceneInEditorRootNode != this) 
        {
            if (EntityBody is null)
            {
                warnings.Add("Property `EntityBody` is null.");
            }
            else if (EntityBody is not IEntity)
            {
                warnings.Add("Property `EntityBody` is not an `IEntity`.");
            }
        }

        if (HealthComponent is null)
        {
            warnings.Add("Property `HealthComponent` is null.");
        }

        if (ProgressBar3D is null)
        {
            warnings.Add("Property `ProgressBar3D` is null.");
        }

        if (HealthLabel3D is null)
        {
            warnings.Add("Property `HealthLabel3D` is null.");
        }
        
        return warnings.ToArray();
    }

    private void UpdateProgressBar3D()
    {
        if (ProgressBar3D is null)
        {
            if (!Engine.IsEditorHint())
            {
                GD.PushError("Property `ProgressBar3D` is null.");
            }

            return;
        }

        ProgressBar3D.Set("size", new Vector2(WidthSize, HeightSize));

        ProgressBar3D.Set("background_color", BackgroundColor);
        ProgressBar3D.Set("progress_color", HealthRemainingColor);

        if (Engine.IsEditorHint())
        {
            ProgressBar3D.Set("max_value", MaximumHealthInEditor);
            ProgressBar3D.Set("value", RemainingHealthInEditor);
        }
        else 
        {
            if (HealthComponent is null)
            {
                if (!Engine.IsEditorHint())
                {
                    GD.PushError("Property `HealthComponent` is null.");
                }

                return;
            }

            ProgressBar3D.Set("max_value", HealthComponent.MaximumHealth);
            ProgressBar3D.Set("value", HealthComponent.CurrentHealth);
        }
    }

    private void UpdateHealthLabel3D()
    {
        if (HealthLabel3D is null)
        {
            if (!Engine.IsEditorHint())
            {
                GD.PushError("Property `HealthLabel3D` is null.");
            }

            return;
        }

        if (Engine.IsEditorHint())
        {
            HealthLabel3D.Text = $"{(int)RemainingHealthInEditor} / {(int)MaximumHealthInEditor}";
        }
        else 
        {
            if (HealthComponent is null)
            {
                if (!Engine.IsEditorHint())
                {
                    GD.PushError("Property `HealthComponent` is null.");
                }

                return;
            }

            float currentHealth = HealthComponent.CurrentHealth;
            float maximumHealth = HealthComponent.MaximumHealth;

            HealthLabel3D.Text = $"{(int)currentHealth} / {(int)maximumHealth}";
        }
    }

    private void OnEntityHealthChanged(float oldHealth, float newHealth) 
    {
        UpdateProgressBar3D();
        UpdateHealthLabel3D();
    }
}
