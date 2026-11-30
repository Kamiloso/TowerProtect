using AutoInterfaceAttributes;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using TowerProtect.Domain.Client.Rendering.Camera;
using TowerProtect.Domain.Inventions.Interfaces;
using TowerProtect.Domain.Inventions.Tools;
using TowerProtect.Domain.Model.Batches;
using TowerProtect.Domain.Client.Rendering;
using TowerProtect.Domain.Client.Rendering.Sprites;
using TowerProtect.Domain.Client.Entities.Rendering;

namespace TowerProtect.Domain.Client.Entities;

partial interface IEntityDisplayManager : IUpdateAware, ISpriteRenderingAware;

[AutoInterface]
internal class EntityDisplayManager : IEntityDisplayManager
{
    private readonly Swap<Dictionary<Guid, SmoothEntity>> _smoothEntities = new();
    private readonly Stopwatch _sw = Stopwatch.StartNew();

    private Guid _playerGuid;

    public void Tick(FrameBatch frameBatch)
    {
        _playerGuid = frameBatch.PlayerGuid;

        frameBatch.ForEach(entity =>
        {
            var guid = entity.Guid;

            _smoothEntities.Current.TryGetValue(guid, out var smoothEntity);

            smoothEntity ??= new SmoothEntity();
            smoothEntity.Tick(entity, frameBatch.TickTime);

            _smoothEntities.Other[guid] = smoothEntity;
        });

        _smoothEntities.Exchange();
        _smoothEntities.Other.Clear();
    }

    public void Update(double deltaTime)
    {
        foreach (var smoothEntity in _smoothEntities.Current.Values)
        {
            smoothEntity.Update(deltaTime);
        }
    }

    public void RenderSprites(List<Sprite> targetSprites, ICameraView cameraView)
    {
        foreach (var smoothEntity in _smoothEntities.Current.Values)
        {
            var entity = smoothEntity.Interpolate();
            var sprites = entity.Render(_playerGuid, _sw).Sprites;
            targetSprites.AddRange(sprites);
        }
    }
}
