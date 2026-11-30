namespace TowerProtect.Domain.Model.Batches;

public readonly record struct InputBatch(
    double Rotation,
    bool IsMoving,
    bool IsAttacking);
