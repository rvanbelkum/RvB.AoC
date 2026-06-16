namespace RvB.AoC2024;

public class Day25 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        const int Size = 5;
        var locks = new List<int[]>();
        var keys = new List<int[]>();
        foreach (var section in input.AsSections()) {
            var grid = GridFactory.Create(section.AsStringRange(), c => c == '.' ? 0 : 1);
            Debug.Assert(grid.Height == Size + 2);
            Debug.Assert(grid.Width == Size);
            var n = new int[Size];
            int i = 0;
            foreach (var column in grid.Cols) {
                foreach (var (value, _) in column.Skip(1).SkipLast(1)) {
                    n[i] += value;
                }
                i += 1;
            }
            if (grid[0, 0] == 1) {
                locks.Add(n);
            } else {
                keys.Add(n);
            }
        }
        var count = 0;
        foreach (var (key, @lock) in Cartesian.Product(keys, locks)) {
            bool fits = true;
            for (int i = 0; i < Size; i += 1) {
                if (key[i] + @lock[i] > Size) {
                    fits = false;
                    break;
                }
            }
            if (fits) {
                count += 1;
            }
        }
        return count;
    }

    public override object? Part2(PuzzleInput input) {
        return null;
    }
}
