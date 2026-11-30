using AutoInterfaceAttributes;
using System;
using System.Collections.Generic;
using System.Linq;
using TowerProtect.App.Backend.Progress;
using TowerProtect.Domain.Backend.Entities.Abstract;
using TowerProtect.Domain.Backend.Entities.World;
using TowerProtect.Domain.Backend.Entities.World.ControllerImpl;
using TowerProtect.Domain.Backend.Entities.Specific;
using TowerProtect.Domain.Backend.Entities.Specific.Enemies;
using TowerProtect.Domain.Backend.Entities.Specific.Shootable;
using TowerProtect.Domain.Model.Gameplay.Entities;
using TowerProtect.Domain.Model.Vectors;

namespace TowerProtect.App.Backend.Entities;

[AutoInterface]
internal class EntityFactory(IProgressSystem progressSystem, Random rng) : IEntityFactory
{
    public Entity GetPlayer(IEntityController controller)
        => new PlayerEntity(Vec2.Zero, controller);

    public Entity GetProjectile(Vec2 position, double rotation, EntityType shootableType) => shootableType switch
    {
        EntityType.Projectile => new ProjectileEntity(position, rotation),
        EntityType.EnemyProjectile => new EnemyProjectileEntity(position, rotation),
        _ => throw new InvalidOperationException($"Unsupported projectile: {shootableType}")
    };

    public Entity GetEnemy(Vec2 position, EntityType enemyType)
    {
        return enemyType switch
        {
            EntityType.Animal => new AnimalEntity(position, new WanderController(rng)),
            EntityType.Monster => new MonsterEntity(position, new WanderController(rng)),
            EntityType.Insect => new InsectEntity(position, new WanderController(rng)),
            EntityType.Sniper => new SniperEntity(position, new WanderController(rng)),
            EntityType.Machine => new MachineEntity(position, rng, new WanderController(rng)),
            EntityType.Drone => new DroneEntity(position, new WanderController(rng)),
            EntityType.Fruit => new MonsterEntity(position, new WanderController(rng)),
            EntityType.MagicCrystal => new MagicCrystalEntity(position, new VoidController()),
            EntityType.RootSentiel => new RootSentielEntity(position),
            _ => throw new NotSupportedException($"Unsupported enemy: {enemyType}")
        };
    }

    public IEnumerable<Entity> GetEnemyBurst(Func<Vec2> getPosition)
    {
        return [.. progressSystem.NextEnemyBurst()
            .Select(enemyType => GetEnemy(getPosition(), enemyType))];
    }
}
