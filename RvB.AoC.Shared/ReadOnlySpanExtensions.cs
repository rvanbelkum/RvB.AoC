using RvB.Spans;
using System.Buffers;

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

    public static LinqEnumerator<SplitEnumerator, ReadOnlySpan<char>, ReadOnlySpan<char>> Where(this SpanSplitEnumerable source, Func<ReadOnlySpan<char>, bool> where) {
        return new LinqEnumerator<SplitEnumerator, ReadOnlySpan<char>, ReadOnlySpan<char>>(new SplitEnumerator(source), c => c, where);
    }

    public static LinqEnumerator<SplitEnumerator, ReadOnlySpan<char>, TTarget> Select<TTarget>(this SpanSplitEnumerable source, Func<ReadOnlySpan<char>, TTarget> select) where TTarget : allows ref struct {
            return new LinqEnumerator<SplitEnumerator, ReadOnlySpan<char>, TTarget>(new SplitEnumerator(source), select);
    }

    public static LinqEnumerator<SplitEnumerator, ReadOnlySpan<char>, TTarget> WhereSelect<TTarget>(this SpanSplitEnumerable source, Func<ReadOnlySpan<char>, bool> where, Func<ReadOnlySpan<char>, TTarget> select) where TTarget : allows ref struct {
        return new LinqEnumerator<SplitEnumerator, ReadOnlySpan<char>, TTarget>(new SplitEnumerator(source), select, where);
    }

    public static LinqEnumerator<ReadOnlySpanEnumerator<TSource>, TSource, TSource> Where<TSource>(this ReadOnlySpan<TSource> source, Func<TSource, bool> where) {
        return new LinqEnumerator<ReadOnlySpanEnumerator<TSource>, TSource, TSource>(new ReadOnlySpanEnumerator<TSource>(source), c => c, where);
    }

    public static LinqEnumerator<ReadOnlySpanEnumerator<TSource>, TSource, TTarget> Select<TSource, TTarget>(this ReadOnlySpan<TSource> source, Func<TSource, TTarget> select) where TTarget : allows ref struct {
            return new LinqEnumerator<ReadOnlySpanEnumerator<TSource>, TSource, TTarget>(new ReadOnlySpanEnumerator<TSource>(source), select);
    }

    public static LinqEnumerator<ReadOnlySpanEnumerator<TSource>, TSource, TTarget> WhereSelect<TSource, TTarget>(this ReadOnlySpan<TSource> source, Func<TSource, bool> where, Func<TSource, TTarget> select) where TTarget : allows ref struct {
        return new LinqEnumerator<ReadOnlySpanEnumerator<TSource>, TSource, TTarget>(new ReadOnlySpanEnumerator<TSource>(source), select, where);
    }

    public static LinqEnumerator<ReadOnlySpanEnumerator<TSource>, TSource, TSource> Reverse<TSource>(this ReadOnlySpan<TSource> source) {
        return new LinqEnumerator<ReadOnlySpanEnumerator<TSource>, TSource, TSource>(new ReadOnlySpanEnumerator<TSource>(source, true), c => c);
    }

    public static List<T> ToList<TSourceEnum, TSource, T>(this LinqEnumerator<TSourceEnum, TSource, T> enumerator)
        where TSourceEnum : IRefEnumerator<TSource, TSourceEnum>, allows ref struct
        where TSource : allows ref struct {

        List<T> items = [];
        foreach (var item in enumerator) {
            items.Add(item);
        }
        return items;
    }

    public static T[] ToArray<TSourceEnum, TSource, T>(this LinqEnumerator<TSourceEnum, TSource, T> enumerator)
        where TSourceEnum : IRefEnumerator<TSource, TSourceEnum>, allows ref struct
        where TSource : allows ref struct {

        return [.. ToList(enumerator)];
    }
}

public interface IRefEnumerator<T, TReverse> where T : allows ref struct where TReverse : IRefEnumerator<T, TReverse>, allows ref struct {
    public T Current { get; }
    public bool MoveNext();

    public TReverse Reverse();
}

public ref struct SplitEnumerator : IRefEnumerator<ReadOnlySpan<char>, SplitEnumerator> {
    private SpanSplitEnumerable _source;
    private SpanSplitEnumerable.SpanSplitEnumerator _enumerator;

    internal SplitEnumerator(SpanSplitEnumerable source) {
        _source = source;
        _enumerator = _source.GetEnumerator();
    }

    public readonly ReadOnlySpan<char> Current => _enumerator.Current;

    public bool MoveNext() {
        return _enumerator.MoveNext();
    }

    public readonly SplitEnumerator Reverse() {
        return new(_source.Reverse());
    }
}

public ref struct ReadOnlySpanEnumerator<TSource> : IRefEnumerator<TSource, ReadOnlySpanEnumerator<TSource>> {
    private readonly ReadOnlySpan<TSource> _source;
    private readonly bool _reverse;
    private int _index;

    internal ReadOnlySpanEnumerator(ReadOnlySpan<TSource> source, bool reverse = false) {
        _source = source;
        _reverse = reverse;
        _index = reverse ? _source.Length : -1;
    }

    public readonly TSource Current => _source[_index];

    public bool MoveNext() {
        var index = _reverse ? _index - 1 : _index + 1;
        if ((uint)index < (uint)_source.Length) {
            _index = index;
            return true;
        }
        return false;
    }

    public readonly ReadOnlySpanEnumerator<TSource> Reverse() {
        return new ReadOnlySpanEnumerator<TSource>(_source, !_reverse);
    }
}

public ref struct LinqEnumerator<TSourceEnum, TSource, TTarget> : IRefEnumerator<TTarget, LinqEnumerator<TSourceEnum, TSource, TTarget>>
    where TSourceEnum : IRefEnumerator<TSource, TSourceEnum>, allows ref struct
    where TSource : allows ref struct
    where TTarget : allows ref struct {
#pragma warning disable IDE0044 // Readonly modifier will break MoveNext()
    private TSourceEnum _source;
#pragma warning restore IDE0044 // Add readonly modifier
    private readonly Func<TSource, TTarget> _select;
    private readonly Func<TSource, bool>? _where;

    internal LinqEnumerator(TSourceEnum source, Func<TSource, TTarget> select, Func<TSource, bool>? where = null) {
        _source = source;
        _select = select;
        _where = where;
    }

    public LinqEnumerator<TSourceEnum, TSource, TTarget> Reverse() {
        return new(_source.Reverse(), _select, _where);
    }

    public readonly LinqEnumerator<LinqEnumerator<TSourceEnum, TSource, TTarget>, TTarget, TTarget> Where(Func<TTarget, bool> where) {
        return new(this, c => c, where);
    }

    public readonly LinqEnumerator<LinqEnumerator<TSourceEnum, TSource, TTarget>, TTarget, TNewTarget> Select<TNewTarget>(Func<TTarget, TNewTarget> select) {
        return new(this, select);
    }

    public readonly LinqEnumerator<LinqEnumerator<TSourceEnum, TSource, TTarget>, TTarget, TNewTarget> WhereSelect<TNewTarget>(Func<TTarget, bool> where, Func<TTarget, TNewTarget> select) {
        return new(this, select, where);
    }

    public readonly LinqEnumerator<TSourceEnum, TSource, TTarget> GetEnumerator() => this;

    public readonly TTarget Current => _select(_source.Current);

    public int Count() {
        var count = 0;
        while (MoveNext()) {
            count += 1;
        }
        return count;
    }

    public int Count(Func<TTarget, bool> where) {
        var count = 0;
        while (MoveNext()) {
            if (where(_select(_source.Current))) {
                count += 1;
            }
        }
        return count;
    }

    public bool MoveNext() {
        while (_source.MoveNext()) {
            if (_where is not null && !_where(_source.Current)) {
                continue;
            }
            return true;
        }
        return false;
    }
}
