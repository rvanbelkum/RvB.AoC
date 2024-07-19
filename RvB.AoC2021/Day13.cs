using System.Text;

namespace RvB.AoC2021;

public class Day13 : AoCDay {
    static List<(int, int)> Fold(List<(int, int)> points, int fold, bool xfold) {
        var newPoints = new List<(int, int)>();
        if (xfold) {
            foreach (var (x, y) in points) {
                if (x < fold) {
                    if (!newPoints.Contains((x, y)))
                        newPoints.Add((x, y));
                } else if (x > fold) {
                    if (!newPoints.Contains((2 * fold - x, y)))
                        newPoints.Add((2 * fold - x, y));
                }
            }
        } else {
            foreach (var (x, y) in points) {
                if (y < fold) {
                    if (!newPoints.Contains((x, y)))
                        newPoints.Add((x, y));
                } else if (y > fold) {
                    if (!newPoints.Contains((x, 2 * fold - y)))
                        newPoints.Add((x, 2 * fold - y));
                }
            }
        }
        return newPoints;
    }

    public override object Part1(PuzzleInput input) {
        long result = 0;

        var lines = input.AsLineArray;
        int lineNr = 0;
        var points = new List<(int, int)>();
        while (lines[lineNr].Length > 0) {
            var parts = lines[lineNr].Split(',').Select(i => int.Parse(i)).ToArray();
            int x = parts[0];
            int y = parts[1];
            points.Add((x, y));
            lineNr += 1;
        }
        lineNr += 1;
        var folds = new List<(bool, int)>();
        while (lineNr < lines.Length) {
            bool xfold = lines[lineNr][11] == 'x';
            int fold = int.Parse(lines[lineNr].Substring(13));
            folds.Add((xfold, fold));
            lineNr += 1;
        }
        points = Fold(points, folds[0].Item2, folds[0].Item1);
        result = points.Count;
        return result;
    }

    public override object Part2(PuzzleInput input) {
        var lines = input.AsLineArray;
        int lineNr = 0;
        var points = new List<(int, int)>();
        while (lines[lineNr].Length > 0) {
            var parts = lines[lineNr].Split(',').Select(i => int.Parse(i)).ToArray();
            int x = parts[0];
            int y = parts[1];
            points.Add((x, y));
            lineNr += 1;
        }
        lineNr += 1;
        var folds = new List<(bool, int)>();
        while (lineNr < lines.Length) {
            bool xfold = lines[lineNr][11] == 'x';
            int fold = int.Parse(lines[lineNr].Substring(13));
            folds.Add((xfold, fold));
            lineNr += 1;
        }
        foreach (var f in folds) {
            points = Fold(points, f.Item2, f.Item1);
        }
        var maxx = points.Select(p => p.Item1).Max();
        var maxy = points.Select(p => p.Item2).Max();
        var result = new StringBuilder();
        result.AppendLine();
        for (var y = 0; y <= maxy; ++y) {
            for (var x = 0; x <= maxx; ++x) {
                if (points.Contains((x, y)))
                    result.Append('#');
                else
                    result.Append(' ');
            }
            result.AppendLine();
        }
        return result.ToString();
    }
}
