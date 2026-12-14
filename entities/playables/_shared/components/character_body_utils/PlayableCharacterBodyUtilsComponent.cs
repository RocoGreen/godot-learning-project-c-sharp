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
        get;

        set 
        {
            field = value;
            UpdateConfigurationWarnings();
        }
    }

    [ExportGroup("Movement Settings")]
    [ExportSubgroup("Diagonal and Flying Movement Settings")]
    [Export]
    private float DiagonalAndFlyingMovementSpeed 
    {
        get;

        set 
        {
            field = MathF.Max(0.0f, value);
        }
    } = 20.0f;
    
    [Export]
    private float DiagonalAndFlyingMovementDecelerationSpeed 
    {
        get;

        set 
        {
            field = MathF.Max(0.0f, value);
        }
    } = 100.0f;
    
    [ExportSubgroup("Running Related Settings")]
    [Export]
    private float DiagonalAndFlyingMovementSpeedWhenRunning
    {
        get;

        set 
        {
            field = MathF.Max(0.0f, value);
        }
    } = 40.0f;
    
    [ExportSubgroup("Jumping Settings")]
    [Export]
    private float JumpingForce
    {
        get;

        set 
        {
            field = MathF.Max(0.0f, value);
        }
    } = 8.0f;

    private bool RunningRequestedByPlayer { get; set; } = false;
    private bool FlyingRequestedByPlayer { get; set; } = false;

    private readonly List<DisableRequest> DisableRequests = [];
    private readonly List<FlyingRequest> FlyingRequests = [];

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
        if (DisableRequests.Count > 0) return;

        HandleGravity(delta);

        HandleJumping();

        HandleRunningRequestedByPlayerToggle();

        HandleFlyingRequestedByPlayerToggle();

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

    public void AddDisableRequest(DisableRequest request)
    {
        if (request is null)
        {
            GD.PushError("Parameter `request` is null.");
            return;
        }

        if (DisableRequests.Contains(request))
        {
            GD.PushError("Parameter `request` is already in array property `DisableRequests`.");
            return;  
        }

        DisableRequests.Add(request);
    }

    public void RemoveDisableRequest(DisableRequest request)
    {
        if (request is null)
        {
            GD.PushError("Parameter `request` is null.");
            return;
        }

        if (!DisableRequests.Contains(request))
        {
            GD.PushError("Parameter `request` is not in array property `DisableRequests`.");
            return;  
        }

        DisableRequests.Remove(request);
    }

    public void AddFlyingRequest(FlyingRequest request)
    {
        if (request is null)
        {
            GD.PushError("Parameter `request` is null.");
            return;
        }

        if (FlyingRequests.Contains(request))
        {
            GD.PushError("Parameter `request` is already in array property `FlyingRequests`.");
            return;  
        }

        FlyingRequests.Add(request);
    }

    public void RemoveFlyingRequest(FlyingRequest request)
    {
        if (request is null)
        {
            GD.PushError("Parameter `request` is null.");
            return;
        }

        if (!FlyingRequests.Contains(request))
        {
            GD.PushError("Parameter `request` is not in array property `FlyingRequests`.");
            return;  
        }

        FlyingRequests.Remove(request);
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

        if (!IsFlying()) 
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

    private void HandleFlyingRequestedByPlayerToggle()
    {
        if (!Input.IsActionJustPressed("toggle_flying_mode")) return;

        if (FlyingRequestedByPlayer)
        {
            FlyingRequestedByPlayer = false;
        }
        else
        {
            FlyingRequestedByPlayer = true;
        }
    }

    private void HandleRunningRequestedByPlayerToggle()
    {
        if (Input.IsActionPressed("run"))
        {
            RunningRequestedByPlayer = true;
        }
        else
        {
            RunningRequestedByPlayer = false;
        }
    }

    private float GetFinalDiagonalAndFlyingMovementSpeed()
    {
        if (RunningRequestedByPlayer)
        {
            return DiagonalAndFlyingMovementSpeedWhenRunning;
        }
        else
        {
            return DiagonalAndFlyingMovementSpeed;
        }
    }

    private bool IsFlying()
    {
        if (FlyingRequestedByPlayer)
        {
            return true;
        }

        if (FlyingRequests.Count > 0)
        {
            return true;
        }

        return false;
    }

    public class DisableRequest;
    public class FlyingRequest;
}
