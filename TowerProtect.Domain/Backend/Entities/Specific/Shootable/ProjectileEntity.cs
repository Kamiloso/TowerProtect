using TowerProtect.Domain.Backend.Entities.Abstract.Dynamic;
using TowerProtect.Domain.Backend.Physics;
using TowerProtect.Domain.Model.Gameplay.Entities;
using TowerProtect.Domain.Model.Vectors;

namespace TowerProtect.Domain.Backend.Entities.Specific.Shootable;

public sealed class ProjectileEntity(Vec2 position, double rotation)
    : ShootableEntity(
        position, rotation, speed: 24.0,
        new PhysicalProperties(size: ConstType.GetSize()))
{
    public override EntityType Type => ConstType;

    private const EntityType ConstType = EntityType.Projectile;
}
