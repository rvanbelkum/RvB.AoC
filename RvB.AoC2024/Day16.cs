namespace RvB.AoC2024;

public class Day16 : AoCDay {
    private static IEnumerable<((GridPos Pos, GridPos Dir) Node, int Distance)> GetNext(Grid<char> grid, (GridPos Pos, GridPos Dir) node) {
        foreach (var n in grid.GetOrthogonalNeighbors(node.Pos)) {
            if (grid[n] == '#')
                continue;
            if (n == node.Pos.Shift(node.Dir))
                yield return ((n, node.Dir), 1);
            else if (node.Pos == n.Shift(node.Dir))
                yield return ((n, (-node.Dir.Col, -node.Dir.Row)), 2001);
            else
                yield return ((n, (n.Col - node.Pos.Col, n.Row - node.Pos.Row)), 1001);
        }
    }

    public override object? Part1(PuzzleInput input) {
        var grid = GridFactory.CreateCharGrid(input.AsSpan());
        (GridPos Pos, GridPos Dir) start = (grid.Where(c => c.Value == 'S').Select(c => c.Pos).First(), Neighbors.East);

        return Dijkstra.CalcMinimalDistance(start, n => grid[n.Pos] == 'E', n => GetNext(grid, n), 0);
    }

    public override object? Part2(PuzzleInput input) {
        var grid = GridFactory.CreateCharGrid(input.AsSpan());
        (GridPos Pos, GridPos Dir) start = (grid.Where(c => c.Value == 'S').Select(c => c.Pos).First(), Neighbors.East);

        var minDistance = Dijkstra.CalcMinimalDistance(start, n => grid[n.Pos] == 'E', n => GetNext(grid, n), 0);
        var pathNodes = new HashSet<GridPos>();
        foreach (var path in Dijkstra.GetMinimalPaths(start, n => grid[n.Pos] == 'E', n => GetNext(grid, n), minDistance)) {
            pathNodes.UnionWith(path.Select(p => p.Node.Pos));
        }
        return pathNodes.Count;
    }
}
