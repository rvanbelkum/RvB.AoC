namespace RvB.AoC2020;

class Day13 : AoCDay {
    public override object Part1(PuzzleInput input) {
        string[] parts = input.AsLineArray;
        int targetTime = int.Parse(parts[0]);
        int r;
        int[] busses = parts[1].Split(",").Where(x => int.TryParse(x, out r)).Select(x => int.Parse(x)).ToArray();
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
        public static long Solve(long[] n, long[] a) {
            long prod = n.Aggregate<long>((i, j) => i * j);
            long p;
            long sm = 0;
            for (int i = 0; i < n.Length; i++) {
                p = prod / n[i];
                sm += a[i] * ModularMultiplicativeInverse(p, n[i]) * p;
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
        string[] parts = input.AsLineArray;
        string[] busses = parts[1].Split(",");
        List<long> mods = new List<long>();
        List<long> rems = new List<long>();
        for (var i = 0; i < busses.Length; ++i) {
            if (long.TryParse(busses[i], out long bus)) {
                mods.Add(bus);
                long rem = bus - i;
                rems.Add(rem);
            }
        }
        long result = ChineseRemainderTheorem.Solve(mods.ToArray(), rems.ToArray());

        return result;
        // 842186186521918
    }
}

