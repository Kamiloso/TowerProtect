using System;
using TowerProtect.Domain.Client.Rendering;
using TowerProtect.Domain.Client.Rendering.Sprites;
using TowerProtect.Domain.Inventions.Tools;
using TowerProtect.Domain.Model.Gameplay.Entities;

namespace TowerProtect.Domain.Client.Entities.Rendering.Specific;

internal sealed class CrystalRenderer(EntityType entityType) : SimpleRenderer(entityType)
{
    private const double CrystalRotationSpeed = 2.0;

    protected override Animated<IRenderable> Animate(bool isMain, Guid guid)
        => new(t =>
        {
            int hash1 = guid.GetHashCode(), hash2;
            unchecked { hash2 = hash1 + 1; }

            int sign = hash1 % 2 == 0 ? 1 : -1;
            double rotation = sign * t * CrystalRotationSpeed;

            var body1 = SimpleBody(isMain, hash1).Rotate(rotation);
            var body2 = SimpleBody(isMain, hash2).Rotate(rotation + Math.PI / 4.0);

            return new SpriteGroup([body1, body2]);
        });
}
