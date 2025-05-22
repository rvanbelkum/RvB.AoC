using System.Collections;

namespace RvB.AoC.Shared;

#if NEW
using SplitEnumerable = ValueEnumerable<Split, ReadOnlySpan<char>>;
using SplitEnumerator = ValueEnumerator<Split, ReadOnlySpan<char>>;
#else
using SplitEnumerable = SpanSplitEnumerable;
using SplitEnumerator = SpanSplitEnumerable;
#endif

public class PuzzleInput : IEnumerable<char> {
    private static readonly string[] s_newlineSeparators = ["\r\n", "\n"];
    private static readonly string[] s_doubleNewlineSeparators = ["\r\n\r\n", "\n\n"];

    public static string[] LineSeparators { get; } = s_newlineSeparators;

    public static string[] SectionSeparators { get; } = s_doubleNewlineSeparators;

    private readonly string _text;

    public PuzzleInput(string text) {
        _text = text;
    }

    public PuzzleSection AsSection(SpanSplitOptions splitOptions = SpanSplitOptions.None)
        => new(AsSpan(), splitOptions);

    public PuzzleSections AsSections(SpanSplitOptions splitOptions = SpanSplitOptions.None) {
        return new(AsSpan(), s_doubleNewlineSeparators, splitOptions);
    }

    public ReadOnlySpan<char> AsSpan() => _text.AsSpan();

    public string AsString() => _text;

    public SplitEnumerable GetLines(SpanSplitOptions splitOptions = SpanSplitOptions.None)
        => AsSpan().SplitAnySpan(s_newlineSeparators, splitOptions);

    public IEnumerator<char> GetEnumerator() => ((IEnumerable<char>)_text).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public static implicit operator ReadOnlySpan<char>(PuzzleInput input) => input.AsSpan();
}

public ref struct PuzzleSection {
    private readonly ReadOnlySpan<char> _text;
    private readonly SpanSplitOptions _splitOptions;
    private int? _length;

    public PuzzleSection(ReadOnlySpan<char> text, SpanSplitOptions splitOptions = SpanSplitOptions.None) {
        _text = text;
        _splitOptions = splitOptions;
    }

    public int Length {
        get {
            if (_length == null) {
                var length = 0;
                var enumerator = GetEnumerator();
                while (enumerator.MoveNext()) {
                    length += 1;
                }
                _length = length;
            }
            return _length.Value;
        }
    }

    public static implicit operator ReadOnlySpan<char>(PuzzleSection section) => section._text;

    public readonly ReadOnlySpan<char> AsSpan() => _text;

    public readonly SplitEnumerable GetLines()
        => _text.SplitAnySpan(PuzzleInput.LineSeparators, _splitOptions);

    public readonly SplitEnumerator GetEnumerator()
        => _text.SplitAnySpan(PuzzleInput.LineSeparators, _splitOptions).GetEnumerator();

    public override readonly string ToString() => _text.ToString();
}

public ref struct PuzzleSections {
    private int? _length;
    private ReadOnlySpan<char> _text;
    private readonly string[] _separators;
    private readonly SpanSplitOptions _splitOptions;
    private SectionEnumerator _enumerator;

    internal PuzzleSections(ReadOnlySpan<char> text, string[] separators, SpanSplitOptions splitOptions = SpanSplitOptions.None) {
        _text = text;
        _separators = separators;
        _splitOptions = splitOptions;
        _enumerator = new(_text, _separators, _splitOptions);
    }

    public int Length {
        get {
            if (_length == null) {
                var length = 0;
                var enumerator = GetEnumerator();
                while (enumerator.MoveNext()) {
                    length += 1;
                }
                _length = length;
            }
            return _length.Value;
        }
    }

    public bool TryTake(out PuzzleSection section1) {
        if (_text.Length == 0) {
            goto failed;
        }
        var enumerator = GetEnumerator();
        if (!enumerator.MoveNext())
            goto failed;
        section1 = enumerator.Current;
        _enumerator = enumerator;
        return true;
    failed:
        section1 = default;
        return false;
    }

    public bool TryTake(out PuzzleSection section1, out PuzzleSection section2) {
        var enumerator = GetEnumerator();
        if (!enumerator.MoveNext())
            goto failed;
        section1 = enumerator.Current;
        if (!enumerator.MoveNext())
            goto failed;
        section2 = enumerator.Current;
        _enumerator = enumerator;
        return true;
    failed:
        section1 = section2 = default;
        return false;
    }

    public bool TryTake(out PuzzleSection section1, out PuzzleSection section2, out PuzzleSection section3) {
        var enumerator = GetEnumerator();
        if (!enumerator.MoveNext())
            goto failed;
        section1 = enumerator.Current;
        if (!enumerator.MoveNext())
            goto failed;
        section2 = enumerator.Current;
        if (!enumerator.MoveNext())
            goto failed;
        section3 = enumerator.Current;
        _enumerator = enumerator;
        return true;
    failed:
        section1 = section2 = section3 = default;
        return false;
    }

    public bool TryTake(out PuzzleSection section1, out PuzzleSection section2, out PuzzleSection section3, out PuzzleSection section4) {
        var enumerator = GetEnumerator();
        if (!enumerator.MoveNext())
            goto failed;
        section1 = enumerator.Current;
        if (!enumerator.MoveNext())
            goto failed;
        section2 = enumerator.Current;
        if (!enumerator.MoveNext())
            goto failed;
        section3 = enumerator.Current;
        if (!enumerator.MoveNext())
            goto failed;
        section4 = enumerator.Current;
        _enumerator = enumerator;
        return true;
    failed:
        section1 = section2 = section3 = section4 = default;
        return false;
    }

    public void Deconstruct(out PuzzleSection section1, out PuzzleSection section2) {
        _ = TryTake(out section1, out section2);
    }

    public void Deconstruct(out PuzzleSection section1, out PuzzleSection section2, out PuzzleSection section3) {
        _ = TryTake(out section1, out section2, out section3);
    }

    public void Deconstruct(out PuzzleSection section1, out PuzzleSection section2, out PuzzleSection section3, out PuzzleSection section4) {
        _ = TryTake(out section1, out section2, out section3, out section4);
    }

    public readonly SectionEnumerator GetEnumerator() => _enumerator;

    public ref struct SectionEnumerator {
        private SplitEnumerator _enumerator;

        internal SectionEnumerator(ReadOnlySpan<char> text, string[] separators, SpanSplitOptions splitOptions) : this() {
            _enumerator = text.SplitAnySpan(separators, splitOptions).GetEnumerator();
        }

        public readonly PuzzleSection Current
            => new(_enumerator.Current);

        public bool MoveNext()
            => _enumerator.MoveNext();
    }
}
