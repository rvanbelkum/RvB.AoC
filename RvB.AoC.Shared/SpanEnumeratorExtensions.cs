using System.Numerics;
using System.Runtime.CompilerServices;

namespace RvB.AoC.Shared;

public static class SpanEnumeratorExtensions {
    public static List<T> ToNumberList<T>(this RvBSplitEnumerable source, IFormatProvider? provider = null)
        where T : INumber<T> {

        if (typeof(T) == typeof(int)) {
            var list = source.Select(s => int.Parse(s, provider)).ToList();
            return Unsafe.As<List<int>, List<T>>(ref list);
        }
        if (typeof(T) == typeof(long)) {
            var list = source.Select(s => long.Parse(s, provider)).ToList();
            return Unsafe.As<List<long>, List<T>>(ref list);
        }
        throw new NotSupportedException();
    }

    public static List<T> ToNumberList<T>(this SpanEnumerable<Reverse<SplitEnumerator, ReadOnlySpan<char>>, ReadOnlySpan<char>> source, IFormatProvider? provider = null)
        where T : INumber<T> {

        if (typeof(T) == typeof(int)) {
            var list = source.Select(s => int.Parse(s, provider)).ToList();
            return Unsafe.As<List<int>, List<T>>(ref list);
        }
        if (typeof(T) == typeof(long)) {
            var list = source.Select(s => long.Parse(s, provider)).ToList();
            return Unsafe.As<List<long>, List<T>>(ref list);
        }
        throw new NotSupportedException();
    }

    public static T[] ToNumberArray<T>(this RvBSplitEnumerable source, IFormatProvider? provider = null)
        where T : INumber<T> {
        return [.. source.ToNumberList<T>(provider)];
    }

    public static T[] ToNumberArray<T>(this SpanEnumerable<Reverse<SplitEnumerator, ReadOnlySpan<char>>, ReadOnlySpan<char>> source, IFormatProvider? provider = null)
        where T : INumber<T> {
        return [.. source.ToNumberList<T>(provider)];
    }
}
