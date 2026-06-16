namespace RvB.AoC2017;

public class Day23 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        Dictionary<char, long> registers = [];
        List<string[]> program = [];
        foreach (var stmt in input.GetLines()) {
            program.Add(stmt.Split(' ').Select(l => l.ToString()).ToArray());
        }
        int line = 0;
        bool finished = false;
        var result = 0;
        while (!finished && (uint)line < (uint)program.Count) {
            var parts = program[line];
            switch (parts[0]) {
                case "set":
                    SetValue(parts[1], GetValue(parts[2]));
                    break;
                case "sub":
                    SetValue(parts[1], GetValue(parts[1]) - GetValue(parts[2]));
                    break;
                case "mul":
                    SetValue(parts[1], GetValue(parts[1]) * GetValue(parts[2]));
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
        return result;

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

    public override object? Part2(PuzzleInput input) {
        Dictionary<char, long> registers = [];
        registers['b'] = registers['c'] = 93;
        registers['b'] = registers['b'] * 100 + 100000;
        registers['c'] = registers['b'] + 17000;
        registers['h'] = 0;
        do {
            registers['f'] = 1;
            registers['d'] = 2;
            for (var d = registers['d']; d * d < registers['b']; ++d) {
                if (registers['b'] % d == 0) {
                    registers['f'] = 0;
                    break;
                }
            }
            if (registers['f'] == 0)
                registers['h']++;
            registers['g'] = registers['b'] - registers['c'];
            registers['b'] += 17;
        } while (registers['g'] != 0);

        return registers['h'];
    }
}
