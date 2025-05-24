using System.Diagnostics.CodeAnalysis;
using System.Numerics;
using System.Runtime.CompilerServices;

namespace RvB.AoC.Shared;

public static class IteratorExtensions {
    public static List<T> ToNumberList<T>(this RvBSplitEnumerator source, IFormatProvider? provider = null)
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

    public static List<T> ToNumberList<T>(this RvBSplitReverseEnumerator source, IFormatProvider? provider = null)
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

    public static T[] ToNumberArray<T>(this RvBSplitEnumerator source, IFormatProvider? provider = null)
        where T : INumber<T> {
        return [.. source.ToNumberList<T>(provider)];
    }

    public static T[] ToNumberArray<T>(this RvBSplitReverseEnumerator source, IFormatProvider? provider = null)
        where T : INumber<T> {
        return [.. source.ToNumberList<T>(provider)];
    }


    public static bool TryTakeStrings<TIterator>(this Iterator<TIterator, ReadOnlySpan<char>> source, [MaybeNullWhen(false)] out string item1)
    where TIterator : struct, IIterator<ReadOnlySpan<char>>, allows ref struct {
        if (source.TryTake(out var r1)) {
            item1 = r1.ToString();
            return true;
        }
        item1 = default;
        return false;
    }

    public static bool TryTakeStrings<TIterator>(this Iterator<TIterator, ReadOnlySpan<char>> source, [MaybeNullWhen(false)] out string item1, [MaybeNullWhen(false)] out string item2)
        where TIterator : struct, IIterator<ReadOnlySpan<char>>, allows ref struct {
        if (source.TryTake(out var r1, out var r2)) {
            item1 = r1.ToString();
            item2 = r2.ToString();
            return true;
        }
        item1 = item2 = default;
        return false;
    }

    public static bool TryTakeStrings<TIterator>(this Iterator<TIterator, ReadOnlySpan<char>> source, [MaybeNullWhen(false)] out string item1, [MaybeNullWhen(false)] out string item2, [MaybeNullWhen(false)] out string item3)
        where TIterator : struct, IIterator<ReadOnlySpan<char>>, allows ref struct {
        if (source.TryTake(out var r1, out var r2, out var r3)) {
            item1 = r1.ToString();
            item2 = r2.ToString();
            item3 = r3.ToString();
            return true;
        }
        item1 = item2 = item3 = default;
        return false;
    }

    public static bool TryTakeStrings<TIterator>(this Iterator<TIterator, ReadOnlySpan<char>> source, [MaybeNullWhen(false)] out string item1, [MaybeNullWhen(false)] out string item2, [MaybeNullWhen(false)] out string item3, [MaybeNullWhen(false)] out string item4)
        where TIterator : struct, IIterator<ReadOnlySpan<char>>, allows ref struct {
        if (source.TryTake(out var r1, out var r2, out var r3, out var r4)) {
            item1 = r1.ToString();
            item2 = r2.ToString();
            item3 = r3.ToString();
            item4 = r4.ToString();
            return true;
        }
        item1 = item2 = item3 = item4 = default;
        return false;
    }

    public static (int Count, int MinLength, int MaxLength) GetCountAndMinMaxLength(this Iterator<SplitIterator, ReadOnlySpan<char>> source) {
        int count = 0;
        int minLength = int.MaxValue;
        int maxLength = int.MinValue;
        foreach (var current in source) {
            minLength = Math.Min(minLength, current.Length);
            maxLength = Math.Max(maxLength, current.Length);
            count += 1;
        }
        return (count, minLength, maxLength);
    }
}
