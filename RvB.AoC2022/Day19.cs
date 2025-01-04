using System.Text.RegularExpressions;

namespace RvB.AoC2022;

public class Day19 : AoCDay {
    const int ORE = 0;
    const int CLAY = 1;
    const int OBSIDIAN = 2;
    const int GEODE = 3;

    class Robot {
        required public int[] Requires;
        required public int Produces;

        public bool CanCreate(State state) {
            for (int i = 0; i < Requires.Length; i++) {
                if (state.Inventory[i] < Requires[i])
                    return false;
            }
            return true;
        }
    }
    class State {
        public int[] Inventory;
        public int[] Robots;
        public int Elapsed;
        public int MaxElapsed { get; }
        public State(int maxTime) {
            Inventory = new int[4];
            Robots = new int[4];
            Elapsed = 0;
            MaxElapsed = maxTime;
        }
        public State GetNextState(int elapsed) {
            var state = new State(MaxElapsed);
            for (int i = 0; i < Robots.Length; ++i) {
                state.Robots[i] = Robots[i];
                state.Inventory[i] = Inventory[i] + Robots[i] * elapsed;
            }
            state.Elapsed = Elapsed + elapsed;
            return state;
        }
        public State GetNextState(Robot robot, int delay = 0) {
            var state = new State(MaxElapsed);
            for (int i = 0; i < Robots.Length; ++i) {
                state.Robots[i] = Robots[i];
                state.Inventory[i] = Inventory[i] + (delay + 1) * Robots[i] - robot.Requires[i];
            }
            state.Elapsed = Elapsed + delay + 1;
            state.Robots[robot.Produces] += 1;
            return state;
        }
    }
    class Blueprint {
        public int Id;
        public int OreRobotOreCost;
        public int ClayRobotOreCost;
        public int ObsidianRobotOreCost;
        public int ObsidianRobotClayCost;
        public int GeodeRobotOreCost;
        public int GeodeRobotObsidianCost;
    }

    static int MaxPossibleGeodes(State state) {
        return state.Inventory[GEODE] + ((state.MaxElapsed - state.Elapsed) + 2 * state.Robots[GEODE]) * (state.MaxElapsed - state.Elapsed) / 2;
    }

    static void DFS(State state, int[] maxCosts, Robot[] robots, Robot robot, ref int maxGeodes, int level = 0) {
        if (robot.Produces != GEODE && state.Robots[robot.Produces] >= maxCosts[robot.Produces])
            return;
        if (MaxPossibleGeodes(state) <= maxGeodes)
            return;
        while (state.Elapsed < state.MaxElapsed) {
            if (robot.CanCreate(state)) {
                var nextState = state.GetNextState(robot);
                foreach (var r in robots) {
                    DFS(nextState, maxCosts, robots, r, ref maxGeodes, level + 1);
                }
                return;
            } else {
                state = state.GetNextState(1);
            }
        }
        maxGeodes = Math.Max(maxGeodes, state.Inventory[GEODE]);
    }

    static int Execute(Blueprint blueprint, int maxTime) {
        State startState = new(maxTime) {
            Inventory = new int[] { 0, 0, 0, 0 },
            Robots = new int[] { 1, 0, 0, 0 },
            Elapsed = 0
        };
        var robots = new Robot[] {
            new Robot() { Produces = ORE, Requires = new int[] { blueprint.OreRobotOreCost, 0, 0, 0 } },
            new Robot() { Produces = CLAY, Requires = new int[] { blueprint.ClayRobotOreCost, 0, 0, 0 } },
            new Robot() { Produces = OBSIDIAN, Requires = new int[] { blueprint.ObsidianRobotOreCost, blueprint.ObsidianRobotClayCost, 0, 0 } },
            new Robot() { Produces = GEODE, Requires = new int[] { blueprint.GeodeRobotOreCost, 0, blueprint.GeodeRobotObsidianCost, 0 } }
        };
        int[] maxCosts = new int[4];
        foreach (var robot in robots) {
            for (int m = 0; m < robot.Requires.Length; ++m) {
                maxCosts[m] = Math.Max(maxCosts[m], robot.Requires[m]);
            }
        }

        int maxGeodes = 0;
        foreach (var r in robots) {
            DFS(startState, maxCosts, robots, r, ref maxGeodes);
        }

        //Console.WriteLine($"Blueprint #{blueprint.Id}: {maxGeodes}");
        return maxGeodes;
    }

    static Regex s_regex = new("Blueprint (\\d+): Each ore robot costs (\\d+) ore. Each clay robot costs (\\d+) ore. Each obsidian robot costs (\\d+) ore and (\\d+) clay. Each geode robot costs (\\d+) ore and (\\d+) obsidian.", RegexOptions.Compiled);
    
    public override object Part1(PuzzleInput input) {
        long result = 0;

        foreach (var line in input.GetLinesAsSpans()) {
            var match = s_regex.Match(line.ToString());
            var blueprint = new Blueprint() {
                Id = int.Parse(match.Groups[1].Value),
                OreRobotOreCost = int.Parse(match.Groups[2].Value),
                ClayRobotOreCost = int.Parse(match.Groups[3].Value),
                ObsidianRobotOreCost = int.Parse(match.Groups[4].Value),
                ObsidianRobotClayCost = int.Parse(match.Groups[5].Value),
                GeodeRobotOreCost = int.Parse(match.Groups[6].Value),
                GeodeRobotObsidianCost = int.Parse(match.Groups[7].Value)
            };
            int maxGeodes = Execute(blueprint, 24);
            result += blueprint.Id * maxGeodes;
        }

        return result;
    }

    public override object Part2(PuzzleInput input) {
        long result = 1;

        var n = 0;
        foreach (var line in input.GetLinesAsSpans()) {
            var match = s_regex.Match(line.ToString());
            var blueprint = new Blueprint() {
                Id = int.Parse(match.Groups[1].Value),
                OreRobotOreCost = int.Parse(match.Groups[2].Value),
                ClayRobotOreCost = int.Parse(match.Groups[3].Value),
                ObsidianRobotOreCost = int.Parse(match.Groups[4].Value),
                ObsidianRobotClayCost = int.Parse(match.Groups[5].Value),
                GeodeRobotOreCost = int.Parse(match.Groups[6].Value),
                GeodeRobotObsidianCost = int.Parse(match.Groups[7].Value)
            };
            int maxGeodes = Execute(blueprint, 32);
            result *= maxGeodes;
            if (++n == 3)
                break;
        }

        return result;
    }
}
