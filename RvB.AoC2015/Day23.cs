namespace RvB.AoC2015;

public class Day23 : AoCDay {
    private static void Run(List<string[]> program, Dictionary<char, long> registers) {
        var line = 0;
        while ((uint)line < (uint)program.Count) {
            var parts = program[line];
            switch (parts[0]) {
                case "hlf":
                    SetValue(parts[1], GetValue(parts[1]) / 2);
                    break;
                case "tpl":
                    SetValue(parts[1], 3 * GetValue(parts[1]));
                    break;
                case "inc":
                    SetValue(parts[1], GetValue(parts[1]) + 1);
                    break;
                case "jmp":
                    line += (int)GetValue(parts[1]) - 1;
                    break;
                case "jie":
                    if (GetValue(parts[1][..^1]) % 2 == 0) {
                        line += (int)GetValue(parts[2]) - 1;
                    }
                    break;
                case "jio":
                    if (GetValue(parts[1][..^1]) == 1) {
                        line += (int)GetValue(parts[2]) - 1;
                    }
                    break;
                default:
                    throw new Exception();
            }
            line += 1;
        }
        long GetValue(string key) {
            if (char.IsLetter(key[0])) {
                if (registers.TryGetValue(key[0], out var value)) {
                    return value;
                }
                return 0;
            }
            return long.Parse(key);
        }
        void SetValue(string key, long value) {
            registers[key[0]] = value;
        }
    }

    public override object? Part1(PuzzleInput input) {
        Dictionary<char, long> registers = [];

        List<string[]> program = [];
        foreach (var line in input.GetLines()) {
            program.Add(line.Split(' ').Select(l => l.ToString()).ToArray());
        }
        Run(program, registers);
        return registers['b'];
    }

    public override object? Part2(PuzzleInput input) {
        Dictionary<char, long> registers = [];

        List<string[]> program = [];
        foreach (var line in input.GetLines()) {
            program.Add(line.Split(' ').Select(l => l.ToString()).ToArray());
        }
        registers['a'] = 1;
        Run(program, registers);
        return registers['b'];
    }
}
