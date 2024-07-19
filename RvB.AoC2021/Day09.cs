namespace RvB.AoC2021;

public class Day09 : AoCDay {
    public override object Part1(PuzzleInput input) {
        long result = 0;

        var lines = input.AsLineArray;
        for (var l = 0; l < lines.Length; l++) {
            for (var p = 0; p < lines[l].Length; ++p) {
                bool lowPoint = true;
                if (p > 0 && lines[l][p - 1] <= lines[l][p])
                    lowPoint = false;
                if (p < lines[l].Length - 1 && lines[l][p + 1] <= lines[l][p])
                    lowPoint = false;
                if (l > 0 && p < lines[l - 1].Length && lines[l - 1][p] <= lines[l][p])
                    lowPoint = false;
                if (l < lines.Length - 1 && p < lines[l + 1].Length && lines[l + 1][p] <= lines[l][p])
                    lowPoint = false;
                if (lowPoint) {
                    result += 1 + (lines[l][p] - '0');
                }
            }
        }
        return result;
    }

    static int LowNeighbors(string[] lines, (int, int) start) {
        var processed = new List<(int, int)>();
        var toProcess = new Queue<(int, int)>();
        toProcess.Enqueue(start);
        while (toProcess.Count > 0) {
            (int l, int p) = toProcess.Dequeue();
            if (processed.Contains((l, p)))
                continue;
            processed.Add((l, p));
            for (int dl = -1; dl <= 1; ++dl) {
                for (int dp = -1; dp <= 1; ++dp) {
                    if (Math.Abs(dl) + Math.Abs(dp) == 1) {
                        if (l + dl >= 0 && l + dl < lines.Length && p + dp >= 0 && p + dp < lines[l].Length) {
                            if (lines[l + dl][p + dp] != '9' && lines[l + dl][p + dp] > lines[l][p]) {
                                toProcess.Enqueue((l + dl, p + dp));
                            }
                        }
                    }
                }
            }
        }
        return processed.Count;
    }
    public override object Part2(PuzzleInput input) {
        var lines = input.AsLineArray;
        var lowPoints = new List<(int, int)>();
        for (var l = 0; l < lines.Length; l++) {
            for (var p = 0; p < lines[l].Length; ++p) {
                bool lowPoint = true;
                if (p > 0 && lines[l][p - 1] <= lines[l][p])
                    lowPoint = false;
                if (p < lines[l].Length - 1 && lines[l][p + 1] <= lines[l][p])
                    lowPoint = false;
                if (l > 0 && p < lines[l - 1].Length && lines[l - 1][p] <= lines[l][p])
                    lowPoint = false;
                if (l < lines.Length - 1 && p < lines[l + 1].Length && lines[l + 1][p] <= lines[l][p])
                    lowPoint = false;
                if (lowPoint) {
                    lowPoints.Add((l, p));
                }
            }
        }
        var sizes = new List<int>();
        foreach (var lp in lowPoints) {
            var n = LowNeighbors(lines, lp);
            sizes.Add(n);
        }
        var largest = sizes.OrderByDescending(s => s).Take(3).ToArray();
        return largest[0] * largest[1] * largest[2];
    }
}
