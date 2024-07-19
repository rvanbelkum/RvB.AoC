namespace RvB.AoC2021;

public class Day21 : AoCDay {
    const bool TEST = false;
    const int PLAYER1_STARTPOS = (TEST ? 4 : 10) - 1;
    const int PLAYER2_STARTPOS = 8 - 1;

    public override object Part1(PuzzleInput input) {
        long result = 0;

        var p1Pos = PLAYER1_STARTPOS;
        var p2Pos = PLAYER2_STARTPOS;

        var p1Score = 0;
        var p2Score = 0;

        var rollSum = 1 + 2 + 3;
        var rolls = 0;

        while (p1Score < 1000 && p2Score < 1000) {
            p1Pos = (p1Pos + rollSum) % 10;
            p1Score += p1Pos + 1;
            rolls += 3;
            if (p1Score >= 1000) {
                break;
            }
            rollSum += 9;
            p2Pos = (p2Pos + rollSum) % 10;
            p2Score += p2Pos + 1;
            rollSum += 9;
            rolls += 3;
        }

        result = rolls * (p1Score >= 1000 ? p2Score : p1Score);
        return result;
    }

    // The distribution of throwing the die 3 times, each with possible outcomes of 1,2 or 3.
    Dictionary<int, int> _rollDistribution = new() {
        [3] = 1,
        [4] = 3,
        [5] = 6,
        [6] = 7,
        [7] = 6,
        [8] = 3,
        [9] = 1,
    };

    public (long P1, long P2) Solve2(
        Dictionary<(bool, int, int, int, int), (long P1, long P2)> cachedResults,
        bool p1Turn,
        int p1Pos,
        int p2Pos,
        int p1Score,
        int p2Score) {

        if (p1Score >= 21)
            return (1, 0);
        if (p2Score >= 21)
            return (0, 1);
        if (cachedResults.TryGetValue((p1Turn, p1Pos, p2Pos, p1Score, p2Score), out var result))
            return result;

        (long P1, long P2) wins = (0, 0);
        if (p1Turn) {
            foreach (var (dice, count) in _rollDistribution) {
                var newP1Pos = (p1Pos + dice) % 10;
                var newP1Score = p1Score + newP1Pos + 1;
                var subWins = Solve2(cachedResults, false, newP1Pos, p2Pos, newP1Score, p2Score);
                wins = (wins.P1 + count * subWins.P1, wins.P2 + count * subWins.P2);
            }
        } else {
            foreach (var (dice, count) in _rollDistribution) {
                var newP2Pos = (p2Pos + dice) % 10;
                var newP2Score = p2Score + newP2Pos + 1;
                var subWins = Solve2(cachedResults, true, p1Pos, newP2Pos, p1Score, newP2Score);
                wins = (wins.P1 + count * subWins.P1, wins.P2 + count * subWins.P2);
            }
        }

        cachedResults[(p1Turn, p1Pos, p2Pos, p1Score, p2Score)] = wins;
        return wins;
    }

    public override object Part2(PuzzleInput input) {
        long result = 0;

        var wins = Solve2([], true, PLAYER1_STARTPOS, PLAYER2_STARTPOS, 0, 0);
        result = Math.Max(wins.P1, wins.P2);
        return result;
    }
}
