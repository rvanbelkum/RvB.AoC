using RvB.Encryption;

namespace RvB.AoC2016;

public class Day05 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var doorId = input.AsSpan();

        var result = string.Empty;
        var index = 0;
        while (result.Length < 8) {
            var hash = FastMD5.HashData($"{doorId}{index++}");
            if (hash[0] == 0 && hash[1] == 0 && hash[2] < 16) {
                result += FastMD5.HexChar[hash[2]];
            }
        }
        return result;
    }

    public override object? Part2(PuzzleInput input) {
        var doorId = input.AsSpan();

        var result = new char[8];
        var index = 0;
        int found = 0;
        while (found < 8) {
            var hash = FastMD5.HashData($"{doorId}{index++}");
            if (hash[0] == 0 && hash[1] == 0 && hash[2] < 8) {
                if (result[hash[2]] != '\0')
                    continue;
                result[hash[2]] = FastMD5.HexChar[hash[3] >> 4];
                found += 1;
            }
        }
        return string.Join("", result);
    }
}
