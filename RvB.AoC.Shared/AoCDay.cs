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

    public (object? Result, long TimeInMs) DoPart1(PuzzleInput input) => DoPart("Part 1", input, Part1);

    public (object? Result, long TimeInMs) DoPart2(PuzzleInput input) => DoPart("Part 2", input, Part2);

    private static (object? Result, long TimeInMs) DoPart(string name, PuzzleInput input, Func<PuzzleInput, object?> part) {
        Display($"\t{name}", ConsoleColor.Yellow);
        GC.Collect();
        var stopWatch = Stopwatch.StartNew();
        var result = part(input);
        stopWatch.Stop();
        if (result is not null) {
            Display($"\tresult = {result}");
            Display($"\tFinished in {stopWatch.ElapsedMilliseconds}ms\r\n", ConsoleColor.Green);
            if (result is string strResult) {
                result = strResult.Replace(Environment.NewLine, "_");
            }
        }
        return (result, stopWatch.ElapsedMilliseconds);
    }

    public virtual object? Part1(PuzzleInput input) => null;
    public virtual object? Part2(PuzzleInput input) => null;
}
