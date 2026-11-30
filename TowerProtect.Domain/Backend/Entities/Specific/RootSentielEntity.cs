using TowerProtect.Domain.Backend.Entities.Abstract.Static;
using TowerProtect.Domain.Model.Gameplay.Entities;
using TowerProtect.Domain.Model.Vectors;

namespace TowerProtect.Domain.Backend.Entities.Specific;

public sealed class RootSentielEntity(Vec2 position)
    : TemporaryEntity(position, lifetime: 10.0)
{
    public override EntityType Type => EntityType.RootSentiel;
    public override bool RenderingActive => false;
    public override bool IsRoot => true;
}
