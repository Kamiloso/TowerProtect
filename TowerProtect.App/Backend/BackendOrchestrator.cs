using AutoInterfaceAttributes;
using System.Collections.Generic;
using TowerProtect.App.Backend.Composition;
using TowerProtect.App.Backend.Entities;
using TowerProtect.App.Backend.Physics;
using TowerProtect.App.Backend.Progress;
using TowerProtect.App.Backend.Tiles;
using TowerProtect.App.Networking.Backend;
using TowerProtect.Domain.Inventions.Interfaces;

namespace TowerProtect.App.Backend;

partial interface IBackendOrchestrator : IAwareChain;

[AutoInterface]
internal class BackendOrchestrator(
    IBackendRouter backendRouter,
    ITileManager tileManager,
    ICollisionGrid collisionGrid,
    IEntityInvoker entityInvoker,
    IPlayerInvoker playerInvoker,
	IEntityManager entityManager,
    ISpawnSystem spawnSystem,
    IBroadcastSender broadcastSender) : IBackendOrchestrator
{
    IEnumerable<object> IAwareChain.Children => [
        backendRouter,
        tileManager,
        collisionGrid,
        entityInvoker,
        playerInvoker,
        entityManager,
        spawnSystem,
        broadcastSender,
    ];
}
