namespace RvB.AoC2025;

public class Day06 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var lines = input.GetLines().ToArray();
        var operations = lines[^1].Split(' ', SpanSplitOptions.RemoveEmptyEntries).ToArray();
        var results = lines[0].Split(' ', SpanSplitOptions.RemoveEmptyEntries).Select(s => long.Parse(s)).ToArray();
        for (var l = 1; l < lines.Length - 1; l += 1) {
            var numbers = lines[l].Split(' ', SpanSplitOptions.RemoveEmptyEntries).Select(s => long.Parse(s)).ToArray();
            for (var j = 0; j < numbers.Length; j += 1) {
                if (operations[j] == "+") {
                    results[j] += numbers[j];
                } else {
                    results[j] *= numbers[j];
                }
            }
        }
        return results.Sum();
    }

    public override object? Part2(PuzzleInput input) {
        var lines = input.GetLines().ToArray();
        var operations = new List<(char op, int start, int end)>();
        var start = lines[^1].IndexOfAny("+*");
        while (start != -1) {
            var end = lines[^1].Slice(start + 1).IndexOfAny("+*");
            if (end == -1) {
                operations.Add((lines[^1][start], start, lines[^1].Length - 1));
            } else {
                end += start + 1;
                operations.Add((lines[^1][start], start, end - 2));
            }
            start = end;
        }
        var results = new long[operations.Count];
        for (var i = operations.Count - 1; i >= 0; i -= 1) {
            var op = operations[i];
            long? result = null;
            for (var p = op.end; p >= op.start; p -= 1) {
                var value = 0L;
                for (var l = 0; l < lines.Length - 1; l += 1) {
                    if (char.IsDigit(lines[l][p])) {
                        value = 10 * value + lines[l][p] - '0';
                    }
                }
                if (result is null) {
                    result = value;
                } else if (op.op == '+') {
                    result += value;
                } else {
                    result *= value;
                }
            }
            results[i] = result!.Value;
        }
        return results.Sum();
    }
}
