namespace RvB.AoC2025;

public class Day05 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var (freshIdRanges, availableIds) = input.AsSections();
        var ranges = new List<(long Start, long End)>();
        foreach (var range in freshIdRanges.GetLines()) {
            var (start, end) = range.Split('-');
            ranges.Add((long.Parse(start), long.Parse(end)));
        }
        var freshCount = 0;
        foreach (var id in availableIds.GetLines()) {
            var idNum = long.Parse(id);
            foreach (var (start, end) in ranges) {
                if (idNum >= start && idNum <= end) {
                    freshCount += 1;
                    break;
                }
            }
        }
        return freshCount;
    }

    public override object? Part2(PuzzleInput input) {
        var (freshIdRanges, _) = input.AsSections();
        var ranges = new List<(long Start, long End)>();
        foreach (var range in freshIdRanges.GetLines()) {
            var (start, end) = range.Split('-');
            MergeRange(ranges, (long.Parse(start), long.Parse(end)));
        }
        return ranges.Sum(r => r.End - r.Start + 1);
    }

    private static void MergeRange(List<(long Start, long End)> ranges, (long Start, long End) range) {
        var overlapping = ranges.Where(r => !(range.End < r.Start) && !(range.Start > r.End)).ToArray();
        if (overlapping.Length == 0) {
            ranges.Add(range);
        } else {
            ranges.Add((Math.Min(range.Start, overlapping.Min(r => r.Start)), Math.Max(range.End, overlapping.Max(r => r.End))));
            foreach (var r in overlapping)
                ranges.Remove(r);
        }
    }
}
