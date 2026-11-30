using TowerProtect.Domain.Backend.Tiles.Abstract;
using TowerProtect.Domain.Model.Gameplay.Entities;
using TowerProtect.Domain.Model.Gameplay.Tiles;

namespace TowerProtect.Domain.Backend.Tiles.Specific.Spawn;

public sealed class SpawnMagicCrystalTile : SpawnTile
{
    private SpawnMagicCrystalTile() : base() { }
    public static SpawnMagicCrystalTile Instance { get; } = new();

    public override TileType Type => TileType.SpawnMagicCrystal;
    public override EntityType SpawnEntityType => EntityType.MagicCrystal;
}
