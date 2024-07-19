using System.Numerics;

namespace RvB.AoC.Shared;

public readonly struct Point3D<T> : IEquatable<Point3D<T>> where T : struct, INumber<T> {
    private readonly T[] _storage = [default, default, default];

    public readonly T X => _storage[0];
    public readonly T Y => _storage[1];
    public readonly T Z => _storage[2];

    public Point3D() : this(T.Zero, T.Zero, T.Zero) { }

    public Point3D(T n) : this(n, n, n) { }

    public Point3D(Point3D<T> p) : this(p.X, p.Y, p.Z) { }

    public Point3D(T x, T y, T z) {
        _storage[0] = x;
        _storage[1] = y;
        _storage[2] = z;
    }

    public T DistanceSquared(Point3D<T> p)
        => (X - p.X) * (X - p.X) + (Y - p.Y) * (Y - p.Y) + (Z - p.Z) * (Z - p.Z);

    public T ManhattanDistance(Point3D<T> p)
        => T.Abs(X - p.X) + T.Abs(Y - p.Y) + T.Abs(Z - p.Z);

    public Point3D<T> Transform(Matrix<T> transform)
        => transform * this;

    public static Point3D<T> operator +(Point3D<T> p, T n)
        => new(p.X + n, p.Y + n, p.Z + n);

    public static Point3D<T> operator -(Point3D<T> p, T n)
        => new(p.X - n, p.Y - n, p.Z - n);

    public static Point3D<T> operator +(Point3D<T> p, Point3D<T> q)
        => new(p.X + q.X, p.Y + q.Y, p.Z + q.Z);

    public static Point3D<T> operator -(Point3D<T> p, Point3D<T> q)
        => new(p.X - q.X, p.Y - q.Y, p.Z - q.Z);

    public static bool operator ==(Point3D<T> p, Point3D<T> q)
        => p.X == q.X && p.Y == q.Y && p.Z == q.Z;

    public static bool operator !=(Point3D<T> p, Point3D<T> q)
        => !(p == q);

    public static bool operator <(Point3D<T> p, Point3D<T> q)
        => p.X < q.X || p.Y < q.Y || p.Z < q.Z;

    public static bool operator <=(Point3D<T> p, Point3D<T> q)
        => p.X <= q.X || p.Y <= q.Y || p.Z <= q.Z;

    public static bool operator >(Point3D<T> p, Point3D<T> q)
        => p.X > q.X || p.Y > q.Y || p.Z > q.Z;

    public static bool operator >=(Point3D<T> p, Point3D<T> q)
        => p.X >= q.X || p.Y >= q.Y || p.Z >= q.Z;

    public static implicit operator Point3D<T>((T X, T Y, T Z) coord)
        => new(coord.X, coord.Y, coord.Z);

    public override readonly bool Equals(object? obj) {
        if (obj is not null && obj is Point3D<T> point)
            return this == point;
        return false;
    }

    public override readonly int GetHashCode()
        => HashCode.Combine(X, Y, Z);

    public readonly bool Equals(Point3D<T> other)
        => this == other;
}
