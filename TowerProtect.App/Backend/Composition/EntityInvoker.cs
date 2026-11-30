using AutoInterfaceAttributes;
using TowerProtect.App.Backend.Progress;
using TowerProtect.Domain.Inventions.Interfaces;
using TowerProtect.Domain.Model.Vectors;

namespace TowerProtect.App.Backend.Composition;

partial interface IEntityInvoker : IUpdateAware;

[AutoInterface]
internal class EntityInvoker(
    ISpawnSystem spawnSystem,
    IProgressSystem progressSystem) : IEntityInvoker
{
    private double? _timeToSpawn;

    public void Update(double deltaTime)
    {
        _timeToSpawn ??= progressSystem.NextWaitingTime();
        _timeToSpawn -= deltaTime;

        if (_timeToSpawn <= 0)
        {
            spawnSystem.SpawnEnemyBurst(() => Vec2.Zero);
            _timeToSpawn = progressSystem.NextWaitingTime();
        }
    }
}
