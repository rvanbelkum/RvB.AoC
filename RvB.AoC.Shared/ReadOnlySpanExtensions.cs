namespace RvB.AoC.Shared;

public static class ReadOnlySpanExtensions {
    public static ReadOnlySpan<TSource> Intersect<TSource>(this ReadOnlySpan<TSource> first, ReadOnlySpan<TSource> second, IEqualityComparer<TSource>? comparer = null) {
        var set = new HashSet<TSource>(second.ToArray(), comparer);
        var intersection = new HashSet<TSource>(comparer);
        foreach (TSource element in first) {
            if (set.Remove(element)) {
                intersection.Add(element);
            }
        }
        return intersection.ToArray();
    }
}
