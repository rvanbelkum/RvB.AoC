namespace RvB.AoC2016;

using Pos = (int X, int Y);

public class Day01 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        Pos position = (0, 0);
        Pos direction = (0, -1);
        foreach (var step in input.AsStringRange().Split(", ")) {
            if (step[0] == 'R') {
                direction = direction.TurnRight();
            } else {
                direction = direction.TurnLeft();
            }
            var distance = int.Parse(step.Slice(1));
            position = position.Move((direction.X * distance, direction.Y * distance));
        }
        return Math.Abs(position.X) + Math.Abs(position.Y);
    }

    public override object? Part2(PuzzleInput input) {
        Pos position = (0, 0);
        Pos direction = (0, -1);
        HashSet<Pos> visited = [position];
        foreach (var step in input.AsStringRange().Split(", ")) {
            if (step[0] == 'R') {
                direction = direction.TurnRight();
            } else {
                direction = direction.TurnLeft();
            }
            var distance = int.Parse(step.Slice(1));
            while (distance > 0) {
                position = position.Move(direction);
                if (!visited.Add(position)) {
                    break;
                }
                distance -= 1;
            }
            if (distance > 0)
                break;
        }
        return Math.Abs(position.X) + Math.Abs(position.Y);
    }
}
