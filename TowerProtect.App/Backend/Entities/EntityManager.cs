using AutoInterfaceAttributes;
using System;
using System.Collections.Generic;
using TowerProtect.App.Backend.Physics;
using TowerProtect.Domain.Backend.Entities.Abstract;
using TowerProtect.Domain.Backend.Entities.Abstract.Dynamic;
using TowerProtect.Domain.Backend.Physics;
using TowerProtect.Domain.Inventions.Interfaces;
using TowerProtect.Domain.Model.Gameplay.Entities;
using TowerProtect.Domain.Model.Vectors;

namespace TowerProtect.App.Backend.Entities;

partial interface IEntityManager : IStartAware, IUpdateAware;

[AutoInterface]
internal partial class EntityManager(
    IPhysicsManager physicsManager,
    IEntityEnvironment entityEnvironment) : IEntityManager
{
    public event Action<Vec2, EntityType>? OnSpawnEvent;
    public event Action<Vec2, double, EntityType>? OnShootEvent;

    public void Start()
    {
        entityEnvironment.OnSpawnEvent += (a, b) => OnSpawnEvent?.Invoke(a, b);
        entityEnvironment.OnShootEvent += (a, b, c) => OnShootEvent?.Invoke(a, b, c);
        entityEnvironment.OnAttachEvent += e => PerformColliderAction(e, physicsManager.AttachDynamicCollider);
        entityEnvironment.OnDetachEvent += e => PerformColliderAction(e, physicsManager.DetachDynamicCollider);

        static void PerformColliderAction(Entity entity, Action<DynamicCollider> process)
        {
            if (entity is DynamicEntity dynamicEntity)
            {
                var collider = dynamicEntity.Collider;
                process(collider);
            }
        }
    }

    public void Update(double deltaTime)
    {
        entityEnvironment.ForEntitiesInRange(snapshot: true, e =>
        {
            var aware = e as IUpdateAware;
            aware?.Update(deltaTime);
        });
    }

    public void SpawnEntity(Entity entity)
    {
        entityEnvironment.Attach(entity);
    }

    public EntityListData CollectEntityListData()
    {
        List<EntityData> buffer = [];

        entityEnvironment.ForEntitiesInRange(snapshot: false, e =>
        {
            if (e.RenderingActive)
                buffer.Add(e.EntityData);
        });

        return new EntityListData(buffer);
    }
}
