using System.Security.Cryptography;

namespace RvB.AoC2015;

public class Day04 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var key = input.AsSpan();
        var index = 1;
        while (true) {
            var hash = MD5.HashData(System.Text.Encoding.UTF8.GetBytes($"{key}{index}"));
            if (hash[0] == 0 && hash[1] == 0 && hash[2] < 16) {
                break;
            }
            index += 1;
        }
        return index;
    }

    public override object? Part2(PuzzleInput input) {
        var key = input.AsSpan();
        var index = 1;
        while (true) {
            var hash = MD5.HashData(System.Text.Encoding.UTF8.GetBytes($"{key}{index}"));
            if (hash[0] == 0 && hash[1] == 0 && hash[2] == 0) {
                break;
            }
            index += 1;
        }
        return index;
    }
}
