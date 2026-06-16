namespace RvB.AoC2024;

public class Day12 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var grid = GridFactory.CreateCharGrid(input.AsStringRange());
        var processed = new HashSet<GridPos>();
        var (col, row) = (0, 0);
        var price = 0;
        while (row < grid.Height) {
            var (area, fence) = GetPlot((col, row));
            price += area * fence;
            while (processed.Contains((col, row)) && row < grid.Height) {
                col = (col + 1) % grid.Width;
                if (col == 0) {
                    row = row + 1;
                }
            }
        }
        return price;

        (int Area, int Fence) GetPlot(GridPos pos) {
            var toProcess = new Queue<GridPos>();
            toProcess.Enqueue(pos);
            var fence = 0;
            var area = 0;
            while (toProcess.TryDequeue(out pos)) {
                if (!processed.Add(pos)) {
                    continue;
                }
                area += 1;
                var additionalFence = 4;
                foreach (var p in grid.GetCardinalNeighbors(pos)) {
                    if (grid[p] == grid[pos]) {
                        toProcess.Enqueue(p);
                        additionalFence -= 1;
                    }
                }
                fence += additionalFence;
            }
            return (area, fence);
        }
    }

    public override object? Part2(PuzzleInput input) {
        var grid = GridFactory.CreateCharGrid(input.AsStringRange());
        var processed = new HashSet<GridPos>();
        var (col, row) = (0, 0);
        var price = 0;
        while (row < grid.Height) {
            var (area, sides) = GetPlot((col, row));
            price += area * sides;
            while (processed.Contains((col, row)) && row < grid.Height) {
                col = (col + 1) % grid.Width;
                if (col == 0) {
                    row = row + 1;
                }
            }
        }
        return price;

        (int Area, int Sides) GetPlot(GridPos pos) {
            var toProcess = new Queue<GridPos>();
            toProcess.Enqueue(pos);
            var corners = 0;
            var area = 0;
            while (toProcess.TryDequeue(out pos)) {
                if (!processed.Add(pos)) {
                    continue;
                }
                area += 1;
                foreach (var p in grid.GetCardinalNeighbors(pos)) {
                    if (grid[p] == grid[pos]) {
                        toProcess.Enqueue(p);
                    }
                }
                corners += CountCorners(pos);
            }
            return (area, corners);
        }

        int CountCorners(GridPos pos) {
            var neighors = new List<GridPos>();
            foreach (var p in grid.GetAllNeighbors(pos)) {
                if (grid[pos] == grid[p]) {
                    neighors.Add((p.Col - pos.Col, p.Row - pos.Row));
                }
            }
            var corners = 0;
            if (neighors.Contains(Neighbors.North) && neighors.Contains(Neighbors.West) && !neighors.Contains(Neighbors.NorthWest)) {
                corners += 1;
            }
            if (neighors.Contains(Neighbors.North) && neighors.Contains(Neighbors.East) && !neighors.Contains(Neighbors.NorthEast)) {
                corners += 1;
            }
            if (neighors.Contains(Neighbors.South) && neighors.Contains(Neighbors.West) && !neighors.Contains(Neighbors.SouthWest)) {
                corners += 1;
            }
            if (neighors.Contains(Neighbors.South) && neighors.Contains(Neighbors.East) && !neighors.Contains(Neighbors.SouthEast)) {
                corners += 1;
            }
            if (!(neighors.Contains(Neighbors.North) || neighors.Contains(Neighbors.West))) {
                corners += 1;
            }
            if (!(neighors.Contains(Neighbors.North) || neighors.Contains(Neighbors.East))) {
                corners += 1;
            }
            if (!(neighors.Contains(Neighbors.South) || neighors.Contains(Neighbors.West))) {
                corners += 1;
            }
            if (!(neighors.Contains(Neighbors.South) || neighors.Contains(Neighbors.East))) {
                corners += 1;
            }
            return corners;
        }
    }
}
