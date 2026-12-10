using System.Collections.Generic;
using Godot;
using Game.Autoloads;

namespace Game.Entities.Components;

[GlobalClass, Tool]
public partial class EntityVisibleOnScreenNotifierComponent : VisibleOnScreenNotifier3D
{
    private PhysicsBody3D _entityBody;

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

    private EntityVisibleOnScreenNotifierComponent()
    {
        ScreenEntered += OnScreenEntered;
        ScreenExited += OnScreenExited;
    }

    public static List<IEntity> GetEntitiesVisibleOnScreen()
    {
        if (GameState.Instance is null)
        {
            GD.PushError("Property `GameState.Instance` is null.");
            return [];
        }

        return GameState.Instance.EntitiesVisibleOnScreen;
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

            if (GameState.Instance is null)
            {
                GD.PushError("Property `GameState.Instance` is null.");
            }
        }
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

        if (GameState.Instance is null)
        {
            warnings.Add("Property `GameState.Instance` is null.");
        }
        
        return warnings.ToArray();
    }

    private void OnScreenEntered()
    {
        if (EntityBody is null)
        {
            GD.PushError("Property `EntityBody` is null.");
            return;
        }
        
        if (EntityBody is not IEntity entity)
        {
            GD.PushError("Property `EntityBody` is not an `IEntity`.");
            return;
        }

        if (GameState.Instance is null)
        {
            GD.PushError("Property `GameState.Instance` is null.");
            return;
        }

        if (GameState.Instance.EntitiesVisibleOnScreen is null)
        {
            GD.PushError("Property `GameState.Instance.EntitiesVisibleOnScreen` is null.");
            return;
        }
        
        if (GameState.Instance.EntitiesVisibleOnScreen.Contains(entity)) {
            GD.PushWarning("Property `Entity` is already in the list of visible entities.");
            return;
        }

        GameState.Instance.EntitiesVisibleOnScreen.Add(entity);
    }

    private void OnScreenExited()
    {
        if (EntityBody is null)
        {
            GD.PushError("Property `EntityBody` is null.");
            return;
        }
        
        if (EntityBody is not IEntity entity)
        {
            GD.PushError("Property `EntityBody` is not an `IEntity`.");
            return;
        }

        if (GameState.Instance is null)
        {
            GD.PushError("Property `GameState.Instance` is null.");
            return;
        }

        if (GameState.Instance.EntitiesVisibleOnScreen is null)
        {
            GD.PushError("Property `GameState.Instance.EntitiesVisibleOnScreen` is null.");
            return;
        }

        if (!GameState.Instance.EntitiesVisibleOnScreen.Contains(entity)) 
        {
            GD.PushWarning("Property `Entity` is not in the list of visible entities.");
            return;
        }

        GameState.Instance.EntitiesVisibleOnScreen.Remove(entity);
    }
}