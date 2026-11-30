using TowerProtect.Domain.Inventions.Networking;
using TowerProtect.Domain.Model.Batches;

namespace TowerProtect.App.Networking.Packets.Requests;

public readonly record struct InputDto(
    double Rotation,
    bool IsMoving,
    bool IsAttacking) : IPacket
{
    public static int Identifier => 2;

    public InputBatch ToInputBatch() => new()
    {
        Rotation = Rotation,
        IsMoving = IsMoving,
        IsAttacking = IsAttacking,
    };
}
