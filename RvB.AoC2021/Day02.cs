namespace RvB.AoC2021;

public class Day02 : AoCDay {
    public override object Part1(PuzzleInput input) {
        int h = 0, d = 0;
        foreach (var line in input.GetLinesAsSpans()) {
            if (line.Length == 0)
                continue;
            var (dir, len) = line.SplitSpan(' ');
            switch (dir) {
                case "forward":
                    h += int.Parse(len);
                    break;
                case "up":
                    d -= int.Parse(len);
                    break;
                case "down":
                    d += int.Parse(len);
                    break;
            }
        }
        return h * d;
    }

    public override object Part2(PuzzleInput input) {
        int h = 0, a = 0, d = 0;
        foreach (var line in input.GetLinesAsSpans()) {
            if (line.Length == 0)
                continue;
            var (dir, len) = line.SplitSpan(' ');
            switch (dir) {
                case "forward":
                    var l = int.Parse(len);
                    h += l;
                    d += a * l;
                    break;
                case "up":
                    a -= int.Parse(len);
                    break;
                case "down":
                    a += int.Parse(len);
                    break;
            }
        }
        return h * d;
    }
}
