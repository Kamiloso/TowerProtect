using System;
using System.Collections.Generic;
using TowerProtect.Domain.Backend.Entities.Abstract;
using TowerProtect.Domain.Model.Gameplay.Entities;
using TowerProtect.Domain.Model.Vectors;

namespace TowerProtect.Domain.Backend.Entities.World;

public interface ILocalEntityEnvironment
{
    public IEnumerable<Entity> EntitiesView { get; }
    public IEnumerable<Entity> EntitiesSnapshot { get; }

    void Detach(Entity entity);
    void Spawn(Vec2 position, EntityType entityType);
    void Shoot(Vec2 position, double rotation, EntityType entityType);
    void ForEntitiesInRange(bool snapshot, Action<Entity> action);
}
