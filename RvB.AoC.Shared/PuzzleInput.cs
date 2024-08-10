using RvB.Spans;

namespace RvB.AoC.Shared;

public class PuzzleInput {
    public string Text { get; }

    public PuzzleInput(string text) {
        Text = text;
    }

    public string[] AsLineArray {
        get {
            if (Text.Contains("\r\n"))
                return Text.Split("\r\n");
            return Text.Split("\n");
        }
    }

    public ReadOnlySpan<char> AsSpan() => Text.AsSpan();

    public SpanCharSplitStringEnumerable2 GetLinesAsSpans(StringSplitOptions splitOptions = StringSplitOptions.None)
        => Text.AsSpan().SplitAny(s_newlineSeparators, splitOptions);

    public SpanCharSplitStringEnumerable2 GetSectionsAsSpans(StringSplitOptions splitOptions = StringSplitOptions.None)
        => Text.AsSpan().SplitAny(s_doubleNewlineSeparators, splitOptions);

    public PuzzleInput[] AsSplitEmptyLines {
        get {
            return Text.Split("\r\n\r\n").Select(p => new PuzzleInput(p)).ToArray();
        }
    }

    public IEnumerable<long> AsNumbers { get => Text.Split("\r\n").Where(l => l.Length > 0).Select(l => long.Parse(l)); }

    public long[] AsNumberArray { get => AsNumbers.ToArray(); }

    private static readonly string[] s_newlineSeparators = ["\r\n", "\n"];
    private static readonly string[] s_doubleNewlineSeparators = ["\r\n\r\n", "\n\n"];

    public static implicit operator string(PuzzleInput input) => input.Text;
}
