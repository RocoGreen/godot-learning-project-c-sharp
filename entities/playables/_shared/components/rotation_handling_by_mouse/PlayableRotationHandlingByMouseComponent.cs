using System;
using System.Collections.Generic;
using Godot;

namespace Game.Entities.Components;

[GlobalClass, Tool]
public partial class PlayableRotationHandlingByMouseComponent : Node
{
    [ExportGroup("Dependencies From Playable Scene")]
    [Export]
    private PhysicsBody3D PlayableBody 
    { 
        get => field;
        
        set 
        {
            if (Engine.IsEditorHint() & value is not IPlayable)
            {
                GD.PrintErr("Provided `PhysicsBody3D` is not an `IPlayable`.");
                return;
            }

            field = value;
            UpdateConfigurationWarnings();
        }
    }

    [ExportGroup("Rotation Settings")]
    [Export]
    private float MouseSensitivity
    {
        get => field;
        
        set 
        {
            field = Math.Max(0.0f, value);
        }
    } = 0.001f;

    private float PlayableRotationX { 
        get => field;

        set
        {
            field = Math.Clamp(value, -MathF.PI / 2.0f, MathF.PI / 2.0f);
        }
    }

    private float PlayableRotationY { get; set; } = 0.0f;

    public override void _Ready()
    {
        if (!Engine.IsEditorHint())
        {
            if (PlayableBody is null)
            {
                GD.PushError("Property `PlayableBody` is null.");
            }
            else if (PlayableBody is not IPlayable)
            {
                GD.PushError("Property `PlayableBody` is not an `IPlayable`.");
            }
        }

        if (!Engine.IsEditorHint())
        {
            Input.MouseMode = Input.MouseModeEnum.Captured;
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        if (Engine.IsEditorHint())
        {
            return;
        }

        PlayableBody.Basis = new Basis(
			new Quaternion(Vector3.Up, PlayableRotationY) 
			* 
			new Quaternion(Vector3.Right, PlayableRotationX)
		);
    }

    public override void _Input(InputEvent @event)
    {
        if (Engine.IsEditorHint())
        {
            return;
        }

        if (@event is not InputEventMouseMotion inputEvent)
        {
            return;
        }

        float finalPlayableRotationX = PlayableRotationX;

        finalPlayableRotationX += -inputEvent.ScreenRelative.Y * MouseSensitivity;
        finalPlayableRotationX = Math.Clamp(finalPlayableRotationX, -MathF.PI / 2.0f, MathF.PI / 2.0f);

        PlayableRotationX = finalPlayableRotationX;
        PlayableRotationY += -inputEvent.ScreenRelative.X * MouseSensitivity;
    }

    public override string[] _GetConfigurationWarnings()
    {
        var editedSceneInEditorRootNode = EditorInterface.Singleton.GetEditedSceneRoot();
        List<string> warnings = [];

        if (editedSceneInEditorRootNode != this) 
        {
            if (PlayableBody is null)
            {
                warnings.Add("Property `PlayableBody` is null.");
            }
            else if (PlayableBody is not IPlayable)
            {
                warnings.Add("Property `PlayableBody` is not an `IPlayable`.");
            }
        }
        
        return warnings.ToArray();
    }
}
