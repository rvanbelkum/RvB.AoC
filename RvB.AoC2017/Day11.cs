namespace RvB.AoC2017;

public class Day11 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var dx = 0;
        var dy = 0;

        foreach (var step in input.AsStringRange().Split(',')) {
            switch (step.ToString()) {
                case "n":
                    dy -= 2;
                    break;
                case "ne":
                    dy -= 1;
                    dx += 1;
                    break;
                case "nw":
                    dy -= 1;
                    dx -= 1;
                    break;
                case "s":
                    dy += 2;
                    break;
                case "se":
                    dy += 1;
                    dx += 1;
                    break;
                case "sw":
                    dy += 1;
                    dx -= 1;
                    break;
            }
        }
        var distance = Math.Abs(dx);
        if (Math.Abs(dy) > Math.Abs(dx)) {
            distance += Math.Abs(Math.Abs(dy) - Math.Abs(dx)) / 2;
        }
        return distance;
    }

    public override object? Part2(PuzzleInput input) {
        var dx = 0;
        var dy = 0;
        var maxDistance = 0;

        foreach (var step in input.AsStringRange().Split(',')) {
            switch (step.ToString()) {
                case "n":
                    dy -= 2;
                    break;
                case "ne":
                    dy -= 1;
                    dx += 1;
                    break;
                case "nw":
                    dy -= 1;
                    dx -= 1;
                    break;
                case "s":
                    dy += 2;
                    break;
                case "se":
                    dy += 1;
                    dx += 1;
                    break;
                case "sw":
                    dy += 1;
                    dx -= 1;
                    break;
            }
            maxDistance = Math.Max(maxDistance, Math.Abs(dy - dx) / 2);
            var distance = Math.Abs(dx);
            if (Math.Abs(dy) > Math.Abs(dx)) {
                distance += Math.Abs(Math.Abs(dy) - Math.Abs(dx)) / 2;
            }
            maxDistance = Math.Max(maxDistance, distance);

        }
        return maxDistance;
    }
}
