using System.Globalization;

namespace RvB.AoC2017;

public class Day14 : AoCDay {
    const int Rounds = 64;

    public override object? Part1(PuzzleInput input) {
        var bits = 0;
        foreach (var n in Enumerable.Range(0, 128)) {
            var hash = Day10.CreateHashWithSuffix(Rounds, $"{input.AsStringRange()}-{n}").AsSpan();
            for (var k = 0; k < hash.Length; k += 2) {
                var bin = int.Parse(hash.Slice(k, 2), NumberStyles.HexNumber);
                while (bin > 0) {
                    bits += bin & 1;
                    bin >>= 1;
                }
            }
        }
        return bits;
    }

    public override object? Part2(PuzzleInput input) {
        var grid = new Grid<bool>(128, 128);
        foreach (var row in Enumerable.Range(0, 128)) {
            var hash = Day10.CreateHashWithSuffix(Rounds, $"{input.AsStringRange()}-{row}").AsSpan();
            var col = 0;
            for (var k = 0; k < hash.Length; k += 2) {
                var bin = int.Parse(hash.Slice(k, 2), NumberStyles.HexNumber);
                var offset = 7;
                while (bin > 0) {
                    grid[col + offset, row] = (bin & 1) == 1;
                    bin >>= 1;
                    offset -= 1;
                }
                col += 8;
            }
        }

        var regions = 0;
        HashSet<GridPos> allToVisit = grid.Where(c => c.Value).Select(c => c.Pos).ToHashSet();
        while (allToVisit.Count > 0) {
            var pos = allToVisit.ElementAt(0);
            HashSet<GridPos> regionPos = [pos];
            while (regionPos.Count > 0) {
                pos = regionPos.ElementAt(0);
                regionPos.Remove(pos);
                allToVisit.Remove(pos);
                foreach (var cell in grid.GetCardinalNeighbors(pos)) {
                    if (allToVisit.Contains(cell)) {
                        regionPos.Add(cell);
                    }
                }
            }
            regions += 1;
        }
        return regions;
    }
}
