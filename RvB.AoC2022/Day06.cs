namespace RvB.AoC2022;

public class Day06 : AoCDay {
    public override object Part1(PuzzleInput input) {
        long result = 0;

        Queue<char> queue = new();
        var text = input.AsStringRange();
        for (int i = 0; i < text.Length; i++) {
            char c = text[i];
            if (queue.Count == 4) {
                _ = queue.Dequeue();
            }
            queue.Enqueue(c);
            if (queue.Distinct().Count() == 4) {
                result = i + 1;
                break;
            }
        }

        return result;
    }

    public override object Part2(PuzzleInput input) {
        long result = 0;

        Queue<char> queue = new();
        var text = input.AsStringRange();
        for (int i = 0; i < text.Length; i++) {
            char c = text[i];
            if (queue.Count == 14) {
                queue.Dequeue();
            }
            queue.Enqueue(c);
            if (queue.Distinct().Count() == 14) {
                result = i + 1;
                break;
            }
        }

        return result;
    }
}
