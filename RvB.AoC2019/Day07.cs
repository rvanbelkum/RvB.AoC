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
                int read = 0;
                int phaseSettingsAmp = phaseSettings[amp];
                var comp = new IntcodeInterpreter(code, Reader, Writer);
                comp.Execute();

                int Reader() {
                    if (read == 0) {
                        read += 1;
                        return phaseSettingsAmp;
                    }
                    return ampInputOutput;
                }
                void Writer(int value) => ampInputOutput = value;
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
                amps[amp] = new IntcodeInterpreter(code, channels[amp], channels[(amp + 1) % 5]);
                channels[amp].Writer.TryWrite(phaseSettings[amp]);
            }

            channels[0].Writer.TryWrite(0);

            Task[] tasks = new Task[5];
            for (var amp = 0; amp < 5; ++amp) {
                tasks[amp] = amps[amp].ExecuteAsync();
            }
            Task.WaitAll(tasks);

            channels[0].Reader.TryRead(out var signal);
            maxSignal = Math.Max(maxSignal, signal);
        }
        return maxSignal;
    }
}
