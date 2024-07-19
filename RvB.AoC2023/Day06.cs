namespace RvB.AoC2023;

public class Day06 : AoCDay {
    private static int GetWinCount(double raceTime, double distance) {
        double d = Math.Sqrt(raceTime * raceTime - 4 * distance);
        var result = (int)((raceTime + d) / 2) - (int)Math.Ceiling((raceTime - d) / 2) + 1;
        if (d % 1 == 0) {
            result -= 2;
        }
        return result;
    }

    static List<(int Time, int Dist)> s_testSet = [(7, 9), (15, 40), (30, 200)];
    static List<(int Time, int Dist)> s_mySet = [(40, 277), (82, 1338), (91, 1349), (66, 1063)];

    public override object Part1(PuzzleInput input) {
        long result = 1;

        var set = s_mySet;

        foreach (var s in set) {
            var count = GetWinCount(s.Time, s.Dist);
            result *= count;
        }

        return result;
    }

    //static (long Time, long Dist) s_testRace = (71530, 940200);
    static (long Time, long Dist) s_myRace = (40829166, 277133813491063);

    public override object Part2(PuzzleInput input) {
        long result = 0;

        var race = s_myRace;
        result = GetWinCount(race.Time, race.Dist);
        return result;
    }
}
