using RvB.Span.Linq;

namespace RvB.AoC2025;

public class Day04 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var grid = GridFactory.CreateCharGrid(input.AsStringRange());
        return grid
            .AsIterable()
            .Count(c => c.Value == '@' && grid.GetAllNeighbors(c.Pos).Count(n => grid[n] == '@') < 4);
    }

    public override object? Part2(PuzzleInput input) {
        var grid = GridFactory.CreateCharGrid(input.AsStringRange());
        var rolls = new Dictionary<GridPos, int>();

        grid.AsIterable()
            .Where(c => c.Value == '@')
            .Action(c => rolls.Add(c.Pos, grid.GetAllNeighbors(c.Pos).Count(n => grid[n] == '@')));

        var removeCount = 0;
        var canBeMoved = rolls.Where(r => r.Value < 4).ToArray();
        while (canBeMoved.Length > 0) {
            foreach (var (pos, _) in canBeMoved) {
                rolls.Remove(pos);
                removeCount += 1;
                foreach (var neighbor in grid.GetAllNeighbors(pos)) {
                    if (rolls.TryGetValue(neighbor, out var paperCount)) {
                        rolls[neighbor] = paperCount - 1;
                    }
                }
            }
            canBeMoved = [.. rolls.Where(r => r.Value < 4)];
        }
        return removeCount;
    }
}
