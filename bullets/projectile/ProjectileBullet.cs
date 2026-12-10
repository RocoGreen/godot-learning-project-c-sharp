using Godot;

namespace Game.Bullets;

[GlobalClass]
public partial class ProjectileBullet : CharacterBody3D
{
    private bool _launched = false;
    private bool _affectedByGravity = false;
    private bool _collided = false;

    public delegate void LaunchedDelegate();
    public delegate void CollidedDelegate(KinematicCollision3D collision);
    
    public event LaunchedDelegate Launched;
    public event CollidedDelegate Collided;

    public override void _PhysicsProcess(double delta)
    {
        if (!_launched | _collided) return;

        if (_affectedByGravity)
        {
            Velocity += GetGravity() * (float)delta;
        }

        KinematicCollision3D collision = MoveAndCollide(Velocity * (float)delta);

        if (collision is null) return;

        _collided = true;
        Collided?.Invoke(collision);
    }

    public void Launch(
        Vector3 fromPosition, Vector3 towardsPosition, float atSpeed,
        bool affectedByGravity = false, float withUpTilt = 0.0f
    ) 
    {
        LookAtFromPosition(fromPosition, towardsPosition);

        var finalVelocity = -GlobalBasis.Z.Normalized() * atSpeed;
        finalVelocity.Y += withUpTilt;

        Velocity = finalVelocity;

        _affectedByGravity = affectedByGravity;

        _launched = true;
        Launched?.Invoke();
    }

    public void LaunchAtDirection(
        Vector3 fromPosition, Vector3 atDirection, float atSpeed,
        bool affectedByGravity = false, float withUpTilt = 0.0f
    ) 
    {
        GlobalPosition = fromPosition;

        var finalVelocity = atDirection * atSpeed;
        finalVelocity.Y += withUpTilt;

        Velocity = finalVelocity;

        _affectedByGravity = affectedByGravity;

        _launched = true;
        Launched?.Invoke();
    }
}
