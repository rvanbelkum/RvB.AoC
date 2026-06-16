namespace RvB.AoC2018;

public static class StringExtensions {
    public static string Remove(this string s, string value1, string value2) {
        var source = s.AsSpan();
        char[] dest = new char[source.Length];
        var destSpan = dest.AsSpan();

        var idx1 = source.IndexOf(value1);
        var idx2 = source.IndexOf(value2);
        while (idx1 != -1 || idx2 != -1) {
            if (idx1 != -1 && (idx2 == -1 || idx1 < idx2)) {
                source.Slice(0, idx1).CopyTo(destSpan);
                destSpan = destSpan.Slice(idx1);
                source = source.Slice(idx1 + value1.Length);
                if (idx2 != -1) {
                    idx2 -= idx1 + value1.Length;
                    if (idx2 < 0) {
                        idx2 = source.IndexOf(value2);
                    }
                }
                idx1 = source.IndexOf(value1);
            } else {
                source.Slice(0, idx2).CopyTo(destSpan);
                destSpan = destSpan.Slice(idx2);
                source = source.Slice(idx2 + value2.Length);
                if (idx1 != -1) {
                    idx1 -= idx2 + value2.Length;
                    if (idx1 < 0) {
                        idx1 = source.IndexOf(value1);
                    }
                }
                idx2 = source.IndexOf(value2);
            }
        }
        source.CopyTo(destSpan);
        destSpan = destSpan.Slice(source.Length);
        if (destSpan.Length == 0) {
            return s;
        }
        var destLength = dest.Length - destSpan.Length;
        var result = string.Create(destLength, dest, (chars, state) => {
            state.AsSpan().Slice(0, destLength).CopyTo(chars);
        });
        return result;
    }
}

class Day05 : AoCDay {
    public override object Part1(PuzzleInput input) {
        var text = input.AsStringRange().ToString();

        int l = 0;
        do {
            l = text.Length;
            for (var c = 'a'; c <= 'z'; ++c) {
                var cl = (char)(c ^ 0x20);
                var s1 = $"{c}{cl}";
                var s2 = $"{cl}{c}";
                text = text.Replace(s1, "", StringComparison.Ordinal);
                text = text.Replace(s2, "", StringComparison.Ordinal);
            }
        } while (text.Length != l);
        return text.Length;
    }

    public override object Part2(PuzzleInput input) {
        var text = input.AsStringRange().ToString();
        int min = int.MaxValue;
        for (var e = 'a'; e <= 'z'; ++e) {
            var input2 = text.Replace($"{e}", "", StringComparison.OrdinalIgnoreCase);
            int l;
            do {
                l = input2.Length;
                for (var c = 'a'; c <= 'z'; ++c) {
                    var cl = (char)(c ^ 0x20);
                    var s1 = $"{c}{cl}";
                    var s2 = $"{cl}{c}";
                    input2 = input2.Remove(s1, s2);
                    input2 = input2.Replace(s1, "", StringComparison.Ordinal);
                    input2 = input2.Replace(s2, "", StringComparison.Ordinal);
                }
            } while (input2.Length != l);
            min = Math.Min(min, input2.Length);
        }
        return min;
    }
}
