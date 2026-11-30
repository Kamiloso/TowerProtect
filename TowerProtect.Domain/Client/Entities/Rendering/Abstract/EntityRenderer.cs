using System;
using System.Diagnostics;
using TowerProtect.Domain.Client.Rendering;
using TowerProtect.Domain.Inventions.Tools;
using TowerProtect.Domain.Model.Vectors;

namespace TowerProtect.Domain.Client.Entities.Rendering.Abstract;

internal abstract class EntityRenderer
{
    public IRenderable Render(Vec2 position, double rotation, bool isMain, Guid guid, Stopwatch sw)
        => Animate(isMain, guid).Evaluate(sw).Move(position).Rotate(rotation);

    protected abstract Animated<IRenderable> Animate(bool isMain, Guid guid);
}
