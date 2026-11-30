using System;
using System.Runtime.CompilerServices;
using TowerProtect.Domain.Model.Vectors;

namespace TowerProtect.Domain.Backend.Physics;

public class PhysicalProperties(
    Vec2? position = null,
    Vec2? size = null,
    Vec2? velocity = null,
    double? exponentialDrag = null,
    double? linearDrag = null,
    double? bounciness = null)
{
    public PhysicalProperties DefaultPosition(Vec2 value) => Set(ref position, value);
    public PhysicalProperties DefaultSize(Vec2 value) => Set(ref size, value);
    public PhysicalProperties DefaultVelocity(Vec2 value) => Set(ref velocity, value);
    public PhysicalProperties DefaultExponentialDrag(double value) => Set(ref exponentialDrag, value);
    public PhysicalProperties DefaultLinearDrag(double value) => Set(ref linearDrag, value);
    public PhysicalProperties DefaultBounciness(double value) => Set(ref bounciness, value);

    public DynamicCollider Build() => new()
    {
        Position = Require(position),
        Size = Require(size),
        Velocity = OrDefault(velocity),
        ExponentialDrag = OrDefault(exponentialDrag),
        LinearDrag = OrDefault(linearDrag),
        Bounciness = OrDefault(bounciness)
    };

    private PhysicalProperties Set<T>(ref T? field, T value) where T : struct
    {
        field ??= value;
        return this;
    }

    private static T Require<T>(T? value, [CallerArgumentExpression(nameof(value))] string name = "") where T : struct
        => value ?? throw new InvalidOperationException($"Required physical property not provided: {name}");

    private static T OrDefault<T>(T? value) where T : struct
        => value ?? default;
}
