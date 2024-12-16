namespace RvB.AoC2024;

public class Day16 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var grid = GridFactory.CreateCharGrid(input.AsSpan());
        (GridPos Pos, GridPos Dir) start = (grid.Where(c => c.Value == 'S').Select(c => c.Pos).First(), Neighbors.East);

        return Dijkstra.CalcMinimalDistance(start, n => grid[n.Pos] == 'E', GetNext, 0);

        IEnumerable<((GridPos Pos, GridPos Dir) Node, int Distance)> GetNext((GridPos Pos, GridPos Dir) node) {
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
    }

    public override object? Part2(PuzzleInput input) {
        var grid = GridFactory.CreateCharGrid(input.AsSpan());
        (GridPos Pos, GridPos Dir) start = (grid.Where(c => c.Value == 'S').Select(c => c.Pos).First(), Neighbors.East);

        var pathNodes = new HashSet<GridPos>();
        foreach (var path in Dijkstra.GetMinimalPaths(start, n => grid[n.Pos] == 'E', GetNext, 0)) {
            foreach (var node in path) {
                pathNodes.Add(node.Node.Pos);
            }
        }
        return pathNodes.Count;

        IEnumerable<((GridPos Pos, GridPos Dir) Node, int Distance)> GetNext((GridPos Pos, GridPos Dir) node) {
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
    }
}
