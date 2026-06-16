namespace RvB.AoC2024;

public class Day16 : AoCDay {
    private static IEnumerable<((GridPos Pos, GridPos Dir) Node, int Distance)> GetNext(Grid<char> grid, (GridPos Pos, GridPos Dir) node) {
        foreach (var n in grid.GetCardinalNeighbors(node.Pos)) {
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
        var grid = GridFactory.CreateCharGrid(input.AsStringRange());
        (GridPos Pos, GridPos Dir) start = (grid.Where(c => c.Value == 'S').Select(c => c.Pos).First(), Neighbors.East);

        return Dijkstra.CalcMinimalDistance(start, n => grid[n.Pos] == 'E', n => GetNext(grid, n), 0);
    }

    public override object? Part2(PuzzleInput input) {
        var grid = GridFactory.CreateCharGrid(input.AsStringRange());
        var startEnd = grid.Where(c => c.Value == 'S' | c.Value == 'E').ToArray();
        var startIndex = startEnd[0].Value == 'S' ? 0 : 1;
        var start = (startEnd[startIndex].Pos, Neighbors.East);
        var endPos = startEnd[1 - startIndex].Pos;

        var minDistance = Dijkstra.CalcMinimalDistance(start, n => n.Pos == endPos, GetNext, 0);
        var pathNodes = new HashSet<GridPos>();
        foreach (var path in Dijkstra.GetMinimalPathsNodes(start, n => n.Pos == endPos, GetNext, minDistance)) {
            pathNodes.UnionWith(path.Select(p => p.Node.Pos));
        }
        return pathNodes.Count;

        IEnumerable<((GridPos Pos, GridPos Dir) Node, int Distance)> GetNext((GridPos Pos, GridPos Dir) node) {
            var dir = node.Dir;
            var n = node.Pos.Shift(dir);
            if (grid.TryGetValue(n, out var value) && value != '#') {
                yield return ((n, dir), 1);
            }
            dir = dir.TurnRight();
            n = node.Pos.Shift(dir);
            if (grid.TryGetValue(n, out value) && value != '#') {
                yield return ((n, dir), 1001);
            }
            dir = dir.TurnRight();
            n = node.Pos.Shift(dir);
            if (grid.TryGetValue(n, out value) && value != '#') {
                yield return ((n, dir), 2001);
            }
            dir = dir.TurnRight();
            n = node.Pos.Shift(dir);
            if (grid.TryGetValue(n, out value) && value != '#') {
                yield return ((n, dir), 1001);
            }
        }
    }
}
