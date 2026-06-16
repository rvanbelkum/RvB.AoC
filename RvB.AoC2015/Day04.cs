using RvB.Encryption;

namespace RvB.AoC2015;

public class Day04 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var key = input.AsStringRange();
        var index = 1;
        while (true) {
            var hash = FastMD5.HashData(System.Text.Encoding.UTF8.GetBytes($"{key}{index}"));
            if (hash[0] == 0 && hash[1] == 0 && hash[2] < 16) {
                break;
            }
            index += 1;
        }
        return index;
    }

    public override object? Part2(PuzzleInput input) {
        var key = input.AsStringRange();
        var index = 1;
        while (true) {
            var hash = FastMD5.HashData(System.Text.Encoding.UTF8.GetBytes($"{key}{index}"));
            if (hash[0] == 0 && hash[1] == 0 && hash[2] == 0) {
                break;
            }
            index += 1;
        }
        return index;
    }
}
