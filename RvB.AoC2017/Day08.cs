namespace RvB.AoC2017;

public class Day08 : AoCDay {
    private Dictionary<string, int> ParseProgram(PuzzleInput input, out int maxValue) {
        Dictionary<string, int> registers = [];
        maxValue = 0;
        foreach (var line in input.GetLinesAsSpans()) {
            var (action, condition) = line.SplitSpan(" if ");
            var (register, operation, adjustValue) = action.SplitSpan(" ");
            var (condRegister, binaryOperator, compareValue) = condition.SplitSpan(" ");
            int registerValue = 0;
            var registerName = register.ToString();
            registers.TryGetValue(registerName, out registerValue);
            int condRegisterValue = 0;
            registers.TryGetValue(condRegister.ToString(), out condRegisterValue);
            var iCompareValue = int.Parse(compareValue);
            bool condResult = binaryOperator.ToString() switch {
                "==" => condRegisterValue == iCompareValue,
                "!=" => condRegisterValue != iCompareValue,
                "<" => condRegisterValue < iCompareValue,
                "<=" => condRegisterValue <= iCompareValue,
                ">" => condRegisterValue > iCompareValue,
                ">=" => condRegisterValue >= iCompareValue,
                _ => throw new NotImplementedException(),
            };
            if (condResult) {
                if (operation.SequenceEqual("dec")) {
                    registerValue -= int.Parse(adjustValue);
                } else {
                    registerValue += int.Parse(adjustValue);
                }
                registers[registerName] = registerValue;
                maxValue = Math.Max(maxValue, registerValue);
            }
        }
        return registers;
    }

    public override object? Part1(PuzzleInput input) {
        var registers = ParseProgram(input, out _);
        return registers.Values.Max();
    }

    public override object? Part2(PuzzleInput input) {
        _ = ParseProgram(input, out var maxValue);
        return maxValue;
    }
}
