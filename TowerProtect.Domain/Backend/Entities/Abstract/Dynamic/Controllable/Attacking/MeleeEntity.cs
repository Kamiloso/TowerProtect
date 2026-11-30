using TowerProtect.Domain.Backend.Entities.World;
using TowerProtect.Domain.Backend.Physics;
using TowerProtect.Domain.Model.Vectors;

namespace TowerProtect.Domain.Backend.Entities.Abstract.Dynamic.Controllable.Attacking;

public abstract class MeleeEntity(Vec2 position, int health,
    IEntityController controller,
    PhysicalProperties physicalProperties)
    : AttackingEntity(position, health, controller, physicalProperties)
{
    public abstract double PunchRange { get; }
    public abstract double PunchForce { get; }
    public abstract int PunchDamage { get; }

    protected override void Attack()
    {
        foreach (var entity in Environment?.EntitiesSnapshot ?? [])
        {
            if (IsPunchTarget(entity) &&
                Vec2.Distance(Position, entity.Position) < PunchRange)
            {
                Punch(entity);
            }
        }
    }

    private void Punch(Entity entity)
    {
        Vec2 direction = (entity.Position - Position).Normalized;

        if (entity is DynamicEntity dynamicEntity)
        {
            dynamicEntity.Collider.Velocity = direction * PunchForce;
        }

        entity.Damage(PunchDamage);
    }

    protected abstract bool IsPunchTarget(Entity entity);
}
