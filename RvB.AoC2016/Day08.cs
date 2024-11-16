using System.Text;

namespace RvB.AoC2016;

public class Day08 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var display = new Grid<bool>(50, 6);
        foreach (var instruction in input.GetLinesAsSpans()) {
            var split = instruction.SplitSpan(' ');
            _ = split.TryTake(out var op);
            if (op.SequenceEqual("rect")) {
                _ = split.TryTake(out var rect);
                rect.SplitSpan('x').TryTake(out int w, out int h);
                for (var y = 0; y < h; ++y) {
                    for (var x = 0; x < w; ++x) {
                        display[x, y] = true;
                    }
                }
            } else {
                _ = split.TryTake(out var rowCol, out var index, out _, out var off);
                var offset = int.Parse(off);
                if (rowCol.SequenceEqual("row")) {
                    var row = int.Parse(index.Slice(2));
                    var org = display.GetRow(row).ToArray();
                    for (var x = 0; x < display.Width; ++x) {
                        display[(x + offset) % display.Width, row] = org[x].Value;
                    }
                } else {
                    var col = int.Parse(index.Slice(2));
                    var org = display.GetCol(col).ToArray();
                    for (var y = 0; y < display.Height; ++y) {
                        display[col, (y + offset) % display.Height] = org[y].Value;
                    }
                }
            }
        }
        return display.Where(c => c.Value).Count();
    }

    public override object? Part2(PuzzleInput input) {
        var display = new Grid<bool>(50, 6);
        foreach (var instruction in input.GetLinesAsSpans()) {
            var split = instruction.SplitSpan(' ');
            _ = split.TryTake(out var op);
            if (op.SequenceEqual("rect")) {
                _ = split.TryTake(out var rect);
                rect.SplitSpan('x').TryTake(out int w, out int h);
                for (var y = 0; y < h; ++y) {
                    for (var x = 0; x < w; ++x) {
                        display[x, y] = true;
                    }
                }
            } else {
                _ = split.TryTake(out var rowCol, out var index, out _, out var off);
                var offset = int.Parse(off);
                if (rowCol.SequenceEqual("row")) {
                    var row = int.Parse(index.Slice(2));
                    var org = display.GetRow(row).ToArray();
                    for (var x = 0; x < display.Width; ++x) {
                        display[(x + offset) % display.Width, row] = org[x].Value;
                    }
                } else {
                    var col = int.Parse(index.Slice(2));
                    var org = display.GetCol(col).ToArray();
                    for (var y = 0; y < display.Height; ++y) {
                        display[col, (y + offset) % display.Height] = org[y].Value;
                    }
                }
            }
        }
        StringBuilder builder = new();
        builder.AppendLine();
        for (var y = 0; y < display.Height; ++y) {
            for (var x = 0; x < display.Width; ++x) {
                builder.Append(display[x, y] ? '#' : ' ');
            }
            builder.AppendLine();
        }
        return builder.ToString();
    }
}
