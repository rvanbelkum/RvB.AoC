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

    public (object? Result, long TimeInMs) DoPart1(PuzzleInput input, int benchmark) => DoPart("Part 1", input, Part1, benchmark);

    public (object? Result, long TimeInMs) DoPart2(PuzzleInput input, int benchmark) => DoPart("Part 2", input, Part2, benchmark);

    private static (object? Result, long TimeInMs) DoPart(string name, PuzzleInput input, Func<PuzzleInput, object?> part, int benchmark) {
        Display($"\t{name}", ConsoleColor.Yellow);
        object? result;
        long timing = long.MaxValue;
        do {
            GC.Collect();
            var stopWatch = Stopwatch.StartNew();
            result = part(input);
            stopWatch.Stop();         
            //timing = Math.Min(stopWatch.ElapsedTicks * 1000000 / Stopwatch.Frequency, timing);
            timing = Math.Min(stopWatch.ElapsedMilliseconds, timing);
            benchmark -= 1;
        } while (benchmark > 0);
        if (result is not null) {
            Display($"\tresult = {result}");
            //Display($"\tFinished in {timing}μs\r\n", ConsoleColor.Green);
            Display($"\tFinished in {timing}ms\r\n", ConsoleColor.Green);
            if (result is string strResult) {
                result = strResult.Replace(Environment.NewLine, "_");
            }
        }
        return (result, timing);
    }

    public virtual object? Part1(PuzzleInput input) => null;
    public virtual object? Part2(PuzzleInput input) => null;
}
