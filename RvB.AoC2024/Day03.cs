using System.Text.RegularExpressions;

namespace RvB.AoC2024;

public partial class Day03 : AoCDay {
    [GeneratedRegex(@"mul\((\d{1,3}),(\d{1,3})\)", RegexOptions.Compiled)]
    private static partial Regex MulRegEx();

    [GeneratedRegex(@"mul\((\d{1,3}),(\d{1,3})\)|do\(\)|don't\(\)", RegexOptions.Compiled)]
    private static partial Regex MulDoRegEx();

    public override object? Part1(PuzzleInput input) {
        var re = MulRegEx();
        long sum = 0;
        foreach (Match m in re.Matches(input.AsStringRange().ToString())) {
            var l = int.Parse(m.Groups[1].Value);
            var r = int.Parse(m.Groups[2].Value);
            sum += l * r;
        }
        return sum;
    }

    public override object? Part2(PuzzleInput input) {
        var re = MulDoRegEx();
        long sum = 0;
        bool enabled = true;
        foreach (Match m in re.Matches(input.AsStringRange().ToString())) {
            if (m.Captures[0].Value == "do()") {
                enabled = true;
            } else if (m.Captures[0].Value == "don't()") {
                enabled = false;
            } else if (enabled) {
                var l = int.Parse(m.Groups[1].Value);
                var r = int.Parse(m.Groups[2].Value);
                sum += l * r;
            }
        }
        return sum;
    }
}
