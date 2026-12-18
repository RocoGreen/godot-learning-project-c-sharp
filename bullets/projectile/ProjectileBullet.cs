using Godot;

namespace Game.Bullets;

[GlobalClass]
public partial class ProjectileBullet : CharacterBody3D
{
    [Signal]
    public delegate void LaunchedEventHandler();
    [Signal]
    public delegate void CollidedEventHandler(KinematicCollision3D collision);

    private bool GotLaunched { get; set; } = false;
    private bool IsAffectedByGravity { get; set; } = false;
    private bool CollidedOnce { get; set; } = false;

    public override void _PhysicsProcess(double delta)
    {
        if (!GotLaunched | CollidedOnce) 
        {
            return;
        }

        if (IsAffectedByGravity)
        {
            Velocity += GetGravity() * (float)delta;
        }

        KinematicCollision3D collision = MoveAndCollide(Velocity * (float)delta);

        if (collision is null) 
        {
            return;
        }

        CollidedOnce = true;
        EmitSignal(SignalName.Collided, collision);
    }

    public void Launch(
        Vector3 fromGlobalPosition, Vector3 towardsGlobalPosition, 
        float atSpeedMetersPerSecond, bool affectedByGravity = false, 
        float withUpTiltMeters = 0.0f
    ) 
    {
        if (fromGlobalPosition == towardsGlobalPosition)
        {
            GD.PushError(
                "Parameters `fromGlobalPosition` and `towardsGlobalPosition` are equal."
            );
            return;
        }

        if (atSpeedMetersPerSecond == 0.0f)
        {
            GD.PushError("Parameter `atSpeedMetersPerSecond` is `0.0f`.");
            return;
        }

        LaunchAtDirection(
            fromGlobalPosition,
            fromGlobalPosition.DirectionTo(towardsGlobalPosition),
            atSpeedMetersPerSecond,
            affectedByGravity,
            withUpTiltMeters
        );
    }

    public void LaunchAtDirection(
        Vector3 fromGlobalPosition, Vector3 atDirectionVector, 
        float atSpeedMetersPerSecond, bool affectedByGravity = false, 
        float withUpTiltMeters = 0.0f
    ) 
    {
        if (atDirectionVector == Vector3.Zero)
        {
            GD.PushError("Parameter `atDirectionVector` is `Vector3.Zero`.");
            return;
        }

        if (atSpeedMetersPerSecond == 0.0f)
        {
            GD.PushError("Parameter `atSpeedMetersPerSecond` is `0.0f`.");
            return;
        }

        GlobalPosition = fromGlobalPosition;

        var finalVelocity = atDirectionVector * atSpeedMetersPerSecond;
        finalVelocity.Y += withUpTiltMeters;

        Velocity = finalVelocity;

        IsAffectedByGravity = affectedByGravity;

        GotLaunched = true;
        EmitSignal(SignalName.Launched);
    }
}
