namespace RvB.AoC2022;

public class Day11 : AoCDay {
    public class Monkey {
        public List<long> Items = [];
        public Func<long, long>? NewValue;
        public int Divisor;
        public int Divisable;
        public int NotDivisable;
        public long Inspected = 0;
        public int DestMonkey(long i) {
            if (i % Divisor == 0)
                return Divisable;
            else
                return NotDivisable;
        }
    }

    static List<Monkey> MakeMonkeys(PuzzleInput input) {
        var monkeys = new List<Monkey>();
        foreach (var monkeyInfo in input.AsSections()) {
            var monkey = new Monkey();
            var aspects = monkeyInfo.GetLines().Skip(1);
            aspects.TryTake(out var starting);
            foreach (var item in starting.Slice("  Starting items: ".Length).SplitSpan(',')) {
                monkey.Items.Add(int.Parse(item.Trim()));
            }
            aspects.TryTake(out var operation);
            var (op, source) = operation.Slice("  Operation: new = old ".Length).SplitSpan(' ');
            if (op[0] == '*') {
                if (source.SequenceEqual("old")) {
                    monkey.NewValue = c => c * c;
                } else {
                    var value = int.Parse(source);
                    monkey.NewValue = c => c * value;
                }
            } else if (op[0] == '+') {
                if (source.SequenceEqual("old")) {
                    monkey.NewValue = c => c + c;
                } else {
                    var value = int.Parse(source);
                    monkey.NewValue = c => c + value;
                }
            }
            aspects.TryTake(out var divisor, out var divisable, out var notDivisable);
            monkey.Divisor = int.Parse(divisor.Slice("  Test: divisible by ".Length));
            monkey.Divisable = int.Parse(divisable.Slice("    If true: throw to monkey ".Length));
            monkey.NotDivisable = int.Parse(notDivisable.Slice("    If false: throw to monkey ".Length));

            monkeys.Add(monkey);
        }
        return monkeys;
    }

    public override object Part1(PuzzleInput input) {
        long result = 0;

        var monkeys = MakeMonkeys(input);
        for (var round = 0; round < 20; round++) {
            for (int m = 0; m < monkeys.Count; m++) {
                var monkey = monkeys[m];
                foreach (var item in monkey.Items) {
                    var v = monkey.NewValue!(item);
                    v /= 3;
                    var newMonkey = monkey.DestMonkey(v);
                    monkeys[newMonkey].Items.Add(v);
                }
                monkey.Inspected += monkey.Items.Count;
                monkey.Items.Clear();
            }
        }

        var activeMonkeys = monkeys.OrderByDescending(m => m.Inspected).Take(2).ToArray();
        result = activeMonkeys[0].Inspected * activeMonkeys[1].Inspected;
        return result;
    }
    private static int GCD(int a, int b) {
        while (a != 0 && b != 0) {
            if (a > b)
                a %= b;
            else
                b %= a;
        }
        return a | b;
    }

    public override object Part2(PuzzleInput input) {
        long result = 0;

        var monkeys = MakeMonkeys(input);

        int gcd = monkeys[0].Divisor;
        int lcm = gcd;
        for (int i = 1; i < monkeys.Count; i++) {
            lcm *= monkeys[i].Divisor;
            gcd = GCD(gcd, monkeys[i].Divisor);
        }
        lcm /= gcd;

        for (var round = 0; round < 10_000; round++) {
            for (int m = 0; m < monkeys.Count; m++) {
                var monkey = monkeys[m];
                foreach (var item in monkey.Items) {
                    var v = monkey.NewValue!(item);
                    v %= lcm;
                    var newMonkey = monkey.DestMonkey(v);
                    monkeys[newMonkey].Items.Add(v);
                }
                monkey.Inspected += monkey.Items.Count;
                monkey.Items.Clear();
            }
        }
        var activeMonkeys = monkeys.OrderByDescending(m => m.Inspected).Take(2).ToArray();
        result = activeMonkeys[0].Inspected * activeMonkeys[1].Inspected;

        return result;
    }
}
