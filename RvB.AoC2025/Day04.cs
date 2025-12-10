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
        var removeCount = 0;
        bool removed;
        do {
            removed = false;
            foreach (var (value, pos) in grid) {
                if (value == '@') {
                    var paperCount = 0;
                    foreach (var neighbor in grid.GetAllNeighbors(pos)) {
                        if (grid[neighbor] == '@') {
                            paperCount += 1;
                        }
                    }
                    if (paperCount < 4) {
                        grid[pos] = '.';
                        removeCount += 1;
                        removed = true;
                    }
                }
            }
        } while (removed);
        return removeCount;
    }
}
