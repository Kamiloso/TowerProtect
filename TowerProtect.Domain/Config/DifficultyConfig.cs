using TowerProtect.Domain.Model.Gameplay.Difficulties;
using TowerProtect.Domain.Model.Gameplay.Entities;
using System.Collections.Generic;

namespace TowerProtect.Domain.Config;

public sealed record DifficultyConfig
{
    public DifficultyProvider Difficulties { get; init; } =
        new(new Dictionary<Difficulty, DifficultySettings>()
    {
        [Difficulty.None] = new()
        {
            ScoreRange = (int.MinValue, -1),
            WaitingTime = (1.0, 2.0),
            BurstSize = 0,
            Odds = [],
        },

        [Difficulty.AnimalParadise] = new()
        {
            ScoreRange = (0, 9),
            WaitingTime = (5.0, 10.0),
            BurstSize = 1,
            Odds = [
                //(0.2, EntityType.Animal),
                //(0.2, EntityType.Monster),
                (0.6, EntityType.Insect),
                (0.2, EntityType.Sniper),
                (0.2, EntityType.Machine),
            ],
        },

        [Difficulty.MonsterInc] = new()
        {
            ScoreRange = (10, 49),
            WaitingTime = (1.0, 2.0),
            BurstSize = (2, 4),
            Odds = [
                (0.2, EntityType.Animal),
                (0.8, EntityType.Monster),
            ],
        },

        [Difficulty.InsectFactory] = new()
        {
            ScoreRange = (50, int.MaxValue),
            WaitingTime = (1.0, 2.0),
            BurstSize = 6,
            Odds = [
                (0.2, EntityType.Monster),
                (0.8, EntityType.Insect),
            ],
        },
    });
}
