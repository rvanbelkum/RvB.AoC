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
            var (gameIdStr, turns) = line.Split(": ");
            var gameId = int.Parse(gameIdStr.Split(" ").AsRange[1]);
            foreach (var turn in turns.Split("; ")) {
                int[] colors = [0, 0, 0];
                var cubes = turn.Split(", ");
                foreach (var cube in cubes) {
                    var parts = cube.Split(" ").AsRange;
                    var count = int.Parse(parts[0]);
                    var color = (int)Enum.Parse<CubeColors>(parts[1], true);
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
            var gameParts = line.Split(": ").AsRange;
            var gameId = int.Parse(gameParts[0].Split(" ").AsRange[1]);
            var turns = gameParts[1].Split("; ");
            int[] minColors = [0, 0, 0];
            foreach (var turn in turns) {
                var cubes = turn.Split(", ");
                foreach (var cube in cubes) {
                    var parts = cube.Split(" ").AsRange;
                    var count = int.Parse(parts[0]);
                    var color = (int)Enum.Parse<CubeColors>(parts[1], true);
                    minColors[color] = Math.Max(minColors[color], count);
                }
            }
            var power = minColors[0] * minColors[1] * minColors[2];
            result += power;
        }

        return result;
    }
}
