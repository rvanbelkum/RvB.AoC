using RvB.Span;
using System.Numerics;

namespace RvB.AoC.Shared;

public static class StringRangeExtensions {
    public static T[] ToNumberArray<T>(this Iterable<Split, StringRange> iterator) where T : INumber<T> {
        return iterator.Select(n => T.Parse(n, null)).ToArray();
    }

    public static List<T> ToNumberList<T>(this Iterable<Split, StringRange> iterator) where T : INumber<T> {
        return iterator.Select(n => T.Parse(n, null)).ToList();
    }

    public static (int, int, int) GetCountAndMinMaxLength(this Iterable<Split, StringRange> iterator) {
        var minLength = int.MaxValue;
        var maxLength = int.MinValue;
        var count = 0;
        foreach (var item in iterator) {
            count += 1;
            minLength = Math.Min(minLength, item.Length);
            maxLength = Math.Max(maxLength, item.Length);
        }
        return (count, minLength, maxLength);
    }
}
