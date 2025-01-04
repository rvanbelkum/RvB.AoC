namespace RvB.AoC2021;

public class Day10 : AoCDay {
    public override object Part1(PuzzleInput input) {
        long result = 0;
        var braceMap = new Dictionary<char, int>() {
            { '(', 0 }, { ')', 0 },
            { '{', 1 }, { '}', 1 },
            { '<', 2 }, { '>', 2 },
            { '[', 3 }, { ']', 3 },
        };
        Dictionary<char, int> braceValue = new() {
            { ')', 3 },
            { ']', 57 },
            { '}', 1197 },
            { '>', 25137 }
        };
        foreach (var line in input.GetLinesAsSpans()) {
            var braces = new Stack<int>();
            foreach (var c in line) {
                if ("({<[".Contains(c)) {
                    braces.Push(braceMap[c]);
                } else {
                    if (braces.Count == 0 || braces.Pop() != braceMap[c]) {
                        result += braceValue[c];
                        break;
                    }
                }
            }
        }
        return result;
    }

    public override object Part2(PuzzleInput input) {
        long result = 0;
        var braceMap = new Dictionary<char, int>() {
            { '(', 0 }, { ')', 0 },
            { '{', 1 }, { '}', 1 },
            { '<', 2 }, { '>', 2 },
            { '[', 3 }, { ']', 3 },
        };
        Dictionary<int, int> braceValue = new() {
            { 0, 1 },
            { 3, 2 },
            { 1, 3 },
            { 2, 4 }
        };
        var allPoints = new List<long>();
        foreach (var line in input.GetLinesAsSpans()) {
            var braces = new Stack<char>();
            bool valid = true;
            foreach (var c in line) {
                if ("({<[".Contains(c)) {
                    braces.Push(c);
                } else {
                    if (braces.Count == 0 || braceMap[braces.Pop()] != braceMap[c]) {
                        valid = false;
                        break;
                    }
                }
            }
            if (valid) {
                long points = 0;
                while (braces.Count > 0) {
                    var c = braceMap[braces.Pop()];
                    points = 5 * points + braceValue[c];
                }
                allPoints.Add(points);
            }
        }
        allPoints.Sort();
        result = allPoints[allPoints.Count / 2];
        return result;
    }
}
