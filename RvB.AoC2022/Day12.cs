namespace RvB.AoC2022;

public class Day12 : AoCDay {
    public override object Part1(PuzzleInput input) {
        var grid = GridFactory.CreateCharGrid(input.AsSpan());
        var startEnd = grid.Where(c => c.Value == 'S' || c.Value == 'E').ToArray();
        var startIdx = startEnd[0].Value == 'S' ? 0 : 1;
        var start = startEnd[startIdx].Pos;
        var end = startEnd[1 - startIdx].Pos;

        grid[start] = 'a';
        grid[end] = 'z';

        return Dijkstra.CalcMinimalDistance(start, end, GetNext);

        IEnumerable<(GridPos, int)> GetNext(GridPos pos) {
            var currValue = grid[pos];
            foreach (var n in grid.GetOrthogonalNeighbors(pos)) {
                if (grid[n] == currValue + 1 || grid[n] <= currValue) {
                    yield return (n, 1);
                }
            }
        }
    }

    public override object Part2(PuzzleInput input) {
        var grid = GridFactory.CreateCharGrid(input.AsSpan());
        var startEnd = grid.Where(c => c.Value == 'S' || c.Value == 'E').ToArray();
        var startIdx = startEnd[0].Value == 'S' ? 0 : 1;
        var start = startEnd[startIdx].Pos;
        var end = startEnd[1 - startIdx].Pos;

        grid[start] = 'a';
        grid[end] = 'z';

        return Dijkstra.CalcMinimalDistance(end, c => grid[c] == 'a', GetNext, 0);

        IEnumerable<(GridPos, int)> GetNext(GridPos pos) {
            var currValue = grid[pos];
            foreach (var n in grid.GetOrthogonalNeighbors(pos)) {
                if (grid[n] == currValue - 1 || grid[n] >= currValue) {
                    yield return (n, 1);
                }
            }
        }
    }
}
