namespace RvB.AoC2017;

public class Day25 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var sections = input.GetSectionsAsSpans();
        sections.TryTake(out var prolog);
        var (stateLine, stepLine) = prolog.SplitAnySpan(["\r\n", "\n"]);
        var currState = stateLine[^2];
        stepLine.SplitSpan(' ').Reverse().Skip(1).TryTake<int>(out var stepCount);

        Dictionary<char, (int Value, int Move, char NextState)[]> states = [];
        foreach (var section in sections) {
            var lines = section.SplitAnySpan(["\r\n", "\n"]);
            lines.TryTake(out var line);
            var stateName = line[^2];
            var conditions = new (int Value, int Move, char NextState)[2];

            var (ifValue, newValue, move, nextState) = GetCondition(ref lines);
            conditions[ifValue] = (newValue, move, nextState);
            (ifValue, newValue, move, nextState) = GetCondition(ref lines);
            conditions[ifValue] = (newValue, move, nextState);
            states.Add(stateName, conditions);

            (int, int, int, char) GetCondition(ref SpanSplitEnumerable9 lines) {
                lines.TryTake(out var line);
                var ifValue = line[^2] - '0';
                lines.TryTake(out line);
                var write = line[^2] - '0';
                lines.TryTake(out line);
                int dx;
                if (line.EndsWith("right.")) {
                    dx = 1;
                } else {
                    dx = -1;
                }
                lines.TryTake(out line);
                var nextState = line[^2];
                return (ifValue, write, dx, nextState);
            }
        }
        Dictionary<int, int> values = [];
        int currPos = 0;
        for (var step = 0; step < stepCount; step += 1) {
            int value;
            if (!values.TryGetValue(currPos, out value)) {
                value = 0;
            }
            var (nextValue, move, nextState) = states[currState][value];
            values[currPos] = nextValue;
            currPos += move;
            currState = nextState;
        }
        return values.Values.Sum();
    }

    public override object? Part2(PuzzleInput input) {
        return null;
    }
}
