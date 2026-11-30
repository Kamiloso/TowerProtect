using System;
using TowerProtect.Domain.Model.Gameplay.Entities;

namespace TowerProtect.Domain.Model.Batches;

public readonly record struct FrameBatch(
    Guid PlayerGuid,
    EntityListData EntityList,
    double TickTime)
{
    public void ForEach(Action<EntityData> action)
    {
        EntityList.ForEach(action);
    }

    public void ForPlayer(Action<EntityData> action)
    {
        var playerGuid = PlayerGuid;

        ForEach(entity =>
        {
            if (entity.Guid == playerGuid)
                action(entity);
        });
    }
}
