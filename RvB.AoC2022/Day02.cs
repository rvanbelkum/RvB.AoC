namespace RvB.AoC2022;

enum RPS {
    Rock = 1,
    Paper = 2,
    Scissors = 3
}

enum GameResult {
    Loose = 1,
    Draw = 2,
    Win = 3
}

public class Day02 : AoCDay {
    static Dictionary<(RPS, RPS), int> s_outcomes = new() {
        { (RPS.Rock, RPS.Rock), 3 },
        { (RPS.Rock, RPS.Paper), 0 },
        { (RPS.Rock, RPS.Scissors), 6 },
        { (RPS.Paper, RPS.Rock), 6 },
        { (RPS.Paper, RPS.Paper), 3 },
        { (RPS.Paper, RPS.Scissors), 0 },
        { (RPS.Scissors, RPS.Rock), 0 },
        { (RPS.Scissors, RPS.Paper), 6 },
        { (RPS.Scissors, RPS.Scissors), 3 }
    };
    static Dictionary<(RPS, GameResult), RPS> s_strategy = new() {
        { (RPS.Rock, GameResult.Draw), RPS.Rock },
        { (RPS.Rock, GameResult.Win), RPS.Paper },
        { (RPS.Rock, GameResult.Loose), RPS.Scissors },
        { (RPS.Paper, GameResult.Loose), RPS.Rock },
        { (RPS.Paper, GameResult.Draw), RPS.Paper },
        { (RPS.Paper, GameResult.Win), RPS.Scissors },
        { (RPS.Scissors, GameResult.Win), RPS.Rock },
        { (RPS.Scissors,  GameResult.Loose), RPS.Paper },
        { (RPS.Scissors, GameResult.Draw), RPS.Scissors }
    };

    public override object Part1(PuzzleInput input) {
        long result = 0;

        foreach (var s in input.GetLinesAsSpans()) {
            var m1 = (RPS)(1 + s[0] - 'A');
            var m2 = (RPS)(1 + s[2] - 'X');

            result += (int)m2 + s_outcomes[(m2, m1)];
        }

        return result;
    }
    public override object Part2(PuzzleInput input) {
        long result = 0;

        foreach (var s in input.GetLinesAsSpans()) {
            var m1 = (RPS)(1 + s[0] - 'A');
            var r = (GameResult)(1 + s[2] - 'X');
            var m2 = s_strategy[(m1, r)];

            result += (int)m2 + s_outcomes[(m2, m1)];
        }

        return result;
    }
}
