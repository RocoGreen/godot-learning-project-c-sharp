using System;
using System.Collections.Generic;
using Godot;

namespace Game.Entities.Components;

[GlobalClass, Tool]
public partial class PlayableCharacterBodyUtilsComponent : Node
{
    private CharacterBody3D _playableCharacterBody;

    private float _diagonalAndFlyingMovementSpeed = 20.0f;

    private float _diagonalAndFlyingMovementDecelerationSpeed = 100.0f;

    private float _diagonalAndFlyingMovementSpeedWhenRunning = 40.0f;

    private float _jumpingForce = 8.0f;

    [ExportGroup("Dependencies From Playable Scene")]
    [Export]
    private CharacterBody3D PlayableCharacterBody 
    { 
        get => _playableCharacterBody;
        
        set 
        {
            _playableCharacterBody = value;
            UpdateConfigurationWarnings();
        }
    }

    [ExportGroup("Movement Settings")]
    [ExportSubgroup("Diagonal and Flying Movement Settings")]
    [Export]
    private float DiagonalAndFlyingMovementSpeed 
    {
        get => _diagonalAndFlyingMovementSpeed;

        set 
        {
            _diagonalAndFlyingMovementSpeed = MathF.Max(0.0f, value);
        }
    }
    
    [Export]
    private float DiagonalAndFlyingMovementDecelerationSpeed 
    {
        get => _diagonalAndFlyingMovementDecelerationSpeed;

        set 
        {
            _diagonalAndFlyingMovementDecelerationSpeed = MathF.Max(0.0f, value);
        }
    }
    
    [ExportSubgroup("Running Related Settings")]
    [Export]
    private float DiagonalAndFlyingMovementSpeedWhenRunning
    {
        get => _diagonalAndFlyingMovementSpeedWhenRunning;

        set 
        {
            _diagonalAndFlyingMovementSpeedWhenRunning = MathF.Max(0.0f, value);
        }
    }
    
    [ExportSubgroup("Jumping Settings")]
    [Export]
    private float JumpingForce
    {
        get => _jumpingForce;
        
        set 
        {
            _jumpingForce = MathF.Max(0.0f, value);
        }
    }

    private bool Running { get; set; } = false;
    private bool Flying { get; set; } = false;

    private List<FullDisableRequest> FullDisableRequests { get; } = [];

    public override void _Ready()
    {
        if (!Engine.IsEditorHint())
        {
            if (PlayableCharacterBody is null)
            {
                GD.PushError("Property `PlayableCharacterBody` is null.");
            }
            else if (PlayableCharacterBody is not IPlayable)
            {
                GD.PushError("Property `PlayableCharacterBody` is not an `IPlayable`.");
            }
        }
    }

    public override void _PhysicsProcess(double delta)
    {
        if (Engine.IsEditorHint()) return;
        if (FullDisableRequests.Count > 0) return;

        HandleGravity(delta);

        HandleJumping();

        HandleRunningToggle();

        HandleFlyingToggle();

        HandleDiagonalAndFlyingMovement(delta);

        PlayableCharacterBody.MoveAndSlide();
    }

    public override string[] _GetConfigurationWarnings()
    {
        var editedSceneInEditorRootNode = EditorInterface.Singleton.GetEditedSceneRoot();
        List<string> warnings = [];

        if (editedSceneInEditorRootNode != this) 
        {
            if (PlayableCharacterBody is null)
            {
                warnings.Add("Property `PlayableCharacterBody` is null.");
            }
            else if (PlayableCharacterBody is not IPlayable)
            {
                warnings.Add("Property `PlayableCharacterBody` is not an `IPlayable`.");
            }
        }
        
        return warnings.ToArray();
    }

    public void AddFullDisableRequest(FullDisableRequest request)
    {
        if (request is null)
        {
            GD.PushError("Parameter `request` is null");
            return;
        }

        if (FullDisableRequests.Contains(request))
        {
            GD.PushError("Parameter `request` is already in array property `FullDisableRequests`");
            return;  
        }

        FullDisableRequests.Add(request);
    }

    public void RemoveFullDisableRequest(FullDisableRequest request)
    {
        if (request is null)
        {
            GD.PushError("Parameter `request` is null");
            return;
        }

        if (FullDisableRequests.Contains(request))
        {
            GD.PushError("Parameter `request` is not in array property `FullDisableRequests`");
            return;  
        }

        FullDisableRequests.Remove(request);
    }

    private void HandleGravity(double delta)
    {
        if (PlayableCharacterBody is null)
        {
            GD.PushError("Property `PlayableCharacterBody` is null.");
            return;
        }

        if (PlayableCharacterBody.IsOnFloor()) 
        {
            return;
        }

        PlayableCharacterBody.Velocity += PlayableCharacterBody.GetGravity() * (float)delta;
    }

    private void HandleJumping()
    {
        if (PlayableCharacterBody is null)
        {
            GD.PushError("Property `PlayableCharacterBody` is null.");
            return;
        }

        if (!Input.IsActionJustPressed("jump") | !PlayableCharacterBody.IsOnFloor()) 
        {
            return;
        }

        var finalVelocity = PlayableCharacterBody.Velocity;
        finalVelocity.Y = JumpingForce;

        PlayableCharacterBody.Velocity = finalVelocity;
    }

    private void HandleDiagonalAndFlyingMovement(double delta)
    {
        if (PlayableCharacterBody is null)
        {
            GD.PushError("Property `PlayableCharacterBody` is null.");
            return;
        }

        var finalVelocity = Vector3.Zero;

        if (!(Input.IsActionPressed("move_left") & Input.IsActionPressed("move_right")))
        {
            if (Input.IsActionPressed("move_left"))
            {
                var playableLeftVector = -PlayableCharacterBody.GlobalBasis.X.Normalized();
                var moveLeftActionStrength = Input.GetActionStrength("move_left");

                finalVelocity += playableLeftVector * moveLeftActionStrength;
            }
            else if (Input.IsActionPressed("move_right"))
            {
                var playableRightVector = PlayableCharacterBody.GlobalBasis.X.Normalized();
                var moveRightActionStrength = Input.GetActionStrength("move_right");

                finalVelocity += playableRightVector * moveRightActionStrength;
            }
        }

        if (!(Input.IsActionPressed("move_forward") & Input.IsActionPressed("move_backward")))
        {
            if (Input.IsActionPressed("move_forward"))
            {
                var playableForwardVector = -PlayableCharacterBody.GlobalBasis.Z.Normalized();
                var moveForwardActionStrength = Input.GetActionStrength("move_forward");

                finalVelocity += playableForwardVector * moveForwardActionStrength;
            }
            else if (Input.IsActionPressed("move_backward"))
            {
                var playableBackwardVector = PlayableCharacterBody.GlobalBasis.Z.Normalized();
                var moveBackwardActionStrength = Input.GetActionStrength("move_backward");

                finalVelocity += playableBackwardVector * moveBackwardActionStrength;
            }
        }

        finalVelocity *= GetFinalDiagonalAndFlyingMovementSpeed();

        if (finalVelocity != Vector3.Zero)
        {
            var finalPlayableVelocity = PlayableCharacterBody.Velocity;
            finalPlayableVelocity.X = finalVelocity.X;
            finalPlayableVelocity.Z = finalVelocity.Z;

            PlayableCharacterBody.Velocity = finalPlayableVelocity;
        }
        else
        {
            DoDiagonalMovementDeceleration(delta);
        }

        HandleFlyingMovement(finalVelocity, delta);
    }

    private void HandleFlyingMovement(Vector3 finalDiagonalMovementVelocity, double delta)
    {
        if (PlayableCharacterBody is null)
        {
            GD.PushError("Property `PlayableCharacterBody` is null.");
            return;
        }

        if (!Flying) 
        {
            return;
        }

        var finalPlayableVelocity = PlayableCharacterBody.Velocity;

        if (Input.IsActionPressed("ascend"))
        {
            finalPlayableVelocity.Y = GetFinalDiagonalAndFlyingMovementSpeed();;
        }
        else if (Input.IsActionPressed("descend"))
        {
            finalPlayableVelocity.Y = -GetFinalDiagonalAndFlyingMovementSpeed();;
        }
        else if (finalDiagonalMovementVelocity.Z != 0.0)
        {
            finalPlayableVelocity.Y = finalDiagonalMovementVelocity.Y;
        }
        else
        {
            DoFlyingMovementDeceleration(delta);
            return;
        }
        
        PlayableCharacterBody.Velocity = finalPlayableVelocity;
    }

    private void DoDiagonalMovementDeceleration(double delta)
    {
        var decelerationSpeed = DiagonalAndFlyingMovementDecelerationSpeed * (float)delta;

        var finalVelocity = PlayableCharacterBody.Velocity;
        finalVelocity.X = Mathf.MoveToward(finalVelocity.X, 0.0f, decelerationSpeed);
        finalVelocity.Z = Mathf.MoveToward(finalVelocity.Z, 0.0f, decelerationSpeed);

        PlayableCharacterBody.Velocity = finalVelocity;
    }

    private void DoFlyingMovementDeceleration(double delta)
    {
        var decelerationSpeed = DiagonalAndFlyingMovementDecelerationSpeed * (float)delta;

        var finalVelocity = PlayableCharacterBody.Velocity;
        finalVelocity.Y = Mathf.MoveToward(finalVelocity.Y, 0.0f, decelerationSpeed);

        PlayableCharacterBody.Velocity = finalVelocity;
    }

    private void HandleFlyingToggle()
    {
        if (!Input.IsActionJustPressed("toggle_flying_mode")) return;

        Flying = !Flying;
    }

    private void HandleRunningToggle()
    {
        Running = Input.IsActionPressed("run");
    }

    private float GetFinalDiagonalAndFlyingMovementSpeed()
    {
        if (Running)
        {
            return DiagonalAndFlyingMovementSpeedWhenRunning;
        }
        else
        {
            return DiagonalAndFlyingMovementSpeed;
        }
    }

    public partial class FullDisableRequest;
}
