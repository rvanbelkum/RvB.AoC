namespace RvB.AoC2021;

public class Day07 : AoCDay {
    static int CountFuel(int[] positions, int targetPosition) {
        return positions.Select(p => Math.Abs(p - targetPosition)).Sum();
    }

    public override object Part1(PuzzleInput input) {
        var positions = input.AsStringRange().Split(',').Select(h => int.Parse(h)).ToArray();
        Array.Sort(positions);
        var l = positions.Length / 2;
        var med = positions[l];

        var min = int.MaxValue;
        for (var p = med - 2; p <= med + 2; ++p) {
            var f = CountFuel(positions, p);
            min = Math.Min(min, f);
        }
        return min;
    }

    static int CountFuel2(int[] positions, int targetPosition) {
        return positions.Select(p => { var n = Math.Abs(p - targetPosition); return n * (n + 1) / 2; }).Sum();
    }

    public override object Part2(PuzzleInput input) {
        var positions = input.AsStringRange().Split(',').Select(h => int.Parse(h)).ToArray();
        Array.Sort(positions);
        var l = positions.Length / 2;
        var med = positions[l];

        var f = CountFuel2(positions, med);
        var dx = 1;
        var f1 = CountFuel2(positions, med + dx);
        while (f1 < f) {
            f = f1;
            dx += 1;
            f1 = CountFuel2(positions, med + dx);
        }
        dx = 1;
        f1 = CountFuel2(positions, med - dx);
        while (f1 < f) {
            f = f1;
            dx += 1;
            f1 = CountFuel2(positions, med - dx);
        }
        return f;
    }
}
