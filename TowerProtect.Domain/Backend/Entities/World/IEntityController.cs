namespace TowerProtect.Domain.Backend.Entities.World;

public interface IEntityController
{
    bool TryProduceInput(out double rotation, out bool isMoving, out bool isAttacking);
}
