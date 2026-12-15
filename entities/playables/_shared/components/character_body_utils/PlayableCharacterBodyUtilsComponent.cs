using System;
using System.Collections.Generic;
using Godot;

namespace Game.Entities.Components;

[GlobalClass, Tool]
public partial class PlayableCharacterBodyUtilsComponent : Node
{
    [ExportGroup("Dependencies From Playable Scene")]
    [Export]
    private CharacterBody3D PlayableCharacterBody 
    { 
        get => field;
        
        set 
        {
            if (Engine.IsEditorHint() & value is not IPlayable)
            {
                GD.PrintErr("Provided `CharacterBody3D` is not an `IPlayable`.");
                return;
            }

            field = value;
            UpdateConfigurationWarnings();
        }
    }

    [ExportGroup("Movement Settings")]
    [ExportSubgroup("Diagonal and Flying Movement Settings")]
    [Export]
    private float MovementSpeedMetersPerSecond
    {
        get => field;

        set 
        {
            field = Math.Max(0.0f, value);
        }
    } = 20.0f;
    
    [Export]
    private float DecelerationSpeedMetersPerSecond
    {
        get => field;

        set 
        {
            field = Math.Max(0.0f, value);
        }
    } = 100.0f;
    
    [ExportSubgroup("Running Related Settings")]
    [Export]
    private float MovementSpeedMetersPerSecondWhenRunning
    {
        get => field;

        set 
        {
            field = Math.Max(0.0f, value);
        }
    } = 40.0f;
    
    [ExportSubgroup("Jumping Settings")]
    [Export]
    private float ImpulseForceMetersForJumping
    {
        get => field;
        
        set 
        {
            field = Math.Max(0.0f, value);
        }
    } = 8.0f;

    private bool Running { get; set; } = false;
    private bool Flying { get; set; } = false;

    private readonly List<DisableRequest> DisableRequests = [];

    private bool FlyingMovementRequestedThisFrame { get; set; } = false;
    private Vector3 FinalDiagonalMovementVelocityOfThisFrame { get; set; } = Vector3.Zero;
    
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
        if (Engine.IsEditorHint())
        {
            return;
        }

        if (DisableRequests.Count > 0)
        {
            return;
        }

        FlyingMovementRequestedThisFrame = false;
        FinalDiagonalMovementVelocityOfThisFrame = Vector3.Zero;

        HandleGravity(delta);

        HandleJumping();

        HandleRunningToggle();
        HandleFlyingToggle();

        HandleDiagonalMovement();
        HandleFlyingMovement();

        HandleDiagonalMovementDeceleration(delta);
        HandleFlyingMovementDeceleration(delta);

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

    public void AddDisableRequest(DisableRequest request)
    {
        if (request is null)
        {
            GD.PushError("Parameter `request` is null");
            return;
        }

        if (DisableRequests.Contains(request))
        {
            GD.PushError("Parameter `request` is already in array property `DisableRequests`");
            return;  
        }

        DisableRequests.Add(request);
    }

    public void RemoveDisableRequest(DisableRequest request)
    {
        if (request is null)
        {
            GD.PushError("Parameter `request` is null");
            return;
        }

        if (DisableRequests.Contains(request))
        {
            GD.PushError("Parameter `request` is not in array property `DisableRequests`");
            return;  
        }

        DisableRequests.Remove(request);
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
        finalVelocity.Y = ImpulseForceMetersForJumping;

        PlayableCharacterBody.Velocity = finalVelocity;
    }

    private void HandleDiagonalMovement()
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
                var leftVector = -PlayableCharacterBody.GlobalBasis.X.Normalized();
                var inputActionStrength = Input.GetActionStrength("move_left");

                finalVelocity += Vector3.Zero.Lerp(leftVector, inputActionStrength);
            }
            else if (Input.IsActionPressed("move_right"))
            {
                var rightVector = PlayableCharacterBody.GlobalBasis.X.Normalized();
                var inputActionStrength = Input.GetActionStrength("move_right");

                finalVelocity += Vector3.Zero.Lerp(rightVector, inputActionStrength);
            }
        }

        if (!(Input.IsActionPressed("move_forward") & Input.IsActionPressed("move_backward")))
        {
            if (Input.IsActionPressed("move_forward"))
            {
                var forwardVector = -PlayableCharacterBody.GlobalBasis.Z.Normalized();
                var inputActionStrength = Input.GetActionStrength("move_forward");

                finalVelocity += Vector3.Zero.Lerp(forwardVector, inputActionStrength);
            }
            else if (Input.IsActionPressed("move_backward"))
            {
                var backwardVector = PlayableCharacterBody.GlobalBasis.Z.Normalized();
                var inputActionStrength = Input.GetActionStrength("move_backward");

                finalVelocity += Vector3.Zero.Lerp(backwardVector, inputActionStrength);
            }
        }

        finalVelocity *= GetFinalMovementSpeed();

        if (finalVelocity != Vector3.Zero)
        {
            var finalPlayableVelocity = PlayableCharacterBody.Velocity;
            finalPlayableVelocity.X = finalVelocity.X;
            finalPlayableVelocity.Z = finalVelocity.Z;

            PlayableCharacterBody.Velocity = finalPlayableVelocity;
        }

        FinalDiagonalMovementVelocityOfThisFrame = finalVelocity;
    }

    private void HandleFlyingMovement()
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
        
        var finalVelocity = PlayableCharacterBody.Velocity;
        var flyingRequestedThisFrame = true;

        if (Input.IsActionPressed("ascend"))
        {
            finalVelocity.Y = GetFinalMovementSpeed();
        }
        else if (Input.IsActionPressed("descend"))
        {
            finalVelocity.Y = -GetFinalMovementSpeed();
        }
        else if (FinalDiagonalMovementVelocityOfThisFrame.Z != 0.0)
        {
            finalVelocity.Y = FinalDiagonalMovementVelocityOfThisFrame.Y;
        }
        else
        {
            flyingRequestedThisFrame = false;
        }
        
        PlayableCharacterBody.Velocity = finalVelocity;
        FlyingMovementRequestedThisFrame = flyingRequestedThisFrame;
    }

    private void HandleDiagonalMovementDeceleration(double delta)
    {
        var finalVelocity = PlayableCharacterBody.Velocity;

        if (finalVelocity.X != 0.0f & FinalDiagonalMovementVelocityOfThisFrame == Vector3.Zero)
        {
            finalVelocity.X = Mathf.MoveToward(
                finalVelocity.X, 
                0.0f, 
                DecelerationSpeedMetersPerSecond * (float)delta
            );
        }
        
        if (finalVelocity.Z != 0.0f & FinalDiagonalMovementVelocityOfThisFrame == Vector3.Zero)
        {
            finalVelocity.Z = Mathf.MoveToward(
                finalVelocity.Z, 
                0.0f, 
                DecelerationSpeedMetersPerSecond * (float)delta
            );
        }

        PlayableCharacterBody.Velocity = finalVelocity;
    }

    private void HandleFlyingMovementDeceleration(double delta)
    {
        if (!Flying)
        {
            return;
        }

        var finalVelocity = PlayableCharacterBody.Velocity;

        if (finalVelocity.Y != 0.0f & !FlyingMovementRequestedThisFrame)
        {
            finalVelocity.Y = Mathf.MoveToward(
                finalVelocity.Y, 
                0.0f, 
                DecelerationSpeedMetersPerSecond * (float)delta
            );
        }

        PlayableCharacterBody.Velocity = finalVelocity;
    }

    private void HandleFlyingToggle()
    {
        if (!Input.IsActionJustPressed("toggle_flying_mode")) 
        {
            return;
        }

        if (Flying)
        {
            Flying = false;
        }
        else
        {
            Flying = true;
        }
    }

    private void HandleRunningToggle()
    {
        if (Input.IsActionPressed("run"))
        {
            Running = true;
        }
        else
        {
            Running = false;
        }
    }

    private float GetFinalMovementSpeed()
    {
        if (Running)
        {
            return MovementSpeedMetersPerSecondWhenRunning;
        }
        else
        {
            return MovementSpeedMetersPerSecond;
        }
    }

    public partial class DisableRequest;
}
