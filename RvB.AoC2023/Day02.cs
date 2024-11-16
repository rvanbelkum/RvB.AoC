namespace RvB.AoC2023;

public class Day02 : AoCDay {
    enum CubeColors {
        Red = 0,
        Green = 1,
        Blue = 2
    }
    public override object Part1(PuzzleInput input) {
        long result = 0;

        int[] maxColors = [12, 13, 14];

        foreach (var line in input.GetLinesAsSpans()) {
            var valid = true;
            var (gameIdStr, turns) = line.SplitSpan(": ");
            var gameId = int.Parse(gameIdStr.SplitSpan(" ").Last());
            foreach (var turn in turns.SplitSpan("; ")) {
                int[] colors = [0, 0, 0];
                var cubes = turn.SplitSpan(", ");
                foreach (var cube in cubes) {
                    var (part0, part1) = cube.SplitSpan(" ");
                    var count = int.Parse(part0);
                    var color = (int)Enum.Parse<CubeColors>(part1, true);
                    colors[color] += count;
                    if (colors[color] > maxColors[color]) {
                        valid = false;
                    }
                }
            }
            if (valid) {
                result += gameId;
            }
        }

        return result;
    }

    public override object Part2(PuzzleInput input) {
        long result = 0;

        foreach (var line in input.GetLinesAsSpans()) {
            var (gamePart0, gamePart1) = line.SplitSpan(": ");
            var gameId = int.Parse(gamePart0.SplitSpan(" ").Last());
            var turns = gamePart1.SplitSpan("; ");
            int[] minColors = [0, 0, 0];
            foreach (var turn in turns) {
                var cubes = turn.SplitSpan(", ");
                foreach (var cube in cubes) {
                    var (part0, part1) = cube.SplitSpan(" ");
                    var count = int.Parse(part0);
                    var color = (int)Enum.Parse<CubeColors>(part1, true);
                    minColors[color] = Math.Max(minColors[color], count);
                }
            }
            var power = minColors[0] * minColors[1] * minColors[2];
            result += power;
        }

        return result;
    }
}
