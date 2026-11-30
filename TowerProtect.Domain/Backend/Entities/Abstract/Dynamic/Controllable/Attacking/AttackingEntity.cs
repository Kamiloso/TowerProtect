using TowerProtect.Domain.Backend.Entities.World;
using TowerProtect.Domain.Backend.Physics;
using TowerProtect.Domain.Model.Vectors;

namespace TowerProtect.Domain.Backend.Entities.Abstract.Dynamic.Controllable.Attacking;

public abstract class AttackingEntity(Vec2 position, int health,
    IEntityController controller,
    PhysicalProperties physicalProperties)
    : ControllableEntity(position, health, controller, physicalProperties)
{
    protected abstract double AttackInterval { get; }
    private double _cooldown = 0.0;

    public override void Update(double deltaTime)
    {
        _cooldown -= deltaTime;

        base.Update(deltaTime);
    }

    protected override void AttackUpdate(double deltaTime, bool lastAttacking)
    {
        if (_cooldown <= 0.0)
        {
            Attack();
            _cooldown = AttackInterval;
        }
    }

    protected abstract void Attack();
}
