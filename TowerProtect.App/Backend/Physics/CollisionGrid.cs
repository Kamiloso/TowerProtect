using AutoInterfaceAttributes;
using TowerProtect.App.Backend.Tiles;
using TowerProtect.Domain.Inventions.Interfaces;
using TowerProtect.Domain.Inventions.Tools;
using TowerProtect.Domain.Model.Vectors;

namespace TowerProtect.App.Backend.Physics;

partial interface ICollisionGrid : IStartAware;

[AutoInterface]
internal class CollisionGrid(
    ITileManager tileManager,
    IPhysicsManager physicsManager) : ICollisionGrid
{
    public void Start()
    {
        var tilemapData = tileManager.CollectTilemapData();
        var populator = tilemapData.GetPopulator();

        Area.Iterate(tilemapData.Range, pos =>
        {
            var collider = populator(pos).GetCollider();
            physicsManager.PlaceStaticCollider(pos, collider);
        });

        tileManager.OnTileUpdateEvent += (pos, tile) =>
        {
            var collider = tile.GetCollider();
            physicsManager.PlaceStaticCollider(pos, collider);
        };
    }

    public bool ExistsAt(Vec2Int pos)
        => physicsManager.ExistsStaticCollider(pos);
}
