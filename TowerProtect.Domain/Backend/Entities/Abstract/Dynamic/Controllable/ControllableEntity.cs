using TowerProtect.Domain.Backend.Entities.World;
using TowerProtect.Domain.Backend.Physics;
using TowerProtect.Domain.Model.Vectors;

namespace TowerProtect.Domain.Backend.Entities.Abstract.Dynamic.Controllable;

public abstract class ControllableEntity(Vec2 position, int health,
    IEntityController controller,
    PhysicalProperties physicalProperties)
    : DynamicEntity(
        position, rotation: 0f, health,
        physicalProperties
            .DefaultExponentialDrag(6.5)
            .DefaultLinearDrag(32.0))
{
    protected IEntityController Controller { get; } = controller;
    
    public abstract double MovementAcceleration { get; }
    public override bool RenderingActive => _inputReceived && base.RenderingActive;

    private bool _lastAttacking;
    private bool _inputReceived;

    public override void Update(double deltaTime)
    {
        if (Controller.TryProduceInput(out double rotation, out bool isMoving, out bool isAttacking))
        {
            Rotation = rotation;

            if (isMoving)
            {
                Collider.Velocity += Vec2.Radial(Rotation, MovementAcceleration) * deltaTime;
            }

            if (isAttacking) AttackUpdate(deltaTime, _lastAttacking);
            _lastAttacking = isAttacking;

            _inputReceived = true;
        }

        base.Update(deltaTime);
    }

    protected virtual void AttackUpdate(double deltaTime, bool lastAttacking) { }
}
