namespace RvB.AoC2021;

public class Day12 : AoCDay {
    static int PathCount(string cave, Dictionary<string, List<string>> caves, List<string> visitedSmall) {
        int count = 0;

        bool isSmallCave = cave.ToLower().Equals(cave, StringComparison.Ordinal);
        if (isSmallCave) {
            if (cave == "end")
                return 1;
            if (visitedSmall.Contains(cave))
                return 0;
            visitedSmall.Add(cave);
        }
        foreach (var nextCave in caves[cave]) {
            count += PathCount(nextCave, caves, visitedSmall);
        }
        if (isSmallCave) {
            visitedSmall.Remove(cave);
        }
        return count;
    }

    public override object Part1(PuzzleInput input) {
        long result = 0;

        var caves = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        foreach (var line in input.AsLineArray) {
            var parts = line.Split('-');
            if (!caves.ContainsKey(parts[0])) {
                caves[parts[0]] = new List<string>();
            }
            caves[parts[0]].Add(parts[1]);
            if (!caves.ContainsKey(parts[1])) {
                caves[parts[1]] = new List<string>();
            }
            caves[parts[1]].Add(parts[0]);
        }
        var visitedSmall = new List<string>();
        result = PathCount("start", caves, visitedSmall);

        return result;
    }

    static int PathCount2(string cave, Dictionary<string, List<string>> caves, List<string> visitedSmall, bool visitedSmallTwice) {
        int count = 0;

        bool isSmallCave = cave.ToLower().Equals(cave, StringComparison.Ordinal);
        bool addedSmall = false;
        if (isSmallCave) {
            if (cave == "end")
                return 1;
            if (visitedSmall.Contains(cave)) {
                if (visitedSmallTwice || cave == "start")
                    return 0;
                visitedSmallTwice = true;
            } else {
                visitedSmall.Add(cave);
                addedSmall = true;
            }
        }
        foreach (var nextCave in caves[cave]) {
            count += PathCount2(nextCave, caves, visitedSmall, visitedSmallTwice);
        }
        if (addedSmall) {
            visitedSmall.Remove(cave);
        }
        return count;
    }

    public override object Part2(PuzzleInput input) {
        long result = 0;

        var caves = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        foreach (var line in input.AsLineArray) {
            var parts = line.Split('-');
            if (!caves.ContainsKey(parts[0])) {
                caves[parts[0]] = new List<string>();
            }
            caves[parts[0]].Add(parts[1]);
            if (!caves.ContainsKey(parts[1])) {
                caves[parts[1]] = new List<string>();
            }
            caves[parts[1]].Add(parts[0]);
        }
        var visitedSmall = new List<string>();
        result = PathCount2("start", caves, visitedSmall, false);

        return result;
    }
}
