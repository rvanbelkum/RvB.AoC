namespace RvB.AoC2018;

class Day12 : AoCDay {
    class Rule {
        public string Match;
        public char Result;
        public Rule(string match, char result) { Match = match; Result = result; }
    }

    public override object Part1(PuzzleInput input) {
        string[] items = input.AsLineArray;
        string initialState = items[0].Split(": ")[1];
        var rules = new List<Rule>();
        for (int i = 2; i < items.Length; ++i) {
            string[] parts = items[i].Split(" => ");
            rules.Add(new Rule(parts[0], parts[1][0]));
        }

        string state = ".........." + initialState + ".....";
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

    public override object Part2(PuzzleInput input) {
        string[] items = input.AsLineArray;
        string initialState = items[0].Split(": ")[1];
        var rules = new List<Rule>();
        for (int i = 2; i < items.Length; ++i) {
            string[] parts = items[i].Split(" => ");
            rules.Add(new Rule(parts[0], parts[1][0]));
        }

        string state = ".........." + initialState + ".....";
        int leftOffset = 10;
        int prevSum = int.MinValue;
        //Console.WriteLine(state);
        for (long g = 0; g < 50_000_000_000; ++g) {
            if (g % 1_000_000 == 0) {
                Console.WriteLine(g);
            }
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
                if (!found) {
                    newState += ".";
                }
            }
            if (newState[newState.Length - 1] == '#')
                newState += ".";
            newState += ".....";
            state = newState;
            //Console.WriteLine(state);
            int sum1 = 0;
            for (int i = 0; i < state.Length; ++i) {
                if (state[i] == '#')
                    sum1 += i - leftOffset;
            }
            // After a while it get into a stable state (diff = 78 in my case). At that point you can (manually) calculate the end state
            //Console.WriteLine($"Generation={g}, Sum={sum1}, Diff={sum1 - prevSum}");
            prevSum = sum1;
        }
        //Console.WriteLine($"Sum of pots: {sum}");
        return 0;
    }
}
