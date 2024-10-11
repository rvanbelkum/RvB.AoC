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

    public PuzzleInput[] AsSplitEmptyLines
        => Text.Split(s_doubleNewlineSeparators, StringSplitOptions.None).Select(p => new PuzzleInput(p)).ToArray();

    public PuzzleSection AsSection(StringSplitOptions splitOptions = StringSplitOptions.None)
        => new(Text.AsSpan(), splitOptions);

    public PuzzleSections AsSections(StringSplitOptions splitOptions = StringSplitOptions.None) {
        return new(Text.AsSpan(), s_doubleNewlineSeparators, splitOptions);
    }

    public ReadOnlySpan<char> AsSpan() => Text.AsSpan();

    public SpanSplitEnumerable GetLinesAsSpans(StringSplitOptions splitOptions = StringSplitOptions.None)
        => Text.AsSpan().SplitAny(s_newlineSeparators, splitOptions);

    public SpanSplitEnumerable GetSectionsAsSpans(StringSplitOptions splitOptions = StringSplitOptions.None)
        => Text.AsSpan().SplitAny(s_doubleNewlineSeparators, splitOptions);

    public IEnumerable<long> AsNumbers { get => Text.Split("\r\n").Where(l => l.Length > 0).Select(l => long.Parse(l)); }

    public long[] AsNumberArray { get => AsNumbers.ToArray(); }

    public static implicit operator string(PuzzleInput input) => input.Text;
}

public ref struct PuzzleSection {
    private readonly SpanSplitEnumerable _lines;
    private readonly StringSplitOptions _splitOptions;
    private int? _length;

    public PuzzleSection(ReadOnlySpan<char> text, StringSplitOptions splitOptions = StringSplitOptions.None) {
        _lines = text.SplitAny(PuzzleInput.s_newlineSeparators, _splitOptions);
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

    public readonly SpanSplitEnumerable GetLines()
        => _lines;

    public readonly SpanSplitEnumerable.SpanCharSplitEnumerator GetEnumerator()
        => _lines.GetEnumerator();
}

public ref struct PuzzleSections {
    private SpanSplitEnumerable _sections;
    private int? _length;

    internal PuzzleSections(ReadOnlySpan<char> text, string[] separators, StringSplitOptions splitOptions = StringSplitOptions.None) {
        _sections = text.SplitAny(separators, splitOptions);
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

    public bool TryTake(out PuzzleSection section1, out PuzzleSection section2) {
        var enumerator = GetEnumerator();
        if (!enumerator.MoveNext())
            goto failed;
        section1 = enumerator.Current;
        if (!enumerator.MoveNext())
            goto failed;
        section2 = enumerator.Current;
        _sections = enumerator._sections;
        return true;
    failed:
        section1 = section2 = default;
        return false;
    }

    public void Deconstruct(out PuzzleSection section1, out PuzzleSection section2) {
        _ = TryTake(out section1, out section2);
    }

    public readonly PuzzleSectionEnumerator GetEnumerator() => new(_sections);

    public ref struct PuzzleSectionEnumerator {
        internal readonly SpanSplitEnumerable _sections;
        private PuzzleSection _current;

        public PuzzleSectionEnumerator(SpanSplitEnumerable sections)
            => _sections = sections;

        public readonly PuzzleSection Current => _current;
        
        public bool MoveNext() {
            if (_sections.TryTake(out var item)) {
                _current = new(item);
                return true;
            }
            return false;
        }
    }
}
