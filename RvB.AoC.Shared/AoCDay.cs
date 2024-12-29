#pragma warning disable IDE0005

#pragma warning restore IDE0005
using System.Diagnostics;
using System.Reflection;
using static RvB.AoC.Shared.Utils;

namespace RvB.AoC.Shared;

public enum HandleOutput {
    None,
    Save,
    Validate
}

public class AoCDay {
    public HandleOutput HandleOutput { get; set; } = Shared.HandleOutput.Validate;

    public (object? Result, long TimeInMs) DoPart1(PuzzleInput input, bool microSeconds, int benchmark) => DoPart("Part 1", input, Part1, microSeconds, benchmark);

    public (object? Result, long TimeInMs) DoPart2(PuzzleInput input, bool microSeconds, int benchmark) => DoPart("Part 2", input, Part2, microSeconds, benchmark);

    private static (object? Result, long TimeInMs) DoPart(string name, PuzzleInput input, Func<PuzzleInput, object?> part, bool microSeconds, int benchmark) {
        Display($"\t{name}", ConsoleColor.Yellow);
        object? result = null;
        var timing = Benchmark.BenchmarkTime(() => result = part(input), benchmark, Benchmark.Measure.Min);
        if (!microSeconds) {
            timing /= 1000;
        }
        if (result is not null) {
            var metric = microSeconds ? "μs" : "ms";
            Display($"\tresult = {result}");
            Display($"\tFinished in {timing}{metric}\r\n", ConsoleColor.Green);
            if (result is string strResult) {
                result = strResult.Replace(Environment.NewLine, "_");
            }
        }
        return (result, timing);
    }


    public virtual object? Part1(PuzzleInput input) => null;
    public virtual object? Part2(PuzzleInput input) => null;
}
