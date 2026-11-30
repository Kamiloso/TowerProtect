using AutoInterfaceAttributes;
using System;
using System.Collections.Generic;
using TowerProtect.App.Backend.Progress;
using TowerProtect.Domain.Backend.Entities.World.ControllerImpl;
using TowerProtect.Domain.Model.Batches;

namespace TowerProtect.App.Backend.Entities;

[AutoInterface]
internal class PlayerManager(ISpawnSystem spawnSystem) : IPlayerManager
{
    private readonly Dictionary<long, ManualController> _controllers = [];

    public bool Exists(long client)
        => _controllers.ContainsKey(client);

    public bool TrySpawn(long client, out Guid guid)
    {
        if (_controllers.ContainsKey(client))
        {
			guid = Guid.Empty;
			return false;
		}

        var controller = new ManualController();
        _controllers.Add(client, controller);

        guid = spawnSystem.SpawnPlayer(controller);

        return true;
    }

    public void AcceptInput(long client, InputBatch inputBatch)
    {
        if (!_controllers.TryGetValue(client, out var controller))
            return;

        controller.AcceptInput(inputBatch);
    }
}
