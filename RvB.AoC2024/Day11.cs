namespace RvB.AoC2024;

public class Day11 : AoCDay {
    private static long Rounds(Dictionary<long, long> list, int rounds) {
        Enumerable.Range(0, rounds).ForEach(i => {
            var newList = new Dictionary<long, long>();
            foreach (var (value, count) in list) {
                if (value == 0) {
                    newList.AddOrUpdate(1, count);
                } else {
                    var digits = NrOfDigits(value);
                    if (digits % 2 == 0) {
                        var split = (long)Math.Pow(10, digits / 2);
                        var (div, rem) = Math.DivRem(value, split);
                        newList.AddOrUpdate(div, count);
                        newList.AddOrUpdate(rem, count);
                    } else {
                        newList.AddOrUpdate(value * 2024, count);
                    }
                }
            }
            list = newList;
        });
        return list.Values.Sum();

        static int NrOfDigits(long n)
            => (int)Math.Floor(Math.Log10(n)) + 1;
    }

    public override object? Part1(PuzzleInput input) {
        var list = new Dictionary<long, long>();
        var enumerator = input.AsStringRange().Split(' ');
        while (enumerator.TryTake(out long n)) {
            list.AddOrUpdate(n, 1);
        }
        return Rounds(list, 25);
    }

    public override object? Part2(PuzzleInput input) {
        var list = new Dictionary<long, long>();
        var enumerator = input.AsStringRange().Split(' ');
        while (enumerator.TryTake(out long n)) {
            list.AddOrUpdate(n, 1);
        }
        return Rounds(list, 75);
    }
}
