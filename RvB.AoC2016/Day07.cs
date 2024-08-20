namespace RvB.AoC2016;

public class Day07 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var count = 0;
        foreach (var item in input.GetLinesAsSpans()) {
            bool supportsTLS = false;
            var address = item;
            while (address.Length > 0) {
                var start = address.IndexOf('[');
                if (start != -1) {
                    var end = address.IndexOf(']');
                    if (HasABBA(address.Slice(start + 1, end - start - 1))) {
                        supportsTLS = false;
                        break;
                    }
                    supportsTLS |= HasABBA(address.Slice(0, start));
                    address = address.Slice(end + 1);
                } else {
                    supportsTLS |= HasABBA(address);
                    break;
                }
            }
            if (supportsTLS) {
                count += 1;
            }
        }
        return count;

        bool HasABBA(ReadOnlySpan<char> chars) {
            for (var i = 0; i < chars.Length - 3; i++) {
                if (chars[i] == chars[i + 3] && chars[i + 1] == chars[i + 2] && chars[i] != chars[i + 1]) {
                    return true;
                }
            }
            return false;
        }
    }

    public override object? Part2(PuzzleInput input) {
        var count = 0;
        foreach (var item in input.GetLinesAsSpans()) {
            var address = item;
            List<string> supernets = [];
            List<string> hypernets = [];
            while (address.Length > 0) {
                var start = address.IndexOf('[');
                if (start != -1) {
                    var end = address.IndexOf(']');
                    hypernets.Add(address.Slice(start + 1, end - start - 1).ToString());
                    supernets.Add(address.Slice(0, start).ToString());
                    address = address.Slice(end + 1);
                } else {
                    supernets.Add(address.ToString());
                    break;
                }
            }
            if (SupportsSSL())
                count += 1;

            bool SupportsSSL() {
                foreach (var supernet in supernets) {
                    for (var i = 0; i < supernet.Length - 2; i++) {
                        if (supernet[i] == supernet[i + 2] && supernet[i] != supernet[i + 1]) {
                            var bab = $"{supernet[i + 1]}{supernet[i]}{supernet[i + 1]}";
                            foreach (var hypernet in hypernets) {
                                if (hypernet.Contains(bab)) {
                                    return true;
                                }
                            }
                        }
                    }
                }
                return false;
            }
        }
        return count;
    }
}
