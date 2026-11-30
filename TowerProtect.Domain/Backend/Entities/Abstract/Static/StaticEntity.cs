using TowerProtect.Domain.Model.Vectors;

namespace TowerProtect.Domain.Backend.Entities.Abstract.Static;

public abstract class StaticEntity(Vec2 position) : Entity(
    position, rotation: 0f, health: 1);
