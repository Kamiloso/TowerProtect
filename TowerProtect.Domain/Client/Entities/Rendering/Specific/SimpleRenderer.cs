using System;
using TowerProtect.Domain.Client.Entities.Rendering.Abstract;
using TowerProtect.Domain.Client.Rendering;
using TowerProtect.Domain.Client.Rendering.Sprites;
using TowerProtect.Domain.Inventions.Tools;
using TowerProtect.Domain.Model.Gameplay.Entities;

namespace TowerProtect.Domain.Client.Entities.Rendering.Specific;

internal class SimpleRenderer(EntityType entityType) : EntityRenderer
{
    protected EntityType EntityType { get; } = entityType;

    protected override Animated<IRenderable> Animate(bool isMain, Guid guid)
        => new(_ => SimpleBody(isMain, guid.GetHashCode()));

    protected Sprite SimpleBody(bool isMain, int sortEntropy)
        => new(
            textureName: EntityType.GetTextureName(),
            side: EntityType.GetSide(),
            displayLayer: EntityType.GetDisplayLayer(isMain),
            sortEntropy: sortEntropy
        );
}
