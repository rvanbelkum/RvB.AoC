namespace RvB.AoC2024;

public class Day06 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var grid = GridFactory.CreateCharGrid(input.AsSpan());
        var (_, pos) = grid.Where(c => c.Value == '^').First();
        (int Col, int Row) dir = (0, -1);
        var visited = new HashSet<GridPos>();
        while (grid.InBounds(pos)) {
            visited.Add(pos);
            var nextPos = (pos.Col + dir.Col, pos.Row + dir.Row);
            while (grid.InBounds(nextPos) && grid[nextPos] == '#') {
                dir = dir.TurnRight();
                nextPos = (pos.Col + dir.Col, pos.Row + dir.Row);
            }
            pos = nextPos;
        }
        return visited.Count;
    }

    bool HasLoop(Grid<char> grid, Dictionary<GridPos, HashSet<(int, int)>> visited, GridPos pos, GridPos block, (int Col, int Row) dir) {
        var newlyVisited = new Dictionary<GridPos, HashSet<(int, int)>>();
        while (grid.InBounds(pos)) {
            newlyVisited.AddOrUpdate(pos, dir);
            var nextPos = (pos.Col + dir.Col, pos.Row + dir.Row);
            while (grid.InBounds(nextPos) && (grid[nextPos] == '#' || nextPos == block)) {
                dir = dir.TurnRight();
                nextPos = (pos.Col + dir.Col, pos.Row + dir.Row);
            }
            if (newlyVisited.TryGetValue(nextPos, out var directions) && directions.Contains(dir)) {
                return true;
            }
            if (visited.TryGetValue(nextPos, out directions) && directions.Contains(dir)) {
                return true;
            }
            pos = nextPos;
        }
        return false;
    }

    public override object? Part2(PuzzleInput input) {
        var grid = GridFactory.CreateCharGrid(input.AsSpan());
        var (_, pos) = grid.Where(c => c.Value == '^').First();
        (int Col, int Row) dir = (0, -1);
        var visited = new Dictionary<GridPos, HashSet<(int, int)>>();
        var count = 0;
        while (grid.InBounds(pos)) {
            var nextPos = (pos.Col + dir.Col, pos.Row + dir.Row);
            var nextDir = dir;
            while (grid.InBounds(nextPos) && grid[nextPos] == '#') {
                nextDir = nextDir.TurnRight();
                nextPos = (pos.Col + nextDir.Col, pos.Row + nextDir.Row);
            }
            if (grid.InBounds(nextPos) && !visited.ContainsKey(nextPos) && nextPos != pos) {
                if (HasLoop(grid, visited, pos, nextPos, dir)) {
                    count += 1;
                }
            }
            visited.AddOrUpdate(pos, dir);
            pos = nextPos;
            dir = nextDir;
        }
        return count;
    }
}
