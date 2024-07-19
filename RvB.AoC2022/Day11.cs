using System.ComponentModel;

namespace RvB.AoC2022;

public class Day11 : AoCDay {
    public class Monkey {
        public List<long> Items = new();
        public Func<long, long> NewValue;
        public int Divisor;
        public int Divisable;
        public int NotDivisable;
        public long Inspected = 0;
        public long DestMonkey(long i) {
            if (i % Divisor == 0)
                return Divisable;
            else
                return NotDivisable;
        }
    }

    static Monkey[] MakeMonkeys(PuzzleInput[] monkeyInfos) {
        var monkeys = new Monkey[monkeyInfos.Length];
        int m = 0;
        foreach (var monkeyInfo in monkeyInfos) {
            var monkey = new Monkey();
            var aspects = monkeyInfo.AsLineArray;
            foreach (var item in aspects[1].Substring("  Starting items: ".Length).Split(',').Select(s => int.Parse(s.Trim()))) {
                monkey.Items.Add(item);
            }
            var calc = aspects[2].Substring("  Operation: new = ".Length).Split(' ').ToArray();
            if (calc[1] == "*") {
                if (calc[2] == "old") {
                    monkey.NewValue = c => c * c;
                } else {
                    monkey.NewValue = c => c * int.Parse(calc[2]);
                }
            } else if (calc[1] == "+") {
                if (calc[2] == "old") {
                    monkey.NewValue = c => c + c;
                } else {
                    monkey.NewValue = c => c + int.Parse(calc[2]);
                }
            }
            monkey.Divisor = int.Parse(aspects[3].Substring("  Test: divisible by ".Length));
            monkey.Divisable = int.Parse(aspects[4].Substring("    If true: throw to monkey ".Length));
            monkey.NotDivisable = int.Parse(aspects[5].Substring("    If false: throw to monkey ".Length));

            monkeys[m++] = monkey;
        }
        return monkeys;
    }

    public override object Part1(PuzzleInput input) {
        long result = 0;

        var monkeys = MakeMonkeys(input.AsSplitEmptyLines);
        for (var round = 0; round < 20; round++) {
            for (int m = 0; m < monkeys.Length; m++) {
                var monkey = monkeys[m];
                foreach (var item in monkey.Items) {
                    var v = monkey.NewValue(item);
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

        var monkeys = MakeMonkeys(input.AsSplitEmptyLines);

        int gcd = monkeys[0].Divisor;
        int lcm = gcd;
        for (int i = 1; i < monkeys.Length; i++) {
            lcm *= monkeys[i].Divisor;
            gcd = GCD(gcd, monkeys[i].Divisor);
        }
        lcm /= gcd;

        for (var round = 0; round < 10_000; round++) {
            for (int m = 0; m < monkeys.Length; m++) {
                var monkey = monkeys[m];
                foreach (var item in monkey.Items) {
                    var v = monkey.NewValue(item);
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
