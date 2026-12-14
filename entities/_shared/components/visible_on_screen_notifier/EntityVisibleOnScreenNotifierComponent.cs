using System.Collections.Generic;
using Godot;

namespace Game.Entities.Components;

[GlobalClass, Tool]
public partial class EntityVisibleOnScreenNotifierComponent : VisibleOnScreenNotifier3D
{
    private EntityVisibleOnScreenNotifierComponent()
    {
        ScreenEntered += OnScreenEntered;
        ScreenExited += OnScreenExited;
    }

    public static List<IEntity> EntitiesVisibleOnScreen { get; private set; } = [];

    [ExportGroup("Dependencies From Entity Scene")]
    [Export]
    private PhysicsBody3D EntityBody
    {
        get;

        set
        {
            field = value;

            UpdateConfigurationWarnings();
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

            if (EntitiesVisibleOnScreen is null) 
            {
                GD.PushError("Property `EntitiesVisibleOnScreen` is null.");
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

        if (EntitiesVisibleOnScreen is null) 
        {
            GD.PushError("Property `EntitiesVisibleOnScreen` is null.");
            return;
        }
        
        if (EntitiesVisibleOnScreen.Contains(entity)) {
            GD.PushError("Property `Entity` is already in `EntitiesVisibleOnScreen` array property.");
            return;
        }

        EntitiesVisibleOnScreen.Add(entity);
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

        if (EntitiesVisibleOnScreen is null) 
        {
            GD.PushError("Property `EntitiesVisibleOnScreen` is null.");
            return;
        }

        if (!EntitiesVisibleOnScreen.Contains(entity)) 
        {
            GD.PushError("Property `Entity` is not in `EntitiesVisibleOnScreen` array property.");
            return;
        }

        EntitiesVisibleOnScreen.Remove(entity);
    }
}