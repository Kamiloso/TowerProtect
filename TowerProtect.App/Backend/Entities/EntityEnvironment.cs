using AutoInterfaceAttributes;
using System;
using System.Collections.Generic;
using System.Linq;
using TowerProtect.Domain.Backend.Entities.Abstract;
using TowerProtect.Domain.Backend.Entities.World;
using TowerProtect.Domain.Config;
using TowerProtect.Domain.Model.Gameplay.Entities;
using TowerProtect.Domain.Model.Vectors;

namespace TowerProtect.App.Backend.Entities;

partial interface IEntityEnvironment : ILocalEntityEnvironment;

[AutoInterface]
internal class EntityEnvironment(EntityConfig cfg) : IEntityEnvironment
{
    private readonly Dictionary<Guid, Entity> _entities = [];

    public IEnumerable<Entity> EntitiesView => _entities.Values;
    public IEnumerable<Entity> EntitiesSnapshot => _entities.Values.ToList().Where(e => e.IsAttached);

    public event Action<Entity>? OnAttachEvent;
    public event Action<Entity>? OnDetachEvent;
    public event Action<Vec2, EntityType>? OnSpawnEvent;
    public event Action<Vec2, double, EntityType>? OnShootEvent;

    public void Attach(Entity entity)
    {
        if (entity.IsAttached)
            throw new InvalidOperationException("Entity is already attached");

        if (_entities.TryAdd(entity.Guid, entity))
        {
            entity.Environment = this;
            OnAttachEvent?.Invoke(entity);
        }
    }

    void ILocalEntityEnvironment.Detach(Entity entity)
    {
        if (_entities.Remove(entity.Guid))
        {
            entity.Environment = null;
            OnDetachEvent?.Invoke(entity);
        }
    }

    public void Spawn(Vec2 position, EntityType entityType)
        => OnSpawnEvent?.Invoke(position, entityType);

    public void Shoot(Vec2 position, double rotation, EntityType entityType)
        => OnShootEvent?.Invoke(position, rotation, entityType);

    public void ForEntitiesInRange(bool snapshot, Action<Entity> action)
    {
        var iterated = new HashSet<Entity>(ReferenceEqualityComparer.Instance);
        var enumerable = snapshot ? EntitiesSnapshot : EntitiesView;

        foreach (var root in enumerable.Where(e => e.IsRoot))
        {
            foreach (var entity in enumerable
                .Where(e => Vec2.Distance(e.Position, root.Position) < cfg.UpdateRange))
            {
                if (iterated.Add(entity))
                {
                    action(entity);
                }
            }
        }
    }
}
