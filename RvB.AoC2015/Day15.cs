namespace RvB.AoC2015;

public class Day15 : AoCDay {
    private const int PropertyCount = 4;

    private static List<int[]> GetIngredientes(PuzzleInput input) {
        List<int[]> ingredients = [];
        foreach (var item in input.GetLinesAsSpans()) {
            var split = item.SplitSpan(", ");
            split.First().SplitSpan(' ').Skip(2).TryTake(out int capacity);
            split = split.Skip(1);
            split.First().SplitSpan(' ').Skip(1).TryTake(out int durability);
            split = split.Skip(1);
            split.First().SplitSpan(' ').Skip(1).TryTake(out int flavor);
            split = split.Skip(1);
            split.First().SplitSpan(' ').Skip(1).TryTake(out int texture);
            split = split.Skip(1);
            split.First().SplitSpan(' ').Skip(1).TryTake(out int calories);
            ingredients.Add([capacity, durability, flavor, texture, calories]);
        }
        return ingredients;
    }

    public override object? Part1(PuzzleInput input) {
        var ingredients = GetIngredientes(input);

        var amounts = Enumerable.Range(0, ingredients.Count).Select(_ => 100 / ingredients.Count).ToArray();

        var score = Score();
        var bestNewScore = BestNewScore(out var i1, out var i2);
        while (bestNewScore > score) {
            score = bestNewScore;
            amounts[i1] += 1;
            amounts[i2] -= 1;
            bestNewScore = BestNewScore(out i1, out i2);
        }

        return score;

        long BestNewScore(out int i1, out int i2) {
            long bestNewScore = 0;
            i1 = i2 = 0;
            for (var a1 = 0; a1 < amounts.Length; a1 += 1) {
                for (var a2 = 0; a2 < amounts.Length; a2 += 1) {
                    amounts[a1] += 1;
                    amounts[a2] -= 1;
                    var newScore = Score();
                    if (newScore > bestNewScore) {
                        i1 = a1;
                        i2 = a2;
                        bestNewScore = newScore;
                    }
                    amounts[a2] += 1;
                    amounts[a1] -= 1;
                }
            }
            return bestNewScore;
        }

        long Score() {
            long score = 1;
            for (int p = 0; p < PropertyCount; p++) {
                long propertyScore = 0;
                for (int i = 0; i < ingredients.Count; i += 1) {
                    propertyScore += ingredients[i][p] * amounts[i];
                }
                if (propertyScore < 0)
                    return 0;
                score *= propertyScore;
            }
            return score;
        }
    }

    public override object? Part2(PuzzleInput input) {
        var ingredients = GetIngredientes(input);

        int[] amounts = [];
        long score = 0;
        for (var i0 = 0; i0 <= 100; i0 += 1) {
            for (var i1 = 0; i1 <= 100 - i0; i1 += 1) {
                for (var i2 = 0; i2 <= 100 - i0 - i1; i2 += 1) {
                    var i3 = 100 - i0 - i1 - i2;
                    amounts = [i0, i1, i2, i3];
                    var newScore = Score();
                    if (newScore > score && amounts.Select((a, i) => a * ingredients[i][^1]).Sum() == 500) {
                        score = newScore;
                    }
                }
            }
        }
        return score;

        long Score() {
            long score = 1;
            for (int p = 0; p < PropertyCount; p++) {
                long propertyScore = 0;
                for (int i = 0; i < ingredients.Count; i += 1) {
                    propertyScore += ingredients[i][p] * amounts[i];
                }
                if (propertyScore < 0)
                    return 0;
                score *= propertyScore;
            }
            return score;
        }
    }
}
