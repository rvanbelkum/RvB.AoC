using System.Text;

namespace RvB.AoC2022;

public class Day10 : AoCDay {
    public override object Part1(PuzzleInput input) {
        long result = 0;

        int cycle = 0;
        int cyclePeriod = 0;
        int x = 1;
        foreach (var instruction in input.GetLinesAsSpans()) {
            int diff = 0;
            if (instruction.SequenceEqual("noop")) {
                cycle += 1;
            } else {
                cycle += 2;
                diff = int.Parse(instruction[5..]);
            }
            int newCyclePeriod = (cycle + 20) / 40;
            if (newCyclePeriod != cyclePeriod) {
                cyclePeriod = newCyclePeriod;
                if (cyclePeriod <= 6)
                    result += (cyclePeriod * 40 - 20) * x;
            }
            x += diff;
        }

        return result;
    }
    public override object Part2(PuzzleInput input) {
        var result = new StringBuilder();

        result.AppendLine();
        int cycle = 0;
        int spriteX = 1;
        foreach (var instruction in input.GetLinesAsSpans()) {
            int diff = 0;
            int n = 1;
            if (!instruction.SequenceEqual("noop")) {
                n = 2;
                diff = int.Parse(instruction[5..]);
            }
            for (int i = 0; i < n; ++i) {
                if (Math.Abs(cycle - spriteX) <= 1) {
                    result.Append('#');
                } else {
                    result.Append('.');
                }
                cycle = (cycle + 1) % 40;
                if (cycle == 0) {
                    result.AppendLine();
                }
            }
            spriteX += diff;
        }

        return result.ToString();
    }
}
