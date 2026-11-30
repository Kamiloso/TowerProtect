using TowerProtect.Domain.Backend.Entities.Abstract;
using TowerProtect.Domain.Backend.Entities.Abstract.Dynamic.Controllable.Attacking;
using TowerProtect.Domain.Backend.Entities.World;
using TowerProtect.Domain.Backend.Physics;
using TowerProtect.Domain.Model.Gameplay.Entities;
using TowerProtect.Domain.Model.Vectors;

namespace TowerProtect.Domain.Backend.Entities.Specific.Enemies;

public sealed class MonsterEntity(Vec2 position, IEntityController controller)
    : MeleeEntity(
        position, health: 5,
        controller, new PhysicalProperties(size: ConstType.GetSize()))
{
    public override EntityType Type => ConstType;
    public override double MovementAcceleration => 64.0;

    public override double PunchRange => 1.0;
    public override double PunchForce => 25.0;
    public override int PunchDamage => 1;
    protected override double AttackInterval => 0.5;

    protected override bool IsPunchTarget(Entity entity)
    {
        return entity.Type is EntityType.Player or EntityType.Animal;
    }

    private const EntityType ConstType = EntityType.Monster;
}
