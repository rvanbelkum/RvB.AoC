namespace RvB.AoC2025;

public class Day01 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var dial = 50;
        var zeroCount = 0;
        foreach (var item in input.GetLines()) {
            var amount = int.Parse(item[1..]);
            if (item[0] == 'R') {
                dial = (dial + amount) % 100;
            } else {
                dial = (dial - amount) % 100;
                if (dial < 0) {
                    dial += 100;
                }
            }
            if (dial == 0) {
                zeroCount += 1;
            }
        }
        return zeroCount;
    }

    public override object? Part2(PuzzleInput input) {
        var dial = 50;
        var zeroCount = 0;
        foreach (var item in input.GetLines()) {
            var amount = int.Parse(item[1..]);
            var (q, r) = int.DivRem(amount, 100);
            zeroCount += q;
            if (item[0] == 'R') {
                dial += r;
                if (dial > 99) {
                    dial -= 100;
                    zeroCount += 1;
                } else if (dial == 0) {
                    zeroCount += 1;
                }
            } else {
                var newDial = dial - r;
                if (newDial < 0) {
                    newDial += 100;
                    if (dial != 0)
                        zeroCount += 1;
                } else if (newDial == 0) {
                    zeroCount += 1;
                }
                dial = newDial;
            }
        }
        return zeroCount;
    }
}
