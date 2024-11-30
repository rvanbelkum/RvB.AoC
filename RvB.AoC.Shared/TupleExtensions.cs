using System.Data.SqlTypes;
using System.Numerics;

namespace RvB.AoC.Shared;

public static class TupleExtensions {
    public static (T X, T Y) TurnRight<T>(this (T X, T Y) position) where T : INumber<T>
        => (-position.Y, position.X);

    public static (T X, T Y) TurnLeft<T>(this (T X, T Y) position) where T : INumber<T>
        => (position.Y, -position.X);

    public static (T X, T Y) TurnBack<T>(this (T X, T Y) position) where T : INumber<T>
        => (-position.X, -position.Y);

    public static (T X, T Y) Move<T>(this (T X, T Y) position, (T X, T Y) distance) where T : INumber<T>
        => (position.X + distance.X, position.Y + distance.Y);
}
