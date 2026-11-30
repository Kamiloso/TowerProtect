using System.Collections.Generic;
using TowerProtect.Domain.Client.Rendering.Camera;
using TowerProtect.Domain.Client.Entities;
using TowerProtect.Domain.Client.Rendering.Sprites;
using TowerProtect.App.Client.Display;

namespace TowerProtect.App.Root.Display;

internal class GameplayDisplayRoot(
    ITerrainDisplayManager terrainDisplayManager,
    IEntityDisplayManager entityDisplayManager,
    ICameraView cameraView) : IDisplayRoot
{
    private readonly List<Sprite> _targetSprites = [];

    public IEnumerable<Sprite> DrawNextFrame()
    {
        _targetSprites.Clear();

        terrainDisplayManager.RenderSprites(_targetSprites, cameraView);
        entityDisplayManager.RenderSprites(_targetSprites, cameraView);

        return _targetSprites;
    }
}
