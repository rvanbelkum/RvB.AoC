using Microsoft.Win32;

namespace RvB.AoC2017;

public class Day18 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var lastSound = 0L;
        Dictionary<char, long> registers = [];
        var program = input.AsLineArray;
        long line = 0;
        bool finished = false;
        while (!finished && (uint)line < (uint)program.Length) {
            var parts = program[line].Split(' ');
            switch (parts[0]) {
                case "snd":
                    lastSound = GetValue(parts[1]);
                    break;
                case "set":
                    SetValue(parts[1], GetValue(parts[2]));
                    break;
                case "add":
                    SetValue(parts[1], GetValue(parts[1]) + GetValue(parts[2]));
                    break;
                case "mul":
                    SetValue(parts[1], GetValue(parts[1]) * GetValue(parts[2]));
                    break;
                case "mod":
                    SetValue(parts[1], GetValue(parts[1]) % GetValue(parts[2]));
                    break;
                case "rcv":
                    if (GetValue(parts[1]) != 0) {
                        finished = true;
                    }
                    break;
                case "jgz":
                    if (GetValue(parts[1]) > 0) {
                        line += GetValue(parts[2]) - 1;
                    }
                    break;
                default:
                    throw new Exception();
            }
            line += 1;
        }
        return lastSound;


        long GetValue(string key) {
            if (char.IsLetter(key[0])) {
                if (registers.ContainsKey(key[0])) {
                    return registers[key[0]];
                }
                return 0;
            }
            return long.Parse(key);
        }
        void SetValue(string key, long value) {
            registers[key[0]] = value;
        }
    }

    class Program {
        public enum Result {
            Init,
            Finished,
            InputNeeded
        }
        private long _line;
        private readonly string[] _program;

        public Dictionary<char, long> _registers = [];
        public Queue<long> InputQueue = [];
        public Queue<long> OutputQueue = [];
        public int SendCount = 0;

        public Program(string[] program, long id) {
            _line = 0;
            _program = program;
            _registers['p'] = id;
        }

        public Result Execute() {
            while ((uint)_line < (uint)_program.Length) {
                var parts = _program[_line].Split(' ');
                switch (parts[0]) {
                    case "snd":
                        OutputQueue.Enqueue(GetValue(parts[1]));
                        SendCount += 1;
                        break;
                    case "set":
                        SetValue(parts[1], GetValue(parts[2]));
                        break;
                    case "add":
                        SetValue(parts[1], GetValue(parts[1]) + GetValue(parts[2]));
                        break;
                    case "mul":
                        SetValue(parts[1], GetValue(parts[1]) * GetValue(parts[2]));
                        break;
                    case "mod":
                        SetValue(parts[1], GetValue(parts[1]) % GetValue(parts[2]));
                        break;
                    case "rcv":
                        if (!InputQueue.TryDequeue(out var input)) {
                            return Result.InputNeeded;
                        }
                        SetValue(parts[1], input);
                        break;
                    case "jgz":
                        if (GetValue(parts[1]) > 0) {
                            _line += GetValue(parts[2]) - 1;
                        }
                        break;
                    default:
                        throw new Exception();
                }
                _line += 1;
            }
            return Result.Finished;

            long GetValue(string key) {
                if (char.IsLetter(key[0])) {
                    if (_registers.ContainsKey(key[0])) {
                        return _registers[key[0]];
                    }
                    return 0;
                }
                return long.Parse(key);
            }
            void SetValue(string key, long value) {
                _registers[key[0]] = value;
            }
        }
    }

    public override object? Part2(PuzzleInput input) {
        var p0 = input.AsLineArray;
        var program0 = new Program(p0, 0);
        var p1 = input.AsLineArray;
        var program1 = new Program(p1, 1);

        program0.OutputQueue = program1.InputQueue;
        program1.OutputQueue = program0.InputQueue;
        Program.Result r0 = program0.Execute();
        Program.Result r1 = program1.Execute();
        while (r0 != Program.Result.Finished || r1 != Program.Result.Finished) {
            if (r0 == Program.Result.InputNeeded && program0.InputQueue.Count > 0) {
                r0 = program0.Execute();
            } else {
                r0 = Program.Result.Finished;
            }
            if (r1 == Program.Result.InputNeeded && program1.InputQueue.Count > 0) {
                r1 = program1.Execute();
            } else {
                r1 = Program.Result.Finished;
            }
        }
        return program1.SendCount;
    }
}
