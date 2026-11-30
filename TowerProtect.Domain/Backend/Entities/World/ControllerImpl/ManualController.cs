using TowerProtect.Domain.Model.Batches;

namespace TowerProtect.Domain.Backend.Entities.World.ControllerImpl;

public class ManualController : IEntityController
{
    private InputBatch _lastInput;
    private bool _initialized;

    public bool TryProduceInput(out double rotation, out bool isMoving, out bool isAttacking)
    {
        (rotation, isMoving, isAttacking) = _lastInput;
        return _initialized;
    }

    public void AcceptInput(InputBatch input)
    {
        _lastInput = input;
        _initialized = true;
    }
}
