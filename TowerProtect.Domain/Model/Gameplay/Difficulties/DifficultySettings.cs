using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using TowerProtect.Domain.Inventions.Tools;
using TowerProtect.Domain.Model.Gameplay.Entities;

namespace TowerProtect.Domain.Model.Gameplay.Difficulties;

public record DifficultySettings
{
    public required Range<int> ScoreRange { get; init; }
    public required Range<double> WaitingTime { get; init; }
    public required Range<int> BurstSize { get; init; }
    public required ImmutableArray<(double Chance, EntityType Entity)> Odds { get; init; }

    public bool ContainsScore(int score)
        => ScoreRange.Contains(score);

    public double GetWaitingTime(Random rng)
        => WaitingTime.NextDouble(rng);

    public IEnumerable<EntityType> GetEnemyBurst(Random rng)
    {
        int burstSize = BurstSize.NextInt(rng);

        for (int i = 0; i < burstSize; i++)
        {
            var probe = new ChanceProbe(rng);
            var nextEntity = EntityType.None;

            foreach (var (chance, entity) in Odds)
            {
                probe.If(chance, () => nextEntity = entity);
            }

            yield return nextEntity;
        }
    }
}
