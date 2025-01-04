using RvB.Spans;

namespace RvB.AoC.Shared;

public class PuzzleInput {
    internal static readonly string[] s_newlineSeparators = ["\r\n", "\n"];
    internal static readonly string[] s_doubleNewlineSeparators = ["\r\n\r\n", "\n\n"];

    public string Text { get; }

    public PuzzleInput(string text) {
        Text = text;
    }

    public string[] AsLineArray
        => Text.Split(s_newlineSeparators, StringSplitOptions.None);

    public PuzzleSection AsSection(SpanSplitOptions splitOptions = SpanSplitOptions.None)
        => new(Text.AsSpan(), splitOptions);

    public PuzzleSections AsSections(SpanSplitOptions splitOptions = SpanSplitOptions.None) {
        return new(Text.AsSpan(), s_doubleNewlineSeparators, splitOptions);
    }

    public ReadOnlySpan<char> AsSpan() => Text.AsSpan();

    public SpanSplitEnumerable9 GetLinesAsSpans(SpanSplitOptions splitOptions = SpanSplitOptions.None)
        => Text.AsSpan().SplitAnySpan(s_newlineSeparators, splitOptions);

    public SpanSplitEnumerable9 GetSectionsAsSpans(SpanSplitOptions splitOptions = SpanSplitOptions.None)
        => Text.AsSpan().SplitAnySpan(s_doubleNewlineSeparators, splitOptions);

    public IEnumerable<long> AsNumbers
        => Text.Split(s_newlineSeparators, StringSplitOptions.None).Where(l => l.Length > 0).Select(l => long.Parse(l));

    public long[] AsNumberArray
        => AsNumbers.ToArray();

    public static implicit operator string(PuzzleInput input) => input.Text;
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

    public ReadOnlySpan<char> AsSpan() => _text;

    public readonly SpanSplitEnumerable9 GetLines()
        => _text.SplitAnySpan(PuzzleInput.s_newlineSeparators, _splitOptions);

    public readonly SpanSplitEnumerable9.SpanSplitEnumerator GetEnumerator()
        => _text.SplitAnySpan(PuzzleInput.s_newlineSeparators, _splitOptions).GetEnumerator();

    public override readonly string ToString() => _text.ToString();
}

public ref struct PuzzleSections {
    private int? _length;
    private ReadOnlySpan<char> _text;
    private readonly string[] _separators;
    private readonly SpanSplitOptions _splitOptions;

    internal PuzzleSections(ReadOnlySpan<char> text, string[] separators, SpanSplitOptions splitOptions = SpanSplitOptions.None) {
        _text = text;
        _separators = separators;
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

    public bool TryTake(out PuzzleSection section1) {
        if (_text.Length == 0) {
            goto failed;
        }
        var enumerator = GetEnumerator();
        if (!enumerator.MoveNext())
            goto failed;
        section1 = enumerator.Current;
        _text = enumerator.GetRemainder();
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
        _text = enumerator.GetRemainder();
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
        _text = enumerator.GetRemainder();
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
        _text = enumerator.GetRemainder();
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

    public readonly SectionEnumerator GetEnumerator() => new(_text, _separators, _splitOptions);

    public ref struct SectionEnumerator {
        private SpanSplitEnumerable9.SpanSplitEnumerator _enumerator;

        internal SectionEnumerator(ReadOnlySpan<char> text, string[] separators, SpanSplitOptions splitOptions) : this() {
            _enumerator = text.SplitAnySpan(separators, splitOptions).GetEnumerator();
        }

        public readonly PuzzleSection Current
            => new(_enumerator.Current);

        public readonly ReadOnlySpan<char> GetRemainder()
            => _enumerator.GetRemainder();

        public bool MoveNext()
            => _enumerator.MoveNext();
    }
}
