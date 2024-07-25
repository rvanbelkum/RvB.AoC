using RvB.Collections;
using System.Threading.Channels;

namespace RvB.AoC2019;

public class Day07 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var code = input.AsSpan().Split(",").ToNumberArray<int>();

        int maxSignal = int.MinValue;
        foreach (var phaseSettings in SetsV2.SubsetsOrderSensitive([0, 1, 2, 3, 4], 5)) {
            var ampInputOutput = 0;
            for (var amp = 0; amp < 5; ++amp) {
                var comp = new IntcodeInterpreter(code, 0);
                comp.Input.TryWrite(phaseSettings[amp]);
                comp.Input.TryWrite(ampInputOutput);
                comp.Execute();
                comp.Output.TryRead(out ampInputOutput);
            }
            maxSignal = Math.Max(maxSignal, ampInputOutput);
        }
        return maxSignal;
    }

    public override object? Part2(PuzzleInput input) {
        var code = input.AsSpan().Split(",").ToNumberArray<int>();

        int maxSignal = int.MinValue;
        foreach (var phaseSettings in SetsV2.SubsetsOrderSensitive([5, 6, 7, 8, 9], 5)) {
            var amps = new IntcodeInterpreter[5];
            var channels = new Channel<int>[5];
            for (var amp = 0; amp < 5; ++amp) {
                channels[amp] = Channel.CreateBounded<int>(10);
            }
            for (var amp = 0; amp < 5; ++amp) {
                amps[amp] = new IntcodeInterpreter(code, 0, channels[amp], channels[(amp + 1) % 5]);
                amps[amp].Input.TryWrite(phaseSettings[amp]);
            }

            amps[0].Input.TryWrite(0);

            Task[] tasks = new Task[5];
            for (var amp = 0; amp < 5; ++amp) {
                tasks[amp] = amps[amp].ExecuteAsync();
            }
            Task.WaitAll(tasks);

            amps[^1].Output.TryRead(out var signal);
            maxSignal = Math.Max(maxSignal, signal);
        }
        return maxSignal;
    }
}
