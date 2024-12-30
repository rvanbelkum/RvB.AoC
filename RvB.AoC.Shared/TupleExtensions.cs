using System.Data.SqlTypes;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace RvB.AoC.Shared;

public static class TupleExtensions {
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static (T X, T Y) TurnRight<T>(this (T X, T Y) position) where T : INumber<T>
        => (-position.Y, position.X);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static (T X, T Y) TurnLeft<T>(this (T X, T Y) position) where T : INumber<T>
        => (position.Y, -position.X);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static (T X, T Y) TurnBack<T>(this (T X, T Y) position) where T : INumber<T>
        => (-position.X, -position.Y);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static (T X, T Y) Move<T>(this (T X, T Y) position, (T X, T Y) distance) where T : INumber<T>
        => (position.X + distance.X, position.Y + distance.Y);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static (T X, T Y) Move<T>(this (T X, T Y) position, T distanceX, T distanceY) where T : INumber<T>
        => (position.X + distanceX, position.Y + distanceY);

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static (int X, int Y) Move(this (int X, int Y) position, (int X, int Y) distance)
        => (position.X + distance.X, position.Y + distance.Y);
}
