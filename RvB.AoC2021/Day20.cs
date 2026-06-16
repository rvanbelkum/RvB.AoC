namespace RvB.AoC2021;

public class Day20 : AoCDay {
    private Grid<bool> EnhanceImage(PuzzleInput input, int passes) {
        const int margin = 1;

        var (algo, inputImage) = input.AsSections();
        var algorithm = algo.AsStringRange();

        /* If algorithm[0] == '#' && algorithm[^1] == '.', all "outerspace" will toggle on and off on each pass.
         * After each odd number of passes, all outerspace equals '#'
         * This is handled by "if (algorithm[0] == '#' && pass % 2 == 1)"
         */

        var inputGrid = GridFactory.Create(inputImage.AsStringRange(), c => c switch { '#' => true, _ => false });
        foreach (var pass in Enumerable.Range(0, passes)) {
            var outputGrid = new Grid<bool>(inputGrid.Width + 2 * margin, inputGrid.Height + 2 * margin);
            for (var outputRow = 0; outputRow < outputGrid.Height; outputRow++) {
                for (var outputCol = 0; outputCol < outputGrid.Width; outputCol++) {
                    int value = 0;
                    foreach (var dr in Enumerable.Range(-1, 3)) {
                        foreach (var dc in Enumerable.Range(-1, 3)) {
                            var inputRow = outputRow + dr - margin;
                            var inputCol = outputCol + dc - margin;
                            value = 2 * value;
                            if (inputRow >= 0 && inputCol >= 0 && inputRow < inputGrid.Height && inputCol < inputGrid.Width) {
                                value += inputGrid[inputCol, inputRow] ? 1 : 0;
                            } else if (algorithm[0] == '#' && pass % 2 == 1) {
                                value += 1;
                            }
                        }
                    }
                    if (algorithm[value] == '#') {
                        outputGrid[outputCol, outputRow] = true;
                    }
                }
            }
            inputGrid = outputGrid;
        }
        return inputGrid;
    }

    public override object Part1(PuzzleInput input) {
        long result = result = EnhanceImage(input, 2).Count(c => c.Value);
        return result;
    }

    public override object Part2(PuzzleInput input) {
        long result = result = EnhanceImage(input, 50).Count(c => c.Value);
        return result;
    }
}
