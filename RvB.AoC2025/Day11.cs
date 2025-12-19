namespace RvB.AoC2025;

public class Day11 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        Dictionary<StringRange, StringRange[]> outputMap = [];
        foreach (var line in input.GetLines()) {
            var (from, output) = line.Split(": ");
            var targets = output.Split(' ').ToArray();
            outputMap[from] = targets;
        }
        var queue = new Queue<StringRange>();
        queue.Enqueue(new("you"));
        var pathCount = 0;
        while (queue.TryDequeue(out var device)) {
            foreach (var output in outputMap[device]) {
                if (output == "out") {
                    pathCount += 1;
                } else {
                    queue.Enqueue(output);
                }
            }
        }
        return pathCount;
    }

    public override object? Part2(PuzzleInput input) {
        Dictionary<StringRange, StringRange[]> outputMap = [];
        foreach (var line in input.GetLines()) {
            var (from, output) = line.Split(": ");
            var targets = output.Split(' ').ToArray();
            outputMap[from] = targets;
        }
        var dac = 1;
        var fft = 2;

        Dictionary<(StringRange, int), long> pathCounts = [];
        return FindPaths(new("svr"), 0);

        long FindPaths(StringRange device, int flags) {
            if (pathCounts.TryGetValue((device, flags), out var count))
                return count;
            count = 0;
            foreach (var output in outputMap[device]) {
                if (output == "out") {
                    if (flags == (dac | fft)) {
                        count += 1;
                    }
                } else {
                    var f = flags;
                    if (output == "dac") {
                        f |= dac;
                    }
                    if (output == "fft") {
                        f |= fft;
                    }
                    count += FindPaths(output, f);
                }
            }
            pathCounts[(device, flags)] = count;
            return count;
        }
    }
}
