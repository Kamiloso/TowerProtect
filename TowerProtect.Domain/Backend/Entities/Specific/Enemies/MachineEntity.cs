using System;
using TowerProtect.Domain.Backend.Entities.Abstract.Dynamic.Controllable.Attacking;
using TowerProtect.Domain.Backend.Entities.World;
using TowerProtect.Domain.Backend.Physics;
using TowerProtect.Domain.Inventions.Tools;
using TowerProtect.Domain.Model.Gameplay.Entities;
using TowerProtect.Domain.Model.Vectors;

namespace TowerProtect.Domain.Backend.Entities.Specific.Enemies;

public sealed class MachineEntity(Vec2 position, Random rng, IEntityController controller)
    : SummonerEntity(
        position, health: 10,
        controller, rng, new PhysicalProperties(size: ConstType.GetSize()))
{
    public override EntityType Type => ConstType;
    public override double MovementAcceleration => 32.0;

    protected override EntityType NextSummonEntity => EntityType.Drone;
    protected override Range<int> SummonCount => (2, 5);
    protected override Range<double> SummonDistance => (0.0, 3.0);
    protected override double AttackInterval => 4.0;

    private const EntityType ConstType = EntityType.Machine;
}
