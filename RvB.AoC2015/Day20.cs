namespace RvB.AoC2015;

public class Day20 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var number = int.Parse(input.AsStringRange());

        var result = 0;
        //// Simple solution below. But it didn't meet my (arbitrary) requirement of < 100ms
        //var range = number / 10;
        //var houses = new int[range];
        //for (var i = 1; i < range; i++) {
        //    for (var j = i; j < range; j += i) {
        //        houses[j] += i * 10;
        //    }
        //    if (houses[i] > number) {
        //        result = i;
        //        break;
        //    }
        //}

        // Speed optimized solution: process houses in 10% increments, hoping to find a solution well before the last one.
        // This happens to be about 4 times faster
        var range = number / 10;
        var subRange = range / 10;
        var houses = new int[subRange];
        var indices = Enumerable.Range(0, range).ToArray();
        var block = 0;
        while (true) {
            for (var i = 1; i < range; i++) {
                var sum = i * 10;
                var j = indices[i];
                while (j < subRange) {
                    houses[j] += sum;
                    j += i;
                }
                indices[i] = j - subRange;
            }
            var found = houses.Index().FirstOrDefault(h => h.Item > number);
            if (found.Index > 0) {
                result = found.Index + block * subRange;
                break;
            }
            block += 1;
            Array.Clear(houses);
        }
        return result;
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
        return houses.Index().First(k => k.Item >= number).Index;
    }
}
