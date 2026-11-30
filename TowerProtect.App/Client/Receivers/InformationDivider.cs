using System;
using TowerProtect.App.Client.Camera;
using TowerProtect.App.Client.Display;
using TowerProtect.App.Networking.Client;
using TowerProtect.App.Networking.Packets.Requests;
using TowerProtect.App.Networking.Packets.Responses;
using TowerProtect.Domain.Client.Entities;
using TowerProtect.Domain.Inventions.Interfaces;

namespace TowerProtect.App.Client.Receivers;

partial interface IInformationDivider : IStartAware;

internal class InformationDivider(
    ITerrainDisplayManager terrainDisplayManager,
    IEntityDisplayManager entityDisplayManager,
    ICameraControl cameraControl,
    IClientRouter clientRouter) : IInformationDivider
{
    private Guid _playerGuid;

    public void Start()
    {
        clientRouter.Subscribe<InitializeDto>(OnInitialize);
        clientRouter.Subscribe<BroadcastDto>(OnBroadcast);

        clientRouter.Send(new HelloDto());
    }

    public void OnInitialize(InitializeDto initializeDto)
    {
        _playerGuid = initializeDto.PlayerGuid;
        var tilemapData = initializeDto.Tilemap;

        terrainDisplayManager.PushInformation(tilemapData);
    }

    public void OnBroadcast(BroadcastDto broadcastDto)
    {
        var frameBatch = broadcastDto.ToFrameBatch(_playerGuid);

        cameraControl.Tick(frameBatch);
        entityDisplayManager.Tick(frameBatch);
    }
}
