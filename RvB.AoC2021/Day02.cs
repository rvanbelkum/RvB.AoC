namespace RvB.AoC2021;

public class Day02 : AoCDay {
    public override object Part1(PuzzleInput input) {
        long result = 0;

        int h = 0, d = 0;
        foreach (var line in input.AsLineArray) {
            if (line.Length == 0)
                continue;
            var parts = line.Split(" ");
            var dir = parts[0];
            var len = int.Parse(parts[1]);
            switch (dir) {
                case "forward":
                    h += len;
                    break;
                case "up":
                    d -= len;
                    break;
                case "down":
                    d += len;
                    break;
            }
        }
        result = h * d;
        return result;
    }

    public override object Part2(PuzzleInput input) {
        long result = 0;

        int h = 0, a = 0, d = 0;
        foreach (var line in input.AsLineArray) {
            if (line.Length == 0)
                continue;
            var parts = line.Split(" ");
            var dir = parts[0];
            var len = int.Parse(parts[1]);
            switch (dir) {
                case "forward":
                    h += len;
                    d += a * len;
                    break;
                case "up":
                    a -= len;
                    break;
                case "down":
                    a += len;
                    break;
            }
        }
        result = h * d;
        return result;
    }
}
