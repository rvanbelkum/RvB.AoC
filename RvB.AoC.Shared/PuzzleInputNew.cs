using System.Collections;
using RvB.Span;
using RvBSplitEnumeratorNew = RvB.Span.Iterable<RvB.Span.Split, RvB.Span.StringRange>;
using static RvB.Utils.Display;
using static System.Console;

namespace RvB.AoC.Shared.New;

public class AoCDay2 {
    public HandleOutput HandleOutput { get; set; } = HandleOutput.Validate;

    public (object? Result, long? TimeInMs) DoPart1(PuzzleInput2 input, bool microSeconds, int benchmark)
        => DoPart("Part 1", input, Part1, microSeconds, benchmark);

    public (object? Result, long? TimeInMs) DoPart2(PuzzleInput2 input, bool microSeconds, int benchmark)
        => DoPart("Part 2", input, Part2, microSeconds, benchmark);

    private static (object? Result, long? TimeInMs) DoPart(string name, PuzzleInput2 input, Func<PuzzleInput2, object?> part, bool microSeconds, int benchmark) {
        WriteLine($"\t{name}", ConsoleColor.Yellow);
        object? result = null;
        var timing = Benchmark.BenchmarkTime(() => result = part(input), benchmark, Benchmark.Measure.Min);
        if (result is null) {
            return (null, null);
        }
        if (!microSeconds) {
            timing /= 1000;
        }
        var metric = microSeconds ? "μs" : "ms";
        WriteLine($"\tresult = {result}");
        WriteLine($"\tFinished in {timing}{metric}\r\n", ConsoleColor.Green);
        if (result is string strResult) {
            result = strResult.Replace(Environment.NewLine, "_");
        }
        return (result, timing);
    }


    public virtual object? Part1(PuzzleInput2 input) => null;
    public virtual object? Part2(PuzzleInput2 input) => null;
}

public class PuzzleInput2 : IEnumerable<char> {
    private static readonly string[] s_newlineSeparators = ["\r\n", "\n"];
    private static readonly string[] s_doubleNewlineSeparators = ["\r\n\r\n", "\n\n"];

    public static string[] LineSeparators { get; } = s_newlineSeparators;

    public static string[] SectionSeparators { get; } = s_doubleNewlineSeparators;

    private readonly string _text;

    public PuzzleInput2(string text) {
        _text = text;
    }

    public PuzzleSection AsSection(RvB.Span.SpanSplitOptions splitOptions = RvB.Span.SpanSplitOptions.None)
        => new(new StringRange(_text), splitOptions);

    public PuzzleSections AsSections(RvB.Span.SpanSplitOptions splitOptions = RvB.Span.SpanSplitOptions.None) {
        return new(new StringRange(_text), s_doubleNewlineSeparators, splitOptions);
    }

    public ReadOnlySpan<char> AsSpan() => _text.AsSpan();

    public string AsString() => _text;

    public RvBSplitEnumeratorNew GetLines(RvB.Span.SpanSplitOptions splitOptions = RvB.Span.SpanSplitOptions.None)
        => _text.SplitAnySpan(s_newlineSeparators, splitOptions);

    public IEnumerator<char> GetEnumerator() => ((IEnumerable<char>)_text).GetEnumerator();

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public static implicit operator ReadOnlySpan<char>(PuzzleInput2 input) => input.AsSpan();
}

public ref struct PuzzleSection {
    private readonly StringRange _text;
    private readonly RvB.Span.SpanSplitOptions _splitOptions;
    private int? _length;

    public PuzzleSection(StringRange text, RvB.Span.SpanSplitOptions splitOptions = RvB.Span.SpanSplitOptions.None) {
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

    public readonly RvBSplitEnumeratorNew GetLines()
        => _text.SplitAnySpan(PuzzleInput2.LineSeparators, _splitOptions);

    public readonly RvBSplitEnumeratorNew GetEnumerator()
        => _text.SplitAnySpan(PuzzleInput2.LineSeparators, _splitOptions).GetEnumerator();

    public override readonly string ToString() => _text.ToString();
}

public ref struct PuzzleSections {
    private int? _length;
    private StringRange _text;
    private readonly string[] _separators;
    private readonly RvB.Span.SpanSplitOptions _splitOptions;
    private SectionEnumerator _enumerator;

    internal PuzzleSections(StringRange text, string[] separators, RvB.Span.SpanSplitOptions splitOptions = RvB.Span.SpanSplitOptions.None) {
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
        private RvBSplitEnumeratorNew _enumerator;

        internal SectionEnumerator(StringRange text, string[] separators, RvB.Span.SpanSplitOptions splitOptions) : this() {
            _enumerator = text.SplitAnySpan(separators, splitOptions).GetEnumerator();
        }

        public readonly PuzzleSection Current
            => new(_enumerator.Current);

        public bool MoveNext()
            => _enumerator.MoveNext();
    }
}
