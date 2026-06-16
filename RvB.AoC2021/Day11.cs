namespace RvB.AoC2021;

public class Day11 : AoCDay {
    public override object Part1(PuzzleInput input) {
        long result = 0;

        var grid = GridFactory.CreateNumericGrid<int>(input.AsStringRange());
        for (var step = 0; step < 100; ++step) {
            var toFlash = new Queue<GridPos>();

            foreach (var (value, pos) in grid) {
                grid[pos] = value + 1;
                if (value > 8)
                    toFlash.Enqueue(pos);
            }

            var flashed = new HashSet<GridPos>();
            while (toFlash.TryDequeue(out var pos)) {
                if (!flashed.Add(pos))
                    continue;
                foreach (var neighbor in grid.GetAllNeighbors(pos)) {
                    grid[neighbor] += 1;
                    if (grid[neighbor] > 9) {
                        toFlash.Enqueue(neighbor);
                    }
                }
            }
            foreach (var flash in flashed) {
                grid[flash] = 0;
            }
            result += flashed.Count;
        }
        return result;
    }

    public override object Part2(PuzzleInput input) {
        long result = 0;

        var grid = GridFactory.CreateNumericGrid<int>(input.AsStringRange());
        for (var step = 0; ; ++step) {
            var toFlash = new Queue<GridPos>();

            foreach (var (value, pos) in grid) {
                grid[pos] = value + 1;
                if (value > 8)
                    toFlash.Enqueue(pos);
            }

            var flashed = new HashSet<GridPos>();
            while (toFlash.TryDequeue(out var pos)) {
                if (!flashed.Add(pos))
                    continue;
                foreach (var neighbor in grid.GetAllNeighbors(pos)) {
                    grid[neighbor] += 1;
                    if (grid[neighbor] > 9) {
                        toFlash.Enqueue(neighbor);
                    }
                }
            }
            if (flashed.Count == 100) {
                result = step + 1;
                break;
            }
            foreach (var flash in flashed) {
                grid[flash] = 0;
            }
            result += flashed.Count;
        }
        return result;
    }
}
