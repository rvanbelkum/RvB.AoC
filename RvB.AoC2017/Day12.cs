namespace RvB.AoC2017;

public class Day12 : AoCDay {
    private static Dictionary<int, HashSet<int>> ProcessInput(PuzzleInput input) {
        Dictionary<int, HashSet<int>> pipes = [];
        foreach (var item in input.GetLinesAsSpans()) {
            var (source, targets) = item.SplitSpan(" <-> ");
            var iSource = int.Parse(source);
            foreach (var target in targets.SplitSpan(", ")) {
                var iTarget = int.Parse(target);
                pipes.AddOrUpdate(iSource, iTarget);
                pipes.AddOrUpdate(iTarget, iSource);
            }
        }
        return pipes;
    }

    public override object? Part1(PuzzleInput input) {
        var pipes = ProcessInput(input);

        HashSet<int> reachable = [];
        Queue<int> toProcess = [];
        toProcess.Enqueue(0);
        while (toProcess.TryDequeue(out var pipe)) {
            if (!reachable.Add(pipe))
                continue;
            foreach (var r in pipes[pipe]) {
                toProcess.Enqueue(r);
            }
        }
        return reachable.Count;
    }

    public override object? Part2(PuzzleInput input) {
        var pipes = ProcessInput(input);

        int groupCount = 0;
        while (pipes.Count > 0) {
            groupCount += 1;
            HashSet<int> reachable = [];
            Queue<int> toProcess = [];
            toProcess.Enqueue(pipes.Keys.First());
            while (toProcess.TryDequeue(out var pipe)) {
                if (!reachable.Add(pipe))
                    continue;
                foreach (var r in pipes[pipe]) {
                    toProcess.Enqueue(r);
                }
                pipes.Remove(pipe);
            }
        }
        return groupCount;
    }
}
