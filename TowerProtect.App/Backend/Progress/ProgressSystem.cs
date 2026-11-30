using AutoInterfaceAttributes;
using System;
using System.Collections.Generic;
using TowerProtect.Domain.Config;
using TowerProtect.Domain.Model.Gameplay.Difficulties;
using TowerProtect.Domain.Model.Gameplay.Entities;

namespace TowerProtect.App.Backend.Progress;

[AutoInterface]
internal class ProgressSystem(
    DifficultyConfig cfg,
    Random rng) : IProgressSystem
{
    public int Score { get; set; }
    public Difficulty Difficulty => cfg.Difficulties.GetDifficulty(Score);
    public DifficultySettings DifficultySettings => cfg.Difficulties.GetSettings(Score);

    public IEnumerable<EntityType> NextEnemyBurst()
        => DifficultySettings.GetEnemyBurst(rng);

    public double NextWaitingTime()
        => DifficultySettings.GetWaitingTime(rng);
}
