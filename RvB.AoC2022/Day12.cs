namespace RvB.AoC2022;

public class Day12 : AoCDay {
    public override object Part1(PuzzleInput input) {
        var grid = GridFactory.CreateCharGrid(input.AsStringRange());
        var startEnd = grid.Where(c => c.Value == 'S' || c.Value == 'E').ToArray();
        var startIdx = startEnd[0].Value == 'S' ? 0 : 1;
        var start = startEnd[startIdx].Pos;
        var end = startEnd[1 - startIdx].Pos;

        grid[start] = 'a';
        grid[end] = 'z';

        return grid.GetMinimalDistanceCardinal(start, end, (f,t) => grid[t] <= grid[f] + 1);
    }

    public override object Part2(PuzzleInput input) {
        var grid = GridFactory.CreateCharGrid(input.AsStringRange());
        var startEnd = grid.Where(c => c.Value == 'S' || c.Value == 'E').ToArray();
        var startIdx = startEnd[0].Value == 'S' ? 0 : 1;
        var start = startEnd[startIdx].Pos;
        var end = startEnd[1 - startIdx].Pos;

        grid[start] = 'a';
        grid[end] = 'z';

        return grid.GetMinimalDistanceCardinal(end, c => grid[c] == 'a', (f, t) => grid[t] >= grid[f] - 1);
    }
}
