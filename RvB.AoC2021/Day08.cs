namespace RvB.AoC2021;

public class Day08 : AoCDay {
    public override object Part1(PuzzleInput input) {
        long result = 0;
        var uniqueLengths = new int[] { 2, 3, 4, 7 };

        foreach (var line in input.GetLinesAsSpans()) {
            _ = line.SplitSpan(" | ").TryTake(out var _, out var linePart);
            result += linePart.SplitSpan(' ').Select(l => l).Count(p => uniqueLengths.Contains(p.Length));
        }
        return result;
    }

    /*
         aaaa    0000
        b    c  1    2
        b    c  1    2
         dddd    3333
        e    f  4    5
        e    f  4    5
         gggg    6666
    */
    public override object Part2(PuzzleInput input) {
        long result = 0;
        var uniqueLengths = new int[] { 2, 3, 4, 7 };

        foreach (var line in input.GetLinesAsSpans()) {
            var (signalsPart, numbersPart) = line.SplitSpan(" | ");

            var segmentCandidates = new List<char>[7];
            for (int i = 0; i < segmentCandidates.Length; i++) {
                segmentCandidates[i] = ['a', 'b', 'c', 'd', 'e', 'f', 'g'];
            }
            var signals = signalsPart.SplitSpan(' ').Select(s => s.ToString());
            foreach (var s in signals) {
                switch (s.Length) {
                    case 2:
                        segmentCandidates[2].RemoveAll(c => !s.Contains(c));
                        segmentCandidates[5].RemoveAll(c => !s.Contains(c));
                        break;
                    case 3:
                        segmentCandidates[0].RemoveAll(c => !s.Contains(c));
                        segmentCandidates[2].RemoveAll(c => !s.Contains(c));
                        segmentCandidates[5].RemoveAll(c => !s.Contains(c));
                        break;
                    case 4:
                        segmentCandidates[1].RemoveAll(c => !s.Contains(c));
                        segmentCandidates[2].RemoveAll(c => !s.Contains(c));
                        segmentCandidates[3].RemoveAll(c => !s.Contains(c));
                        segmentCandidates[5].RemoveAll(c => !s.Contains(c));
                        break;
                }
            }
            var twos = segmentCandidates.Where(sc => sc.Count == 2).ToArray();
            while (twos.Length >= 2) {
                bool changed = false;
                for (int i = 0; i < twos.Length; i++) {
                    for (int j = i + 1; j < twos.Length; j++) {
                        if (twos[i].Intersect(twos[j]).Count() == 2) {
                            for (int sc = 0; sc < segmentCandidates.Length; sc++) {
                                if (segmentCandidates[sc] != twos[i] && segmentCandidates[sc] != twos[j]) {
                                    int l = segmentCandidates[sc].Count;
                                    segmentCandidates[sc].RemoveAll(c => twos[i].Contains(c));
                                    if (l != segmentCandidates[sc].Count)
                                        changed = true;
                                }
                            }
                        }
                    }
                }
                if (!changed)
                    break;
                twos = segmentCandidates.Where(sc => sc.Count == 2).ToArray();
            }
            var fives = signals.Where(s => s.Length == 5).ToArray();
            // 2 and 5 only pair that has 3 overlapping segments: the other one must be 3
            string three;
            if (fives[0].Intersect(fives[1]).Count() == 3) {
                three = fives[2];
            } else if (fives[0].Intersect(fives[2]).Count() == 3) {
                three = fives[1];
            } else { //if (fives[1].Intersect(fives[2]).Count() == 3) {
                three = fives[0];
            }
            // 3 = segments 02356
            foreach (var s in new int[] { 0, 2, 3, 5, 6 }) {
                segmentCandidates[s].RemoveAll(c => !three.Contains(c));
            }
            // Only 0 and 6 appears in all inputs of length 5 and 6. We know zero already so we can find segment 6
            var sixes = signals.Where(s => s.Length == 6).ToArray();
            var intersection5 = fives[0].Intersect(fives[1]).Intersect(fives[2]);
            var intersection6 = sixes[0].Intersect(sixes[1]).Intersect(sixes[2]);
            var intersection56 = intersection5.Intersect(intersection6);
            intersection56 = intersection56.Where(c => !segmentCandidates[0].Contains(c));
            segmentCandidates[6].RemoveAll(c => !intersection56.Contains(c));

            foreach (var sc in segmentCandidates.Where(sc => sc.Count == 1)) {
                for (int i = 0; i < segmentCandidates.Length; i++) {
                    if (segmentCandidates[i].Count == 1)
                        continue;
                    segmentCandidates[i].RemoveAll(c => sc.Contains(c));
                }
            }

            // All 3 inputs of length 6 contain 2 twos and 3 fives
            var i0 = sixes.Sum(c => c.Contains(segmentCandidates[2][0]) ? 1 : 0);
            if (i0 == 2) {
                segmentCandidates[2].RemoveAt(1);
                segmentCandidates[5].Remove(segmentCandidates[2][0]);
            } else {
                segmentCandidates[5].Remove(segmentCandidates[2][1]);
                segmentCandidates[2].RemoveAt(0);
            }
            var sums = segmentCandidates.Sum(c => c.Count);

            var digits = new List<string>() {
                MakeDigit([0, 1, 2, 4, 5, 6], segmentCandidates),
                MakeDigit([2, 5], segmentCandidates),
                MakeDigit([0, 2, 3, 4, 6], segmentCandidates),
                MakeDigit([0, 2, 3, 5, 6], segmentCandidates),
                MakeDigit([1, 2, 3, 5], segmentCandidates),
                MakeDigit([0, 1, 3, 5, 6], segmentCandidates),
                MakeDigit([0, 1, 3, 4, 5, 6], segmentCandidates),
                MakeDigit([0, 2, 5], segmentCandidates),
                MakeDigit([0, 1, 2, 3, 4, 5, 6], segmentCandidates),
                MakeDigit([0, 1, 2, 3, 5, 6], segmentCandidates)
            };

            var sum = 0;
            foreach (var n in numbersPart.SplitSpan(' ')) {
                var ns = string.Concat(n.ToString().OrderBy(c => c));
                int i = digits.IndexOf(ns);
                sum = 10 * sum + i;
            }
            result += sum;
        }
        return result;
    }

    static string MakeDigit(int[] segments, List<char>[] segmentCandidates) {
        string d0 = "";
        foreach (var sg in segments)
            d0 += segmentCandidates[sg][0];
        return string.Concat(d0.OrderBy(c => c));
    }
}