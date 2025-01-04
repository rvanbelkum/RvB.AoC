namespace RvB.AoC2020;

class Day13 : AoCDay {
    public override object Part1(PuzzleInput input) {
        var (time, bussesline) = input.GetLinesAsSpans();
        var targetTime = int.Parse(time);
        var busses = bussesline.SplitAnySpan([",", "x"], SpanSplitOptions.RemoveEmptyEntries).ToNumberList<int>();

        int minBus = 0;
        int minTime = int.MaxValue;
        foreach (var bus in busses) {
            int earliest;
            if (targetTime % bus == 0)
                earliest = targetTime;
            else {
                int n = targetTime / bus;
                earliest = (n + 1) * bus;
            }
            //Console.WriteLine($"Bus {bus} => {earliest}");
            if (earliest < minTime) {
                minTime = earliest;
                minBus = bus;
            }
        }
        return minBus * (minTime - targetTime);
    }

    class ChineseRemainderTheorem {
        public static long Solve(IEnumerable<(long, long)> values) {
            long prod = values.Select(i => i.Item1).Aggregate((i, j) => i * j);
            long sm = 0;
            foreach (var (n, a) in values) {
                var p = prod / n;
                sm += a * ModularMultiplicativeInverse(p, n) * p;
            }
            return sm % prod;
        }

        private static long ModularMultiplicativeInverse(long a, long mod) {
            long b = a % mod;
            for (int x = 1; x < mod; x++) {
                if ((b * x) % mod == 1) {
                    return x;
                }
            }
            return 1;
        }
    }

    public override object Part2(PuzzleInput input) {
        var (_, bussesline) = input.GetLinesAsSpans();
        List<(long, long)> busRem = [];
        int i = 0;
        foreach (var busItem in bussesline.SplitSpan(',')) {
            if (long.TryParse(busItem, out long bus)) {
                long rem = bus - i;
                busRem.Add((bus, rem));
            }
            i += 1;
        }
        return ChineseRemainderTheorem.Solve(busRem);
    }
}

