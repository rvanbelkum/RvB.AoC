using RvB.Graphs;

namespace RvB.AoC2023;

public class Day25 : AoCDay {
    public override object Part1(PuzzleInput input) {
        long result = 0;

        var graph = new Graph<string>();
        foreach (var line in input.GetLinesAsSpans()) {
            var (c1, part1) = line.Split(": ");
            foreach (var other in part1.Split(" ")) {
                graph.AddEdge(c1.ToString(), other.ToString());
            }
        }

        int tries = 0;
        int cutCount;
        HashSet<string> s1, s2;
        do {
            (cutCount, s1, s2) = MinCutSolver<string>.SolveKarger(graph);
            tries += 1;
        } while (cutCount != 3);

        result = s1.Count * s2.Count;

        return (result, $"in {tries} tries");
    }

    public override object Part2(PuzzleInput input) {
        long result = 0;

        return result;
    }
}
