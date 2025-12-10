namespace RvB.AoC2025;

public class Day04 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var grid = GridFactory.CreateCharGrid(input.AsStringRange());
        var moveable = 0;
        foreach (var (value, pos) in grid) {
            if (value == '@') {
                var paperCount = 0;
                foreach (var neighbor in grid.GetAllNeighbors(pos)) {
                    if (grid[neighbor] == '@') {
                        paperCount += 1;
                    }
                }
                if (paperCount < 4) {
                    moveable += 1;
                }
            }
        }
        return moveable;
    }

    public override object? Part2(PuzzleInput input) {
        var grid = GridFactory.CreateCharGrid(input.AsStringRange());
        var rolls = new Dictionary<GridPos, int>();
        var removeCount = 0;
        foreach (var (value, pos) in grid) {
            if (value == '@') {
                var paperCount = 0;
                foreach (var neighbor in grid.GetAllNeighbors(pos)) {
                    if (grid[neighbor] == '@') {
                        paperCount += 1;
                    }
                }
                rolls.Add(pos, paperCount);
            }
        }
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
            canBeMoved = rolls.Where(r => r.Value < 4).ToArray();
        }
        return removeCount;
    }
}
