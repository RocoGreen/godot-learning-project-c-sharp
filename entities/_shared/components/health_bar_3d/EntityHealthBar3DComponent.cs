using System;
using Godot;
using Game.Entities.Components.Health;
using System.Collections.Generic;

namespace Game.Entities.Components;

[GlobalClass, Tool]
public partial class EntityHealthBar3DComponent : Node3D
{
    [ExportGroup("Dependencies From Entity Scene")]
    [Export]
    private PhysicsBody3D EntityBody
    {
        get => field;

        set
        {
            if (Engine.IsEditorHint() & value is not IEntity)
            {
                GD.PrintErr("Provided `PhysicsBody3D` is not an `IEntity`.");
                return;
            }

            field = value;
            UpdateConfigurationWarnings();
        }
    }

    [Export]
    private EntityHealthComponent HealthComponent
    {
        get => field;

        set
        {
            field = value;

            if (Engine.IsEditorHint())
            {
                UpdateConfigurationWarnings();

                if (IsNodeReady())
                {
                    UpdateProgressBar3DAndHealthLabel3D();
                }
            }
        }
    }
    [ExportGroup("Dependencies From Component Scene")]
    [Export(PropertyHint.NodeType, "ProgressBar3D")]
    private Node ProgressBar3D
    {
        get => field;

        set
        {
            field = value;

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
        get => field;

        set
        {
            field = value;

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
        get => field;

        set
        {
            field = value;

            if (Engine.IsEditorHint() & IsNodeReady())
            {
                UpdateProgressBar3D();
            }
        }
    } = Colors.Black;

    [Export]
    private Color HealthRemainingColor
    {
        get => field;

        set
        {
            field = value;

            if (Engine.IsEditorHint() & IsNodeReady())
            {
                UpdateProgressBar3D();
            }
        }
    } = Colors.Green;
    
    [Export]
    private float WidthSize
    {
        get => field;

        set
        {
            field = value;

            if (Engine.IsEditorHint() & IsNodeReady())
            {
                UpdateProgressBar3D();
            }
        }
    } = 1.0f;
    
    [Export]
    private float HeightSize
    {
        get => field;

        set
        {
            field = value;

            if (Engine.IsEditorHint() & IsNodeReady())
            {
                UpdateProgressBar3D();
            }
        }
    } = 0.1f;

    [Export]
    private float RemainingHealthInEditor
    {
        get => field;

        set
        {
            field = Math.Max(value, 0.0f);

            if (Engine.IsEditorHint() & IsNodeReady())
            {
                UpdateProgressBar3DAndHealthLabel3D();
            }
        }
    } = 100.0f;

    [Export]
    private float MaximumHealthInEditor
    {
        get => field;

        set
        {
            field = Math.Max(value, 0.0f);

            if (Engine.IsEditorHint() & IsNodeReady())
            {
                UpdateProgressBar3DAndHealthLabel3D();
            }
        }
    } = 200.0f;

    [ExportGroup("Editor Actions")]
    [ExportToolButton("Update Progress Bar 3D")]
    private Callable UpdateProgressBar3DButtonInEditorAction => Callable.From(UpdateProgressBar3D);

    [ExportToolButton("Update Health Label 3D")]
    private Callable UpdateHealthLabel3DButtonInEditorAction => Callable.From(UpdateHealthLabel3D);

    public override void _EnterTree()
    {
        if (!Engine.IsEditorHint())
        {
            HealthComponent?.HealthChanged += OnHealthChanged;
        }
    }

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
        }
        
        UpdateProgressBar3DAndHealthLabel3D();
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

    public override void _ExitTree()
    {
        if (!Engine.IsEditorHint())
        {
            HealthComponent?.HealthChanged -= OnHealthChanged;
        }
    }

    private void UpdateProgressBar3DAndHealthLabel3D()
    {
        UpdateProgressBar3D();
        UpdateHealthLabel3D();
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

    private void OnHealthChanged(EntityHealthChangeInfo healthChangeInfo) 
    {
        UpdateProgressBar3DAndHealthLabel3D();
    }
}
