using System;
using TowerProtect.Domain.Backend.Entities.World;
using TowerProtect.Domain.Backend.Physics;
using TowerProtect.Domain.Inventions.Tools;
using TowerProtect.Domain.Model.Gameplay.Entities;
using TowerProtect.Domain.Model.Vectors;

namespace TowerProtect.Domain.Backend.Entities.Abstract.Dynamic.Controllable.Attacking;

public abstract class SummonerEntity(Vec2 position, int health,
    IEntityController controller,
    Random rng,
    PhysicalProperties physicalProperties)
    : AttackingEntity(position, health, controller, physicalProperties)
{
    protected readonly Random _rng = rng;

    protected abstract EntityType NextSummonEntity { get; }
    protected abstract Range<double> SummonDistance { get; }
    protected abstract Range<int> SummonCount { get; }

    protected override void Attack()
    {
        var (dMin, dMax) = SummonDistance;
        Range<double> distSqRange = (dMin * dMin, dMax * dMax);

        int count = SummonCount.NextInt(_rng);
        for (int i = 0; i < count; i++)
        {
            double theta = _rng.NextDouble() * Math.Tau;
            double distance = Math.Sqrt(distSqRange.NextDouble(_rng));

            Vec2 delta = Vec2.Right.Rotate(theta) * distance;
            Environment?.Spawn(Position + delta, NextSummonEntity);
        }
    }
}
