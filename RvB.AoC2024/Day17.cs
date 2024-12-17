namespace RvB.AoC2024;

public class Day17 : AoCDay {
    private enum Instruction {
        adv,
        bxl,
        bst,
        jnz,
        bxc,
        @out,
        bdv,
        cdv
    }

    private static IEnumerable<int> RunProgram(int[] program, long regA, long regB, long regC) {
        var pc = 0;
        while ((uint)pc < (uint)program.Length) {
            var (instruction, operand) = ((Instruction)program[pc], program[pc + 1]);
            pc += 2;
            switch (instruction) {
                case Instruction.adv:
                    regA /= 1 << (int)GetComboValue(operand);
                    break;
                case Instruction.bxl:
                    regB ^= operand;
                    break;
                case Instruction.bst:
                    regB = GetComboValue(operand) % 8;
                    break;
                case Instruction.jnz:
                    if (regA != 0) {
                        pc = operand;
                    }
                    break;
                case Instruction.bxc:
                    regB ^= regC;
                    break;
                case Instruction.@out:
                    yield return (int)(GetComboValue(operand) % 8);
                    break;
                case Instruction.bdv:
                    regB = regA / (1 << (int)GetComboValue(operand));
                    break;
                case Instruction.cdv:
                    regC = regA / (1 << (int)GetComboValue(operand));
                    break;
            }
        }

        long GetComboValue(int value) {
            return value switch {
                <= 3 => value,
                4 => regA,
                5 => regB,
                6 => regC,
                _ => throw new NotImplementedException()
            };
        }
    }

    public override object? Part1(PuzzleInput input) {
        var (registerSection, programSection) = input.GetSectionsAsSpans();
        var (regASpan, regBSpan, regCSpan) = registerSection.SplitAnySpan(["\r\n", "\n"]);
        regASpan.SplitSpan(": ").Skip(1).TryTake(out long regA);
        regBSpan.SplitSpan(": ").Skip(1).TryTake(out long regB);
        regCSpan.SplitSpan(": ").Skip(1).TryTake(out long regC);
        var program = programSection.SplitSpan(": ").Skip(1).First().SplitSpan(",").ToNumberArray<int>();

        return string.Join(',', RunProgram(program, regA, regB, regC));
    }

    public override object? Part2(PuzzleInput input) {
        /*
         * Brute doesn't work :)
         * Analyzing the program, I noticed that register A is divided by 8 after each output, stopping when it has reached 0.
         * So register A should be somewhere in the 8^(program length) area.
         * We can determine the values of A to produce the last program digit (must be between 0 and 7).
         * These values can then be used to determine the values of A that produce the last 2 digits (range: 8*previous .. 8*previous+7)
         * Etc.
         */
        var (registerSection, programSection) = input.GetSectionsAsSpans();
        var (_, regBSpan, regCSpan) = registerSection.SplitAnySpan(["\r\n", "\n"]);
        regBSpan.SplitSpan(": ").Skip(1).TryTake(out long regB);
        regCSpan.SplitSpan(": ").Skip(1).TryTake(out long regC);
        var program = programSection.SplitSpan(": ").Skip(1).First().SplitSpan(",").ToNumberArray<int>();

        var expected = new List<int>();
        List<long> possibleRegA = [0];
        foreach (var value in program.Reverse()) {
            expected.Insert(0, value);
            List<long> newPossibleRegA = [];
            foreach (var regA in possibleRegA) {
                foreach (var i in Enumerable.Range(0, 8)) {
                    var result = RunProgram(program, 8 * regA + i, regB, regC);
                    if (result.SequenceEqual(expected)) {
                        newPossibleRegA.Add(8 * regA + i);
                    }
                }
            }
            possibleRegA = newPossibleRegA;
        }
        return possibleRegA.Min();
    }
}
