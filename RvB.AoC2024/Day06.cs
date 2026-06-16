using System.Numerics;

namespace RvB.AoC2024;

public class Day06 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var grid = GridFactory.CreateCharGrid(input.AsStringRange());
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

    const int North = 0;
    const int East = 1;
    const int South = 2;
    const int West = 3;
    private static readonly (int Col, int Row)[] s_directionMap = [(0, -1), (1, 0), (0, 1), (-1, 0)];

    private static bool HasLoop(Grid<char> grid, Dictionary<GridPos, int> visited, GridPos pos, GridPos block, int dir) {
        var newlyVisited = new HashSet<(GridPos, int)>();
        while (true) {
            if (!newlyVisited.Add((pos, dir))) {
                return true;
            }
            if (visited.HasValueBits(pos, 1 << dir)) {
                return true;
            }
            GridPos nextPos = pos.Move(s_directionMap[dir]);
            if (!grid.TryGetValue(nextPos, out var value)) {
                return false;
            }
            while (nextPos != block && value == '.') {
                pos = nextPos;
                nextPos = nextPos.Move(s_directionMap[dir]);
                if (!grid.TryGetValue(nextPos, out value)) {
                    return false;
                }
            }
            while (nextPos == block || value == '#') {
                dir = (dir + 1) % 4;
                nextPos = pos.Move(s_directionMap[dir]);
                if (!grid.TryGetValue(nextPos, out value)) {
                    return false;
                }
            }
            pos = nextPos;
        }
    }

    public override object? Part2(PuzzleInput input) {
        var grid = GridFactory.CreateCharGrid(input.AsStringRange());
        var (_, pos) = grid.Where(c => c.Value == '^').First();
        var dir = North;
        var visited = new Dictionary<GridPos, int>();
        var count = 0;
        while (grid.InBounds(pos)) {
            var nextPos = pos.Move(s_directionMap[dir]);
            var nextDir = dir;
            while (grid.TryGetValue(nextPos, out var value) && value == '#') {
                nextDir = (nextDir + 1) % 4;
                nextPos = pos.Move(s_directionMap[nextDir]);
            }
            if (grid.InBounds(nextPos) && !visited.ContainsKey(nextPos) && nextPos != pos) {
                if (HasLoop(grid, visited, pos, nextPos, dir)) {
                    count += 1;
                }
            }
            visited.AddOrUpdateValueBits(pos, 1 << dir);
            pos = nextPos;
            dir = nextDir;
        }
        return count;
    }
}

public static class DictionaryBitExtension {
    public static void AddOrUpdateValueBits<T, U>(this Dictionary<T, U> dict, T key, U value) where U : IBinaryNumber<U> where T : notnull {
        if (!dict.TryGetValue(key, out var dictValue)) {
            dict[key] = value;
        } else {
            dict[key] = dictValue | value;
        }
    }
    public static bool HasValueBits<T, U>(this Dictionary<T, U> dict, T key, U value) where U : IBinaryNumber<U> where T : notnull {
        if (!dict.TryGetValue(key, out var dictValue)) {
            return false;
        }
        return (dictValue & value) == value;
    }
}
