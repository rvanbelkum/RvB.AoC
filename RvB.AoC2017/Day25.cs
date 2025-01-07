namespace RvB.AoC2017;

public class Day25 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var sections = input.AsSections();
        sections.TryTake(out var prolog);
        var (stateLine, stepLine) = prolog.GetLines();
        var currState = stateLine[^2];
        stepLine.SplitSpan(' ').Reverse().Skip(1).TryTake<int>(out var stepCount);

        Dictionary<char, (int Value, int Move, char NextState)[]> states = [];
        foreach (var section in sections) {
            var lines = section.GetLines();
            lines.TryTake(out var line);
            var stateName = line[^2];

            var conditions = new (int Value, int Move, char NextState)[2];
            _ = lines.TryTake(out var ifValue, out var newValue, out var move, out var nextState);
            conditions[ifValue[^2] - '0'] = (newValue[^2] - '0', move.EndsWith("right.") ? 1 : -1, nextState[^2]);
            _ = lines.TryTake(out ifValue, out newValue, out move, out nextState);
            conditions[ifValue[^2] - '0'] = (newValue[^2] - '0', move.EndsWith("right.") ? 1 : -1, nextState[^2]);
            states.Add(stateName, conditions);
        }
        Dictionary<int, int> values = [];
        int currPos = 0;
        for (var step = 0; step < stepCount; step += 1) {
            if (!values.TryGetValue(currPos, out int value)) {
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
