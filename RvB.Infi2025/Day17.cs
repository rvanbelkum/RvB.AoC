namespace RvB.Infi2025;

internal class Day17 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var robots = new List<(int x, int y)>();
        var (p1, p2) = input.AsStringRange().Split("](");
        foreach (var r in p1.Slice(1).Split("][")) {
            r.Split(',').TryTake(out int x, out int y);
            robots.Add((x, y));
        }
        int robot = 0;
        int conflicts = 0;
        var unique = new HashSet<(int x, int y)>();
        foreach (var m in p2[..^1].Split(")(")) {
            if (robot == 0) {
                unique.Clear();
            }
            m.Split(',').TryTake(out int x, out int y);
            var newPos = (robots[robot].x + x, robots[robot].y + y);
            if (!unique.Add(newPos)) {
                conflicts += 1;
            }
            robots[robot] = newPos;
            robot = (robot + 1) % robots.Count;
        }
        return conflicts;
    }

    public override object? Part2(PuzzleInput input) {
        var grid = new SparseGrid<bool>(1) { AutoGrow = SparseGridBehavior.Autogrow };
        var robots = new List<(int x, int y)>();
        var (p1, p2) = input.AsStringRange().Split("](");
        foreach (var r in p1.Slice(1).Split("][")) {
            r.Split(',').TryTake(out int x, out int y);
            robots.Add((x, y));
            grid[(x, y)] = true;
        }
        int robot = 0;
        var unique = new HashSet<(int x, int y)>();
        foreach (var m in p2[..^1].Split(")(")) {
            if (robot == 0) {
                unique.Clear();
            }
            m.Split(',').TryTake(out int x, out int y);
            var newPos = (robots[robot].x + x, robots[robot].y + y);
            robots[robot] = newPos;
            if (!unique.Add(newPos)) {
                grid[newPos] = true;
            }
            robot = (robot + 1) % robots.Count;
        }
        var (left, top) = Console.GetCursorPosition();
        var (colOffset, rowOffset) = grid.TopLeft;
        var maxRow = top;
        foreach (var ((col, row), _) in grid) {
            Console.SetCursorPosition(left + col - colOffset, top + row - rowOffset);
            Console.Write('#');
            maxRow = Math.Max(maxRow, top + row - rowOffset);
        }
        Console.SetCursorPosition(0, maxRow + 1);
        return 0;
    }
}
