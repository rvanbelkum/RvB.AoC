namespace RvB.AoC2018;

class Day14 : AoCDay {
    public override object Part1(PuzzleInput input) {
        int warmup = int.Parse(input.AsStringRange());

        var recipes = new byte[warmup + 11];
        var recipeCount = 0;
        var e1 = recipeCount++; recipes[e1] = 3;
        var e2 = recipeCount++; recipes[e2] = 7;
        while (recipeCount < warmup + 10) {
            var nextScore = recipes[e1] + recipes[e2];
            if (nextScore >= 10) {
                recipes[recipeCount++] = 1;
                nextScore -= 10;
            }
            recipes[recipeCount++] = (byte)nextScore;
            e1 = (e1 + 1 + recipes[e1]) % recipeCount;
            e2 = (e2 + 1 + recipes[e2]) % recipeCount;
        }
        return string.Join("", recipes.Skip(warmup).Take(10));
    }

    public override object Part2(PuzzleInput input) {
        var endSequence = input.AsStringRange().Select(c => c - '0').ToArray();
        int sequenceNr = 0;

        var recipes = new int[int.Parse(input.AsStringRange())];
        var recipeCount = 0;

        bool AddRecipe(int recipe) {
            if (recipeCount == recipes.Length) {
                Array.Resize(ref recipes, 2 * recipeCount);
            }
            recipes[recipeCount++] = recipe;
            if (endSequence[sequenceNr] == recipe) {
                sequenceNr++;
                if (sequenceNr == endSequence.Length)
                    return true;
            } else {
                sequenceNr = 0;
            }
            return false;
        }

        var e1 = recipeCount++; recipes[e1] = 3;
        var e2 = recipeCount++; recipes[e2] = 7;
        while (true) {
            var nextScore = recipes[e1] + recipes[e2];
            if (nextScore >= 10) {
                if (AddRecipe(1))
                    break;
                nextScore -= 10;
            }
            if (AddRecipe(nextScore))
                break;
            e1 = (e1 + 1 + recipes[e1]) % recipeCount;
            e2 = (e2 + 1 + recipes[e2]) % recipeCount;
        }
        return recipeCount - endSequence.Length;
    }
}
