namespace RvB.AoC2016;

public class Day25 : AoCDay {
    private static bool Run(List<string[]> program, Dictionary<char, long> registers) {
        int line = 0;
        var result = 0;

        var lastOutput = 1;
        var seqCount = 0;

        while ((uint)line < (uint)program.Count && seqCount < 10) {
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
                            case "tgl":
                            case "out": {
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
                case "out": {
                    var v = GetValue(parts[1]);
                    if (v != 1 - lastOutput) {
                        return false;
                    }
                    lastOutput = (int)v;
                    seqCount += 1;
                    break;
                }
                default:
                    throw new Exception();
            }
            line += 1;
        }
        return seqCount >= 10;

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
        List<string[]> program = [];
        foreach (var stmt in input.GetLines()) {
            program.Add(stmt.Split(' ').Select(l => l.ToString()).ToArray());
        }

        int i = 0;
        while (true) {
            Dictionary<char, long> registers = [];
            registers['a'] = i;
            if (Run(program, registers))
                break;
            i += 1;
        }
        return i;
    }

    public override object? Part2(PuzzleInput input) {
        return null;
    }
}
