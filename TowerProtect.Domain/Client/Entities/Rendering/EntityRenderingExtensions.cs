using System;
using System.Diagnostics;
using TowerProtect.Domain.Client.Entities.Rendering.Abstract;
using TowerProtect.Domain.Client.Entities.Rendering.Specific;
using TowerProtect.Domain.Client.Rendering;
using TowerProtect.Domain.Model.Gameplay.Entities;

namespace TowerProtect.Domain.Client.Entities.Rendering;

public static class EntityRenderingExtensions
{
    public static IRenderable Render(this EntityData entity, Guid mainGuid, Stopwatch sw)
    {
        var (guid, entityType, position, rotation) = entity;

        bool isMain = guid == mainGuid;

        return GetRendererOf(entityType)
            .Render(position, rotation, isMain, guid, sw);
    }

    private static EntityRenderer GetRendererOf(EntityType entityType)
    {
        if (entityType is EntityType.MagicCrystal)
            return new CrystalRenderer(entityType);

        if (entityType.IsShootable())
            return new ShootableRenderer(entityType);

        if (entityType.IsControllable())
            return new SimpleRenderer(entityType);

        return new EmptyRenderer();
    }
}
