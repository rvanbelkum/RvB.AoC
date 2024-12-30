namespace RvB.AoC2024;

public class Day18 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        const int Width = 71;
        const int Height = 71;
        const int Steps = 1024;

        var n = 0;
        var grid = new Grid<bool>(Width, Height);
        foreach (var line in input.GetLinesAsSpans()) {
            line.SplitSpan(',').TryTake(out int x, out int y);
            grid[x, y] = true;
            n += 1;
            if (n == Steps) {
                break;
            }
        }
        GridPos start = (0, 0);
        GridPos end = (Width - 1, Height - 1);
        return Dijkstra.CalcMinimalDistance(start, end, GetNext);

        IEnumerable<(GridPos Pos, int Distance)> GetNext(GridPos pos) {
            foreach (var n in grid.GetOrthogonalNeighbors(pos)) {
                if (grid[n])
                    continue;
                yield return (n, 1);
            }
        }
    }

    public override object? Part2(PuzzleInput input) {
        const int Width = 71;
        const int Height = 71;
        const int Steps = 1024;

        var n = 0;
        var grid = new Grid<bool>(Width, Height);
        GridPos start = (0, 0);
        GridPos end = (Width - 1, Height - 1);
        GridPos blocking = default;
        HashSet<GridPos> potentialBlockers = [];
        foreach (var line in input.GetLinesAsSpans()) {
            line.SplitSpan(',').TryTake(out int x, out int y);
            grid[x, y] = true;
            n += 1;
            if (n == Steps) {
                potentialBlockers = Dijkstra.GetMinimalPathNodes(start, end, GetNext,0).Select(p => p.Node).ToHashSet();
            } else if (n > Steps && potentialBlockers.Contains((x, y))) {
                potentialBlockers = Dijkstra.GetMinimalPathNodes(start, end, GetNext, 0).Select(p => p.Node).ToHashSet();
                if (potentialBlockers.Count == 0) {
                    blocking = (x, y);
                    break;
                }
            }
        }
        return $"{blocking.Col},{blocking.Row}";

        IEnumerable<(GridPos Pos, int Distance)> GetNext(GridPos pos) {
            foreach (var n in grid.GetOrthogonalNeighbors(pos)) {
                if (grid[n])
                    continue;
                yield return (n, 1);
            }
        }
    }
}
