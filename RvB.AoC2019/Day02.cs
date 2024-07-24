namespace RvB.AoC2019;

public class Day02 : AoCDay {
    class IntcodeInterpreter {
        public readonly int[] Intcode;
        int _currentAddress;

        public IntcodeInterpreter(int[] intcode, int startAddress) {
            Intcode = (int[])intcode.Clone();
            _currentAddress = startAddress;
        }

        public void Execute() {
            while (Intcode[_currentAddress] != 99) {
                switch (Intcode[_currentAddress]) {
                    case 1: {
                        Intcode[Intcode[_currentAddress + 3]] = Intcode[Intcode[_currentAddress + 1]] + Intcode[Intcode[_currentAddress + 2]];
                        _currentAddress += 4;
                    }
                    break;
                    case 2: {
                        Intcode[Intcode[_currentAddress + 3]] = Intcode[Intcode[_currentAddress + 1]] * Intcode[Intcode[_currentAddress + 2]];
                        _currentAddress += 4;
                    }
                    break;
                    case 99:
                        break;
                    default:
                        throw new Exception();
                }
            }
        }
    }

    public override object? Part1(PuzzleInput input) {
        var intcode = input.AsSpan().Split(",").ToNumberArray<int>();

        intcode[1] = 12;
        intcode[2] = 2;

        var interpreter = new IntcodeInterpreter(intcode, 0);
        interpreter.Execute();

        return interpreter.Intcode[0];
    }

    public override object? Part2(PuzzleInput input) {
        var intcode = input.AsSpan().Split(",").ToNumberArray<int>();

        var result = -1;
        for (int noun = 0; noun < 99; noun++) {
            for (int verb = 0; verb < 99; verb++) {
                intcode[1] = noun;
                intcode[2] = verb;

                var interpreter = new IntcodeInterpreter(intcode, 0);
                interpreter.Execute();
                if (interpreter.Intcode[0] == 19690720) {
                    result = noun * 100 + verb;
                    break;
                }
            }
            if (result != -1)
                break;
        }

        return result;
    }
}
