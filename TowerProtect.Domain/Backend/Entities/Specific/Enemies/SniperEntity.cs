using TowerProtect.Domain.Backend.Entities.Abstract.Dynamic.Controllable.Attacking;
using TowerProtect.Domain.Backend.Entities.World;
using TowerProtect.Domain.Backend.Physics;
using TowerProtect.Domain.Model.Gameplay.Entities;
using TowerProtect.Domain.Model.Vectors;

namespace TowerProtect.Domain.Backend.Entities.Specific.Enemies;

public sealed class SniperEntity(Vec2 position, IEntityController controller)
    : RangedEntity(
        position, health: 4,
        controller, new PhysicalProperties(size: ConstType.GetSize()))
{
    public override EntityType Type => ConstType;
    public override double MovementAcceleration => 64.0;

    protected override EntityType ShootableType => EntityType.EnemyProjectile;
    protected override double AttackInterval => 0.18;

    private const EntityType ConstType = EntityType.Sniper;
}
