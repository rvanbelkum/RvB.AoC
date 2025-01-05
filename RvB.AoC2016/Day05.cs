using System.Security.Cryptography;

namespace RvB.AoC2016;

public class Day05 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var doorId = input.AsSpan();

        var result = string.Empty;
        var index = 0;
        while (result.Length < 8) {
            var hash = MD5.HashData(System.Text.Encoding.UTF8.GetBytes($"{doorId}{index++}"));
            if (hash[0] == 0 && hash[1] == 0 && hash[2] < 16) {
                if (hash[2] >= 10) {
                    result += (char)(hash[2] - 10 + 'a');
                } else {
                    result += (char)(hash[2] + '0');
                }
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
            var hash = MD5.HashData(System.Text.Encoding.UTF8.GetBytes($"{doorId}{index++}"));
            if (hash[0] == 0 && hash[1] == 0 && hash[2] < 8) {
                if (result[hash[2]] != '\0')
                    continue;
                var c = hash[3] >> 4;
                if (c >= 10) {
                    result[hash[2]] = (char)(c - 10 + 'a');
                } else {
                    result[hash[2]] = (char)(c + '0');
                }
                found += 1;
            }
        }
        return string.Join("", result);
    }
}
