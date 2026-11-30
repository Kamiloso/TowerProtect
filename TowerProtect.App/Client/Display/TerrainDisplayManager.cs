using AutoInterfaceAttributes;
using System.Collections.Generic;
using TowerProtect.Domain.Client.Rendering.Camera;
using TowerProtect.Domain.Model.Vectors;
using TowerProtect.Domain.Client.Rendering;
using TowerProtect.Domain.Client.Rendering.Sprites;
using TowerProtect.Domain.Model.Gameplay.Tiles;
using TowerProtect.Domain.Client.Tiles;

namespace TowerProtect.App.Client.Display;

partial interface ITerrainDisplayManager : ISpriteRenderingAware;

[AutoInterface]
public class TerrainDisplayManager : ITerrainDisplayManager
{
    private const int PredictedRange = 32;

    private BackgroundDisplay _background = new(PredictedRange);
    private TilemapDisplay? _tilemap;

    public void PushInformation(TilemapData tilemap)
    {
        _background = new BackgroundDisplay(tilemap.Range);
        _tilemap = new TilemapDisplay(tilemap.Range, tilemap.GetPopulator());
    }

    public void Set(Vec2Int pos, TileData tile)
    {
        _tilemap?.Set(pos, tile);
    }

    public void RenderSprites(List<Sprite> targetSprites, ICameraView cameraView)
    {
        _background.RenderSprites(targetSprites, cameraView);
        _tilemap?.RenderSprites(targetSprites, cameraView);
    }
}
