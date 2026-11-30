using TowerProtect.Domain.Backend.Entities.Abstract.Dynamic.Controllable;
using TowerProtect.Domain.Backend.Entities.World;
using TowerProtect.Domain.Backend.Physics;
using TowerProtect.Domain.Model.Gameplay.Entities;
using TowerProtect.Domain.Model.Vectors;

namespace TowerProtect.Domain.Backend.Entities.Specific;

public sealed class MagicCrystalEntity(Vec2 position, IEntityController controller)
    : ControllableEntity(
        position, health: 10,
        controller, new PhysicalProperties(size: ConstType.GetSize()))
{
    public override EntityType Type => ConstType;
    public override double MovementAcceleration => 0.0;

    private const EntityType ConstType = EntityType.MagicCrystal;
}
