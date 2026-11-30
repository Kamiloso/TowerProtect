using TowerProtect.Domain.Backend.Entities.Abstract.Dynamic.Controllable.Attacking;
using TowerProtect.Domain.Backend.Entities.World;
using TowerProtect.Domain.Backend.Physics;
using TowerProtect.Domain.Model.Gameplay.Entities;
using TowerProtect.Domain.Model.Vectors;

namespace TowerProtect.Domain.Backend.Entities.Specific;

public sealed class PlayerEntity(Vec2 position, IEntityController controller)
    : RangedEntity(
        position, health: 5,
        controller, new PhysicalProperties(size: ConstType.GetSize()))
{
    public override EntityType Type => ConstType;
    public override double MovementAcceleration => 128.0;
    public override bool IsRoot => true;

    protected override EntityType ShootableType => EntityType.Projectile;
    protected override double AttackInterval => 0.18;

    protected override void BeforeDeath()
    {
        Environment?.Spawn(Position, EntityType.RootSentiel);

        base.BeforeDeath();
    }

    private const EntityType ConstType = EntityType.Player;
}
