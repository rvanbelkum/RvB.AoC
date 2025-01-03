namespace RvB.AoC2018;

class Day12 : AoCDay {
    class Rule {
        public string Match;
        public char Result;
        public Rule(string match, char result) {
            Match = match;
            Result = result;
        }
    }

    public override object Part1(PuzzleInput input) {
        var (section1, section2) = input.AsSections();
        var (_, initialState) = section1.AsSpan().SplitSpan(": ");

        var rules = new List<Rule>();
        foreach (var ruleDef in section2.GetLines()) {
            var (rule, outcome) = ruleDef.SplitSpan(" => ");
            rules.Add(new Rule(rule.ToString(), outcome[0]));
        }

        string state = ".........." + initialState.ToString() + ".....";
        int leftOffset = 10;
        //Console.WriteLine(state);
        for (int g = 0; g < 20; ++g) {
            string newState = "..";
            for (int i = 2; i < state.Length - 2; ++i) {
                string substate = state.Substring(i - 2, 5);
                bool found = false;
                foreach (var rule in rules) {
                    if (substate == rule.Match) {
                        newState += rule.Result;
                        found = true;
                        break;
                    }
                }
                if (!found) { newState += "."; }
            }
            if (newState[newState.Length - 1] == '#')
                newState += ".";
            newState += ".....";
            state = newState;
            //Console.WriteLine(state);
        }
        int sum = 0;
        for (int i = 0; i < state.Length; ++i) {
            if (state[i] == '#')
                sum += i - leftOffset;
        }
        return sum;
    }

    class Rule2 {
        public int Match;
        public int Result;
        public Rule2(int match, int result) {
            Match = match;
            Result = result;
        }
    }

    public override object Part2(PuzzleInput input) {
        var (section1, section2) = input.AsSections();

        var (_, stateSpan) = section1.AsSpan().SplitSpan(": ");

        var grid = new SparseGrid<bool>(stateSpan.Length, 1) {
            AutoGrow = SparseGridBehavior.Autogrow
        };
        for (var x = 0; x < stateSpan.Length; x += 1) {
            grid[x, 0] = stateSpan[x] == '#';
        }

        var rules = new HashSet<int>(32);
        foreach (var ruleDef in section2.GetLines()) {
            var (rule, outcome) = ruleDef.SplitSpan(" => ");
            if (outcome[0] == '#') {
                var v = 0;
                for (int j = 0; j < rule.Length; j += 1) {
                    v = 2 * v + (rule[j] == '#' ? 1 : 0);
                }
                rules.Add(v);
            }
        }

        Dictionary<string, (long Step, int Sum, int Left)> cache = [];

        long result = 0;
        var oldSum = grid.GetRow(0).Sum(c => c.Value ? c.Col : 0);
        for (long step = 0; step < 50_000_000_000; step += 1) {
            SparseGrid<bool>? newGrid = null;
            int value = 0;
            for (var x = grid.TopLeft.Col; x <= grid.BottomRight.Col || value > 0; x += 1) {
                value <<= 1;
                value &= 0x1f;
                if (x <= grid.BottomRight.Col && grid[x, 0])
                    value += 1;
                if (rules.Contains(value)) {
                    newGrid ??= new SparseGrid<bool>((x - 2, 0), 1);
                    newGrid[x - 2, 0] = true;
                }
            }
            grid = newGrid!;
            var sum = grid.GetRow(0).Sum(c => c.Value ? c.Col : 0);

            int prevCol = grid.TopLeft.Col;
            string id = string.Empty;
            foreach (var ((col, _), _) in grid.Skip(1)) {
                var dist = col - prevCol;
                prevCol = col;
                id += $"{dist}|";
            }
            if (cache.TryGetValue(id, out var prevStep)) {
                if (prevStep.Step == step - 1) {
                    var sumDiff = sum - prevStep.Sum;
                    result = sum + (50_000_000_000 - step - 1) * sumDiff;
                    break;
                }
            }
            cache.Add(id, (step, sum, grid.TopLeft.Col));
            
            oldSum = sum;
        }
        return result;
    }
}
