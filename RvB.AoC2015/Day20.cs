namespace RvB.AoC2015;

public class Day20 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var number = int.Parse(input.AsStringRange());

        var range = number / 10;
        var houses = new int[range];
        for (var i = 1; i < range; i++) {
            for (var j = i; j < range; j += i) {
                houses[j] += i * 10;
            }
        }
        var n = houses.Select((n, i) => new { n, i }).First(k => k.n >= number).i;
        return n;
    }

    public override object? Part2(PuzzleInput input) {
        var number = int.Parse(input.AsStringRange());

        var range = number / 10;
        var houses = new int[range];
        for (var i = 1; i < range; i++) {
            for (var j = i; j < 50 * i; j += i) {
                if (j >= range)
                    break;
                houses[j] += i * 11;
            }
        }
        var n = houses.Select((n, i) => new { n, i }).First(k => k.n >= number).i;
        return n;
    }
}
