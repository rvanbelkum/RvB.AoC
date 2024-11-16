namespace RvB.AoC2023;

public class Day12 : AoCDay {
    private static bool CanPlaceBlock(char cell) => cell == '?' || cell == '#';

    private static readonly Dictionary<string, long> s_calculated = [];

    private static long GetOptionCount(ReadOnlySpan<char> block, IEnumerable<int> sizes) {
        string key = $"{block}|{string.Join(',', sizes)}";
        if (s_calculated.TryGetValue(key, out long value)) {
            return value;
        }
        long optionCount = 0;
        int size = sizes.First();
        int idx = 0;
        while (true) {
            while (idx < block.Length && !CanPlaceBlock(block[idx])) {
                idx += 1;
            }
            if (idx >= block.Length)
                break;
            ;
            int offset = idx;
            int firstBlockIdx = -1;
            while (idx < block.Length && idx - offset < size && CanPlaceBlock(block[idx])) {
                if (firstBlockIdx == -1 && block[idx] == '#')
                    firstBlockIdx = idx;
                idx += 1;
            }
            if (idx - offset == size) {
                if (idx < block.Length && block[idx] == '#') {
                    ; // Needs to be followed by a non-block
                } else if (sizes.Count() > 1) {
                    if (block.Length > idx) {
                        optionCount += GetOptionCount(block[(idx + 1)..], sizes.Skip(1));
                    }
                } else {
                    if (!block[idx..].Contains('#')) {
                        optionCount += 1;
                    }
                }
                if (firstBlockIdx != -1) {
                    if (firstBlockIdx == offset) {
                        break;
                    }
                }
                idx = offset + 1;
            } else if (firstBlockIdx != -1) {
                break;
            }
        }
        s_calculated[key] = optionCount;
        return optionCount;
    }

    public override object Part1(PuzzleInput input) {
        long result = 0;

        foreach (var line in input.GetLinesAsSpans()) {
            var (pattern, arr) = line.SplitSpan(" ");
            var arrangement = arr.SplitSpan(",").ToNumberArray<int>();

            var n = GetOptionCount(pattern, arrangement);
            result += n;
        }

        return result;
    }

    public override object Part2(PuzzleInput input) {
        long result = 0;

        foreach (var line in input.GetLinesAsSpans()) {
            var (pattern1, arr) = line.SplitSpan(" ");
            var arrangement1 = arr.SplitSpan(",").ToNumberArray<int>();

            var pattern = string.Join('?', Enumerable.Repeat(pattern1.ToString(), 5));
            var arrangement = Enumerable.Repeat(arrangement1, 5).SelectMany(i => i);

            var n = GetOptionCount(pattern.AsSpan(), arrangement);
            result += n;
        }
        return result;
    }
}
