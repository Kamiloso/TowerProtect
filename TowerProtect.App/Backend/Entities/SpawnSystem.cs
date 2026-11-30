using AutoInterfaceAttributes;
using System;
using System.Collections.Generic;
using System.Linq;
using TowerProtect.App.Backend.Entities;
using TowerProtect.App.Backend.Tiles;
using TowerProtect.Domain.Backend.Entities.Abstract;
using TowerProtect.Domain.Backend.Entities.World;
using TowerProtect.Domain.Inventions.Interfaces;
using TowerProtect.Domain.Model.Gameplay.Entities;
using TowerProtect.Domain.Model.Vectors;

namespace TowerProtect.App.Backend.Progress;

partial interface ISpawnSystem : IStartAware;

[AutoInterface]
internal class SpawnSystem(
	IEntityManager entityManager,
	ITileManager tileManager,
	IEntityFactory entityFactory) : ISpawnSystem
{
	public void Start()
	{
		entityManager.OnSpawnEvent += (a, b) => SpawnEnemy(a, b);
		entityManager.OnShootEvent += (a, b, c) => SpawnProjectile(a, b, c);
		tileManager.OnSpawnEvent += (a, b) => SpawnEnemy(a, b);
    }

	public Guid SpawnPlayer(IEntityController controller) =>
		Spawn(entityFactory.GetPlayer(controller));

	public Guid SpawnProjectile(Vec2 position, double rotation, EntityType projectileType) =>
		Spawn(entityFactory.GetProjectile(position, rotation, projectileType));

	public Guid SpawnEnemy(Vec2 position, EntityType entityType) =>
		Spawn(entityFactory.GetEnemy(position, entityType));

	public IEnumerable<Guid> SpawnEnemyBurst(Func<Vec2> getPosition) =>
		[.. entityFactory.GetEnemyBurst(getPosition).Select(Spawn)];

	private Guid Spawn(Entity entity)
	{
		entityManager.SpawnEntity(entity);
		return entity.Guid;
	}
}
