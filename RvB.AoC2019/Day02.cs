namespace RvB.AoC2019;

public class Day02 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var intcode = input.AsStringRange().Split(",").ToNumberArray<long>();

        intcode[1] = 12;
        intcode[2] = 2;

        var interpreter = new IntcodeInterpreter(intcode);
        interpreter.Execute();

        return interpreter.GetIntcode(0);
    }

    public override object? Part2(PuzzleInput input) {
        var intcode = input.AsStringRange().Split(",").ToNumberArray<long>();

        var result = -1;
        for (int noun = 0; noun < 99; noun++) {
            for (int verb = 0; verb < 99; verb++) {
                intcode[1] = noun;
                intcode[2] = verb;

                var interpreter = new IntcodeInterpreter(intcode);
                interpreter.Execute();
                if (interpreter.GetIntcode(0) == 19690720) {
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
