using AutoInterfaceAttributes;
using System;
using TowerProtect.App.Backend.Entities;
using TowerProtect.App.Backend.Tiles;
using TowerProtect.App.Networking.Backend;
using TowerProtect.App.Networking.Packets.Requests;
using TowerProtect.App.Networking.Packets.Responses;
using TowerProtect.Domain.Inventions.Interfaces;

namespace TowerProtect.App.Backend.Composition;

partial interface IPlayerInvoker : IStartAware;

[AutoInterface]
internal class PlayerInvoker(
    IBackendRouter backendRouter,
    IPlayerManager playerManager,
    ITileManager tileManager) : IPlayerInvoker
{
    public void Start()
    {
        backendRouter.Subscribe<HelloDto>(OnHello);
        backendRouter.Subscribe<InputDto>(OnInput);
    }

    public void OnHello(long client, HelloDto helloDto)
    {
        if (!playerManager.TrySpawn(client, out Guid guid))
            return;

        backendRouter.Send(client, new InitializeDto(
            PlayerGuid: guid,
            Tilemap: tileManager.CollectTilemapData()
        ));
    }

    public void OnInput(long client, InputDto inputDto)
    {
        var inputBatch = inputDto.ToInputBatch();
        playerManager.AcceptInput(client, inputBatch);
    }
}
