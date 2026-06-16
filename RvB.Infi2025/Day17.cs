namespace RvB.Infi2025;

internal class Day17 : AoCDay {
    private static (List<(int x, int y)> Robots, List<(int dx, int dy)> Moves) ParseInput(PuzzleInput input) {
        var robots = new List<(int x, int y)>();
        var (p1, p2) = input.AsStringRange().Split("](");
        foreach (var r in p1[1..].Split("][")) {
            r.Split(',').TryTake(out int x, out int y);
            robots.Add((x, y));
        }
        var moves = new List<(int x, int y)>();
        foreach (var m in p2[..^1].Split(")(")) {
            m.Split(',').TryTake(out int x, out int y);
            moves.Add((x, y));
        }
        return (robots, moves);
    }

    public override object? Part1(PuzzleInput input) {
        var (robots, moves) = ParseInput(input);
        int robot = 0;
        int conflicts = 0;
        var unique = new HashSet<(int x, int y)>();
        foreach (var (dx, dy) in moves) {
            if (robot == 0) {
                unique.Clear();
            }
            var newPos = (robots[robot].x + dx, robots[robot].y + dy);
            if (!unique.Add(newPos)) {
                conflicts += 1;
            }
            robots[robot] = newPos;
            robot = (robot + 1) % robots.Count;
        }
        return conflicts;
    }

    public override object? Part2(PuzzleInput input) {
        var (robots, moves) = ParseInput(input);
        var grid = new HashSet<(int x, int y)>();
        int robot = 0;
        var unique = new HashSet<(int x, int y)>();
        foreach (var (dx, dy) in moves) {
            if (robot == 0) {
                unique.Clear();
            }
            var newPos = (robots[robot].x + dx, robots[robot].y + dy);
            if (!unique.Add(newPos)) {
                grid.Add(newPos);
            }
            robots[robot] = newPos;
            robot = (robot + 1) % robots.Count;
        }
        var (left, top) = Console.GetCursorPosition();
        var (colOffset, rowOffset) = (grid.Min(c => c.x), grid.Min(c => c.y));
        var maxRow = top;
        foreach (var (col, row) in grid) {
            Console.SetCursorPosition(left + col - colOffset, top + row - rowOffset);
            Console.Write('#');
            maxRow = Math.Max(maxRow, top + row - rowOffset);
        }
        Console.SetCursorPosition(0, maxRow + 1);
        return 0;
    }
}
