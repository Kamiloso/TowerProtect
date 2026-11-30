using System;
using System.Numerics;

namespace TowerProtect.Domain.Inventions.Tools;

public readonly record struct Range<T>(T Min, T Max)
    where T : struct, INumber<T>
{
    public T Length => Max - Min;

    public bool Contains(T value, bool lowerBound = true, bool upperBound = true)
        => (lowerBound ? value >= Min : value > Min)
        && (upperBound ? value <= Max : value < Max);

    public T Clamp(T value)
        => T.Clamp(value, Min, Max);

    public static implicit operator Range<T>((T Min, T Max) tuple)
        => new(tuple.Min, tuple.Max);

    public static implicit operator Range<T>(T other)
        => new(other, other);
}

public static class RangeExtensions
{
    public static int NextInt(this Range<int> self, Random rng)
        => (int)rng.NextInt64(self.Min, (long)self.Max + 1);

    public static double NextDouble(this Range<double> self, Random rng)
        => rng.NextDouble() * self.Length + self.Min;
}
