using System;
using TowerProtect.Domain.Client.Rendering;
using TowerProtect.Domain.Inventions.Tools;
using TowerProtect.Domain.Model.Gameplay.Entities;

namespace TowerProtect.Domain.Client.Entities.Rendering.Specific;

internal sealed class ShootableRenderer(EntityType type) : SimpleRenderer(type)
{
    protected override Animated<IRenderable> Animate(bool isMain, Guid guid)
        => new(t => SimpleBody(isMain, guid.GetHashCode()));
}
