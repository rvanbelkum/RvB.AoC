namespace RvB.AoC2018;

class Day14 : AoCDay {
    LinkedListNode<int> Move(LinkedList<int> recipes, LinkedListNode<int> recipe) {
        int nrOfSteps = recipe.Value + 1;
        while (nrOfSteps > 0) {
            if (recipe.Next != null) {
                recipe = recipe.Next;
            } else {
                recipe = recipes.First;
            }
            nrOfSteps--;
        }
        return recipe;
    }

    public override object Part1(PuzzleInput input) {
        int warmup = 554401;

        var recipes = new LinkedList<int>();
        var e1 = recipes.AddFirst(3);
        var e2 = recipes.AddAfter(e1, 7);
        while (recipes.Count < warmup + 10) {
            int nextScore = e1.Value + e2.Value;
            if (nextScore >= 10) {
                recipes.AddLast(1);
                nextScore -= 10;
            }
            recipes.AddLast(nextScore);
            e1 = Move(recipes, e1);
            e2 = Move(recipes, e2);
        }
        var recipe = recipes.First;
        for (int i = 0; i < warmup; ++i) {
            recipe = recipe.Next;
        }
        string recipes10 = "";
        for (int i = 0; i < 10; ++i) {
            recipes10 += $"{recipe.Value}";
            recipe = recipe.Next;
        }
        return recipes10;
    }

    public override object Part2(PuzzleInput input) {
        int[] sequence = new int[] { 5, 5, 4, 4, 0, 1 };
        int sequenceNr = 0;

        var recipes = new LinkedList<int>();
        var e1 = recipes.AddFirst(3);
        var e2 = recipes.AddAfter(e1, 7);
        while (true) {
            int nextScore = e1.Value + e2.Value;
            if (nextScore >= 10) {
                recipes.AddLast(1);
                if (sequence[sequenceNr] == 1) { sequenceNr++; if (sequenceNr == sequence.Length) break; } else { sequenceNr = 0; }
                nextScore -= 10;
            }
            recipes.AddLast(nextScore);
            if (sequence[sequenceNr] == nextScore) { sequenceNr++; if (sequenceNr == sequence.Length) break; } else { sequenceNr = 0; }
            e1 = Move(recipes, e1);
            e2 = Move(recipes, e2);
        }
        return recipes.Count - sequence.Length;
    }
}
