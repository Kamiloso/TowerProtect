using System;
using System.Collections.Generic;
using System.Collections.Immutable;

namespace TowerProtect.Domain.Model.Gameplay.Entities;

public readonly record struct EntityListData(
    ImmutableArray<EntityData> Entities)
{
    public EntityListData(IEnumerable<EntityData> entities)
        : this([.. entities]) { }

    public void ForEach(Action<EntityData> process)
    {
        foreach (var entityData in Entities)
        {
            process(entityData);
        }
    }
}
