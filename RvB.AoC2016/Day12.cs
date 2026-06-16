namespace RvB.AoC2016;

public class Day12 : AoCDay {
    private static void Run(List<string[]> program, Dictionary<char, long> registers) {
        int line = 0;
        var result = 0;
        while ((uint)line < (uint)program.Count) {
            var parts = program[line];
            switch (parts[0]) {
                case "cpy":
                    SetValue(parts[2], GetValue(parts[1]));
                    break;
                case "inc":
                    SetValue(parts[1], GetValue(parts[1]) + 1);
                    break;
                case "dec":
                    SetValue(parts[1], GetValue(parts[1]) - 1);
                    result += 1;
                    break;
                case "jnz":
                    if (GetValue(parts[1]) != 0) {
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
        return registers['a'];
    }

    public override object? Part2(PuzzleInput input) {
        Dictionary<char, long> registers = [];

        List<string[]> program = [];
        foreach (var line in input.GetLines()) {
            program.Add(line.Split(' ').Select(l => l.ToString()).ToArray());
        }
        registers['c'] = 1;
        Run(program, registers);
        return registers['a'];
    }
}
