using TowerProtect.Domain.Backend.Physics;
using TowerProtect.Domain.Inventions.Interfaces;
using TowerProtect.Domain.Model.Vectors;

namespace TowerProtect.Domain.Backend.Entities.Abstract.Dynamic;

public abstract class DynamicEntity(Vec2 position, double rotation, int health,
    PhysicalProperties physicalProperties)
    : Entity(position, rotation, health), IUpdateAware
{
    public DynamicCollider Collider { get; } = physicalProperties
        .DefaultPosition(position)
        .Build();

    public virtual void Update(double deltaTime)
    {
        Collider.Update(deltaTime);
        Position = Collider.Position;
    }
}
