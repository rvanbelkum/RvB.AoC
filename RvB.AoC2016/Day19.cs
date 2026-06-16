namespace RvB.AoC2016;

public class Day19 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var number = int.Parse(input.AsStringRange());

        var begin = 1;
        var length = number;
        var elim = 2;
        while (length > 1) {
            if (length % 2 == 1) {
                begin += elim;
            }
            length /= 2;
            elim *= 2;
        }
        return begin;
    }

    public override object? Part2(PuzzleInput input) {
        var number = int.Parse(input.AsStringRange());

        int winner = 1;
        for (var i = 1; i < number; i++) {
            winner = winner % i + 1;
            if (winner > (i + 1) / 2) {
                winner += 1;
            }
        }
        return winner;
    }
}
