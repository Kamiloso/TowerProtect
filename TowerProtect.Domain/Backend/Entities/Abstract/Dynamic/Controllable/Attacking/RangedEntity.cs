using TowerProtect.Domain.Backend.Entities.World;
using TowerProtect.Domain.Backend.Physics;
using TowerProtect.Domain.Model.Gameplay.Entities;
using TowerProtect.Domain.Model.Vectors;

namespace TowerProtect.Domain.Backend.Entities.Abstract.Dynamic.Controllable.Attacking;

public abstract class RangedEntity(Vec2 position, int health,
    IEntityController controller,
    PhysicalProperties physicalProperties)
    : AttackingEntity(position, health, controller, physicalProperties)
{
    protected abstract EntityType ShootableType { get; }

    protected override void Attack()
    {
        Environment?.Shoot(Position, Rotation, ShootableType);
    }
}
