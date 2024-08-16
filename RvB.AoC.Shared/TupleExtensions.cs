namespace RvB.AoC.Shared;

public static class TupleExtensions {
    public static (int X, int Y) TurnRight(this (int X, int Y) position)
        => (-position.Y, position.X);

    public static (int X, int Y) TurnLeft(this (int X, int Y) position)
        => (position.Y, -position.X);

    public static (int X, int Y) TurnBack(this (int X, int Y) position)
        => (-position.X, -position.Y);

    public static (int X, int Y) Move(this (int X, int Y) position, (int X, int Y) distance)
        => (position.X + distance.X, position.Y + distance.Y);
}
