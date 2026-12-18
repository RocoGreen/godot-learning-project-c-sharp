using System.Collections.Generic;
using Game.Bullets;
using Godot;
using Game.Autoloads;

namespace Game.Entities.Components;

[GlobalClass, Tool]
public partial class PlayableTestArcingProjectileWeapon1Component : Node3D
{
    [ExportGroup("Dependencies From Playable Scene")]
    [Export]
    private PhysicsBody3D PlayableBody
    {
        get => field;

        set
        {
            field = value;
            UpdateConfigurationWarnings();
        }
    }

    [Export]
    private PlayablePlayerCameraComponent PlayerCameraComponent
    {
        get => field;

        set
        {
            field = value;
            UpdateConfigurationWarnings();
        }
    }

    [Export]
    private Marker3D BulletSpawnPositionAnchorMarker3D
    {
        get => field;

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
            if (PlayableBody is null)
            {
                GD.PushError("Property `PlayableBody` is null.");
            }
            else if (PlayableBody is not IPlayable)
            {
                GD.PushError("Property `PlayableBody` is not an `IPlayable`.");
            }

            if (PlayerCameraComponent is null)
            {
                GD.PushError("Property `PlayerCameraComponent` is null.");
            }

            if (BulletSpawnPositionAnchorMarker3D is null)
            {
                GD.PushError("Property `BulletSpawnPositionAnchorMarker3D` is null.");
            }
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        if (Engine.IsEditorHint())
        {
            return;
        }

        if (GameState.Instance.IsGUIDisplayed())
        {
            return;
        }
        
        if (!Input.IsActionJustPressed("primary_fire"))
        {
            return;
        }

        CreateThenLanchBullet();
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

            if (PlayerCameraComponent is null)
            {
                warnings.Add("Property `PlayerCameraComponent` is null.");
            }

            if (BulletSpawnPositionAnchorMarker3D is null)
            {
                warnings.Add("Property `BulletSpawnPositionAnchorMarker3D` is null.");
            }
        }
        
        return warnings.ToArray();
    }

    private void CreateThenLanchBullet()
    {
        var bullet = PlayableTestArcingProjectileWeapon1Bullet.Create(PlayableBody, 10.0f);

        AddChild(bullet);

        bullet.Launch(
            BulletSpawnPositionAnchorMarker3D.GlobalPosition,
            PlayerCameraComponent.GetPositionToPointAtAimDirection(),
            50.0f,
            true,
            2.0f
        );
    }
}