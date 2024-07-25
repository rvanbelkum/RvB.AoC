namespace RvB.AoC2019;

public class Day05 : AoCDay {
    class IntcodeInterpreter {
        enum ParamMode {
            Positional,
            Immediate
        }

        enum Opcode {
            Add = 1,
            Multiply,
            ReadInput,
            WriteOutput,
            JumpIfTrue,
            JumpIfFalse,
            LessThan,
            Equals,
            Halt = 99
        }

        const int MAXPARAMS = 3;

        public readonly int[] Intcode;
        private int _currentAddress;
        private readonly Func<int>? _input;
        private readonly Action<int>? _output;

        public IntcodeInterpreter(int[] intcode, int startAddress, Func<int>? input = null, Action<int>? output = null) {
            Intcode = (int[])intcode.Clone();
            _currentAddress = startAddress;
            _input = input;
            _output = output;
        }

        public void Execute() {
            while (true) {
                var (q, opcode) = Math.DivRem(Intcode[_currentAddress], 100);
                var paramModes = new ParamMode[MAXPARAMS];
                int i = 0;
                while (i < paramModes.Length && q > 0) {
                    (q, var r) = Math.DivRem(q, 10);
                    paramModes[i++] = (ParamMode)(r % 2);
                }
                switch ((Opcode)opcode) {
                    case Opcode.Add: {
                        Intcode[Intcode[_currentAddress + 3]] = GetParamValue(1) + GetParamValue(2);
                        _currentAddress += 4;
                        break;
                    }
                    case Opcode.Multiply: {
                        Intcode[Intcode[_currentAddress + 3]] = GetParamValue(1) * GetParamValue(2);
                        _currentAddress += 4;
                        break;
                    }
                    case Opcode.ReadInput: {
                        Intcode[Intcode[_currentAddress + 1]] = _input();
                        _currentAddress += 2;
                        break;
                    }
                    case Opcode.WriteOutput: {
                        _output(GetParamValue(1));
                        _currentAddress += 2;
                        break;
                    }
                    case Opcode.JumpIfTrue: {
                        if (GetParamValue(1) != 0) {
                            _currentAddress = GetParamValue(2);
                        } else {
                            _currentAddress += 3;
                        }
                        break;
                    }
                    case Opcode.JumpIfFalse: {
                        if (GetParamValue(1) == 0) {
                            _currentAddress = GetParamValue(2);
                        } else {
                            _currentAddress += 3;
                        }
                        break;
                    }
                    case Opcode.LessThan: {
                        if (GetParamValue(1) < GetParamValue(2)) {
                            Intcode[Intcode[_currentAddress + 3]] = 1;
                        } else {
                            Intcode[Intcode[_currentAddress + 3]] = 0;
                        }
                        _currentAddress += 4;
                        break;
                    }
                    case Opcode.Equals: {
                        if (GetParamValue(1) == GetParamValue(2)) {
                            Intcode[Intcode[_currentAddress + 3]] = 1;
                        } else {
                            Intcode[Intcode[_currentAddress + 3]] = 0;
                        }
                        _currentAddress += 4;
                        break;
                    }
                    case Opcode.Halt:
                        return;
                    default:
                        throw new Exception();
                }
                int GetParamValue(int index) {
                    ParamMode mode = paramModes[index - 1];
                    if (mode == ParamMode.Positional)
                        return Intcode[Intcode[_currentAddress + index]];
                    return Intcode[_currentAddress + index];
                }
            }
        }
    }

    public override object? Part1(PuzzleInput input) {
        int result = 0;
        var code = input.AsSpan().Split(",").ToNumberArray<int>();
        IntcodeInterpreter comp = new(code, 0, () => 1, Diagnostics);
        comp.Execute();

        return result;

        void Diagnostics(int diagnosticscode) {
            if (diagnosticscode != 0)
                result = diagnosticscode;
        }
    }

    public override object? Part2(PuzzleInput input) {
        int result = 0;
        var code = input.AsSpan().Split(",").ToNumberArray<int>();
        IntcodeInterpreter comp = new(code, 0, () => 5, Diagnostics);
        comp.Execute();

        return result;

        void Diagnostics(int diagnosticscode) {
            if (diagnosticscode != 0)
                result = diagnosticscode;
        }
    }
}
