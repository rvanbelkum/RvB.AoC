namespace RvB.AoC2023;

public class Day04 : AoCDay {
    public override object Part1(PuzzleInput input) {
        long result = 0;

        foreach (var card in input.GetLinesAsSpans()) {
            var (_, ranges) = card.SplitSpan(": ");
            var (numberRange0, numberRange1) = ranges.SplitSpan(" | ");

            HashSet<int> wins = [];
            foreach (var range in numberRange0.SplitSpan(" ", SpanSplitOptions.RemoveEmptyEntries)) {
                wins.Add(int.Parse(range));
            }
            int count = 0;
            foreach (var range in numberRange1.SplitSpan(" ", SpanSplitOptions.RemoveEmptyEntries)) {
                var number = int.Parse(range);
                if (wins.Contains(number))
                    count += 1;
            }
            if (count > 0) {
                var point = 1 << count - 1;
                result += point;
            }
        }

        return result;
    }

    public override object Part2(PuzzleInput input) {
        long result = 0;

        var copies = new Dictionary<int, int>();
        var cardNr = 1;
        foreach (var card in input.GetLinesAsSpans()) {
            result += 1;
            if (copies.TryGetValue(cardNr, out var copyCount)) {
                result += copyCount;
                copies.Remove(cardNr);
            } else {
                copyCount = 0;
            }

            var (_, ranges) = card.SplitSpan(": ");
            var (numberRange0, numberRange1) = ranges.SplitSpan(" | ");

            HashSet<int> wins = [];
            foreach (var range in numberRange0.SplitSpan(" ", SpanSplitOptions.RemoveEmptyEntries)) {
                wins.Add(int.Parse(range));
            }
            int count = 0;
            foreach (var range in numberRange1.SplitSpan(" ", SpanSplitOptions.RemoveEmptyEntries)) {
                var number = int.Parse(range);
                if (wins.Contains(number))
                    count += 1;
            }
            while (count > 0) {
                copies.AddOrUpdate(cardNr + count, 1 + copyCount);
                count -= 1;
            }
            cardNr += 1;
        }

        return result;
    }
}
