using System.Diagnostics;
using System.Text.RegularExpressions;

namespace RvB.AoC2022;

public class Day05 : AoCDay {
    public override object Part1(PuzzleInput input) {
        var puzzleParts = input.AsSplitEmptyLines;
        var stacksInput = puzzleParts[0].AsLineArray;

        var nrOfStacks = (stacksInput[^1].Length + 1) / 4;
        Stack<char>[] stacks = new Stack<char>[nrOfStacks];

        for (int i = stacksInput.Length - 2; i >= 0; i--) {
            for (int c = 0; c < stacksInput[i].Length; c += 4) {
                if (stacksInput[i][c] == '[') {
                    stacks[c / 4] ??= new();
                    stacks[c / 4].Push(stacksInput[i][c + 1]);
                }
            }
        }

        //move N from A to B
        var regex = new Regex("move (\\d+) from (\\d+) to (\\d+)", RegexOptions.Compiled);

        foreach (var line in puzzleParts[1].AsLineArray) {
            var match = regex.Match(line);
            Debug.Assert(match.Success);
            var n = int.Parse(match.Groups[1].Value);
            var from = int.Parse(match.Groups[2].Value);
            var to = int.Parse(match.Groups[3].Value);

            for (int i = 0; i < n; ++i) {
                stacks[to-1].Push(stacks[from-1].Pop());
            }
        }

        return string.Join("", stacks.Select(s => s.Pop()));
    }

    public override object Part2(PuzzleInput input) {
        var puzzleParts = input.AsSplitEmptyLines;
        var stacksInput = puzzleParts[0].AsLineArray;

        var nrOfStacks = (stacksInput[^1].Length + 1) / 4;
        Stack<char>[] stacks = new Stack<char>[nrOfStacks];

        for (int i = stacksInput.Length - 2; i >= 0; i--) {
            for (int c = 0; c < stacksInput[i].Length; c += 4) {
                if (stacksInput[i][c] == '[') {
                    stacks[c / 4] ??= new();
                    stacks[c / 4].Push(stacksInput[i][c + 1]);
                }
            }
        }

        //move N from A to B
        var regex = new Regex("move (\\d+) from (\\d+) to (\\d+)", RegexOptions.Compiled);

        foreach (var line in puzzleParts[1].AsLineArray) {
            var match = regex.Match(line);
            Debug.Assert(match.Success);
            var n = int.Parse(match.Groups[1].Value);
            var from = int.Parse(match.Groups[2].Value);
            var to = int.Parse(match.Groups[3].Value);

            Stack<char> tempStack = new();
            for (int i = 0; i < n; ++i) {
                tempStack.Push(stacks[from - 1].Pop());
            }
            while (tempStack.Count > 0) {
                stacks[to - 1].Push(tempStack.Pop());
            }
        }

        return string.Join("", stacks.Select(s => s.Pop()));
    }
}
