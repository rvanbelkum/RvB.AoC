namespace RvB.AoC2016;

public class Day04 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var result = 0;
        foreach (var room in input.GetLinesAsSpans()) {
            var occs = new int[26];
            var enumerator = room.SplitSpan('-');
            foreach (var ss in enumerator.SkipLast(1)) {
                foreach (var ch in ss) {
                    occs[ch - 'a']++;
                }
            }
            var seq = string.Join("", occs.Select((c, i) => new { c, i }).OrderByDescending(ci => ci.c).ThenBy(ci => ci.i).Take(5).Select(ci => ((char)(ci.i + 'a'))));
            var (id, checksum) = enumerator.Last().SplitSpan('[');
            if (checksum[..^1].SequenceEqual(seq)) {
                result += int.Parse(id, null);
            }
        }
        return result;
    }

    public override object? Part2(PuzzleInput input) {
        var result = 0;
        foreach (var room in input.GetLinesAsSpans()) {
            var occs = new int[26];
            var enumerator = room.SplitSpan('-');
            foreach (var ss in enumerator.SkipLast(1)) {
                foreach (var ch in ss) {
                    occs[ch - 'a']++;
                }
            }
            var seq = string.Join("", occs.Select((c, i) => new { c, i }).OrderByDescending(ci => ci.c).ThenBy(ci => ci.i).Take(5).Select(ci => ((char)(ci.i + 'a'))));
            var (id, checksum) = enumerator.Last().SplitSpan('[');
            if (checksum[..^1].SequenceEqual(seq)) {
                var sectorId = int.Parse(id, null);
                var text = string.Empty;
                foreach (var ss in enumerator.SkipLast(1)) {
                    foreach (var ch in ss) {
                        var cn = (char)(((ch - 'a') + sectorId) % 26 + 'a');
                        text += cn;
                    }
                    text += ' ';
                }
                if (text.Contains("northpole")) {
                    result = sectorId;
                    break;
                }
            }
        }
        return result;
    }
}
