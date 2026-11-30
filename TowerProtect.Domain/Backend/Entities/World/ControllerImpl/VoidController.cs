using TowerProtect.Domain.Model.Batches;

namespace TowerProtect.Domain.Backend.Entities.World.ControllerImpl;

public class VoidController : IEntityController
{
    public bool TryProduceInput(out double rotation, out bool isMoving, out bool isAttacking)
    {
        (rotation, isMoving, isAttacking) = default(InputBatch);
        return true;
    }
}
