using TowerProtect.Domain.Backend.Physics;
using TowerProtect.Domain.Model.Vectors;

namespace TowerProtect.Domain.Backend.Entities.Abstract.Dynamic;

public abstract class ShootableEntity(Vec2 position, double rotation, double speed,
    PhysicalProperties physicalProperties)
    : DynamicEntity(
        position, rotation, health: 1,
        physicalProperties
            .DefaultVelocity(Vec2.Radial(rotation, speed))
            .DefaultBounciness(1.0));
