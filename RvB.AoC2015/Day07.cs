namespace RvB.AoC2015;

public class Day07 : AoCDay {
    private static ushort Solve(string target, Dictionary<string, string> operations, Dictionary<string, ushort> calculated) {
        if (calculated.TryGetValue(target, out var result)) {
            return result;
        }
        var oper = operations[target];
        var parts = oper.Split(' ');
        if (parts.Length == 1) {
            result = GetValue(parts[0]);
        } else if (parts.Length == 2) {
            // NOT
            return (ushort)(~Solve(parts[1], operations, calculated) & 0xFFFF);
        } else {
            var p1 = GetValue(parts[0]);
            var p2 = GetValue(parts[2]);
            result = parts[1] switch {
                "AND" => (ushort)(p1 & p2),
                "OR" => (ushort)(p1 | p2),
                "LSHIFT" => (ushort)((p1 << p2) & 0xFFFF),
                "RSHIFT" => (ushort)((p1 >> p2) & 0xFFFF),
                _ => throw new NotImplementedException(),
            };
        }
        calculated[target] = result;
        return result;

        ushort GetValue(string src) {
            if (char.IsDigit(src[0]))
                return ushort.Parse(src);
            else
                return Solve(src, operations, calculated);
        }
    }

    public override object? Part1(PuzzleInput input) {
        Dictionary<string, string> operations = [];
        foreach (var line in input.GetLinesAsSpans()) {
            var (oper, target) = line.SplitSpan(" -> ");
            operations.Add(target.ToString(), oper.ToString());
        }
        return Solve("a", operations, []);
    }

    public override object? Part2(PuzzleInput input) {
        Dictionary<string, string> operations = [];
        foreach (var line in input.GetLinesAsSpans()) {
            var (oper, target) = line.SplitSpan(" -> ");
            operations.Add(target.ToString(), oper.ToString());
        }
        var b = Solve("a", operations, []);
        operations["b"] = b.ToString(); 
        return Solve("a", operations, []);
    }
}
