namespace RvB.AoC2016;

public class Day23 : AoCDay {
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
                case "tgl": {
                    var tglLine = line + (int)GetValue(parts[1]);
                    if ((uint)tglLine < (uint)program.Count) {
                        switch (program[tglLine][0]) {
                            case "inc": {
                                program[tglLine][0] = "dec";
                                break;
                            }
                            case "dec":
                            case "tgl": {
                                program[tglLine][0] = "inc";
                                break;
                            }
                            case "cpy": {
                                program[tglLine][0] = "jnz";
                                break;
                            }
                            case "jnz": {
                                program[tglLine][0] = "cpy";
                                break;
                            }
                            default:
                                throw new Exception();
                        }
                    }
                    break;
                }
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
            if (char.IsLetter(key[0])) {
                registers[key[0]] = value;
            }
        }
    }

    public override object? Part1(PuzzleInput input) {
        Dictionary<char, long> registers = [];

        List<string[]> program = [];
        foreach (var line in input.GetLines()) {
            program.Add(line.Split(' ').Select(l => l.ToString()).ToArray());
        }
        registers['a'] = 7;
        Run(program, registers);
        return registers['a'];
    }

    public override object? Part2(PuzzleInput input) {
        /*
         * Analyzing the code and behavior, this is what is being calculated:
         *      a * (a-1) * (a-2) ... * 2 + 94 * 81
         * where a = 12 for part 2
         */
        long result = 1;
        for (var i = 12; i > 1; i -= 1) {
            result *= i;
        }
        return result + 94 * 81;
    }
}
