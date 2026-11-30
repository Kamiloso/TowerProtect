using System;

namespace TowerProtect.Domain.Backend.Entities.World.ControllerImpl;

// TODO: Implement pathfinding or something more interesting

public class WanderController(
    Random rng,
    double maxTurnSpeed = 0.05,
    double turnJitter = 0.015,
    double damping = 0.96) : IEntityController
{
    private double _rotation = rng.NextDouble() * Math.Tau;
    private double _angularVelocity;

    public bool TryProduceInput(out double rotation, out bool isMoving, out bool isAttacking)
    {
        _angularVelocity += (rng.NextDouble() * 2.0 - 1.0) * turnJitter;
        _angularVelocity *= damping;
        _angularVelocity = Math.Clamp(_angularVelocity, -maxTurnSpeed, maxTurnSpeed);

        _rotation = (_rotation + _angularVelocity) % Math.Tau;
        rotation = _rotation;

        isMoving = true;
        isAttacking = true;

        return true;
    }
}
