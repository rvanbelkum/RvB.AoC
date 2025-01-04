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
        var caves = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        var cavesLookup = caves.GetAlternateLookup<ReadOnlySpan<char>>();
        foreach (var line in input.GetLinesAsSpans()) {
            var (cave1, cave2) = line.SplitSpan('-');
            if (!cavesLookup.TryGetValue(cave1, out var connected)) {
                connected = [];
                cavesLookup[cave1] = connected;
            }
            connected.Add(cave2.ToString());
            if (!cavesLookup.TryGetValue(cave2, out connected)) {
                connected = [];
                cavesLookup[cave2] = connected;
            }
            connected.Add(cave1.ToString());
        }
        var visitedSmall = new List<string>();
        return PathCount("start", caves, visitedSmall);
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
        var caves = new Dictionary<string, List<string>>(StringComparer.Ordinal);
        var cavesLookup = caves.GetAlternateLookup<ReadOnlySpan<char>>();
        foreach (var line in input.GetLinesAsSpans()) {
            var (cave1, cave2) = line.SplitSpan('-');
            if (!cavesLookup.TryGetValue(cave1, out var connected)) {
                connected = [];
                cavesLookup[cave1] = connected;
            }
            connected.Add(cave2.ToString());
            if (!cavesLookup.TryGetValue(cave2, out connected)) {
                connected = [];
                cavesLookup[cave2] = connected;
            }
            connected.Add(cave1.ToString());
        }
        var visitedSmall = new List<string>();
        return PathCount2("start", caves, visitedSmall, false);
    }
}
