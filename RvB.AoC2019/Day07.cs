using RvB.Collections;
using System.Threading.Channels;

namespace RvB.AoC2019;

public class Day07 : AoCDay {
    class IntcodeInterpreter {
        enum ParamMode {
            Positional,
            Immediate
        }

        enum Opcode {
            Add = 1,
            Multiply,
            ReadInput,
            WriteOutput,
            JumpIfTrue,
            JumpIfFalse,
            LessThan,
            Equals,
            Halt = 99
        }

        const int MAXPARAMS = 3;

        public readonly int[] Intcode;
        private int _currentAddress;

        private readonly Channel<int> _inputChannel;
        private readonly Channel<int> _outputChannel;

        public ChannelWriter<int> Input => _inputChannel.Writer;

        public ChannelReader<int> Output => _outputChannel.Reader;

        public IntcodeInterpreter(int[] intcode, int startAddress = 0) {
            Intcode = (int[])intcode.Clone();
            _currentAddress = startAddress;
            _inputChannel = Channel.CreateBounded<int>(10);
            _outputChannel = Channel.CreateBounded<int>(10);
        }

        public IntcodeInterpreter(int[] intcode, int currentAddress, Channel<int> inputChannel, Channel<int> outputChannel) {
            Intcode = intcode;
            _currentAddress = currentAddress;
            _inputChannel = inputChannel;
            _outputChannel = outputChannel;
        }

        private async Task<int> ReadAsync(CancellationToken cancellationToken = default)
            => await _inputChannel.Reader.ReadAsync(cancellationToken);

        private async Task WriteAsync(int value, CancellationToken cancellationToken = default)
            => await _outputChannel.Writer.WriteAsync(value, cancellationToken);

        public async Task ExecuteAsync(CancellationToken cancellationToken = default) {
            while (true) {
                var (q, opcode) = Math.DivRem(Intcode[_currentAddress], 100);
                var paramModes = new ParamMode[MAXPARAMS];
                int i = 0;
                while (i < paramModes.Length && q > 0) {
                    (q, var r) = Math.DivRem(q, 10);
                    paramModes[i++] = (ParamMode)(r % 2);
                }
                switch ((Opcode)opcode) {
                    case Opcode.Add: {
                        Intcode[Intcode[_currentAddress + 3]] = GetParamValue(1) + GetParamValue(2);
                        _currentAddress += 4;
                        break;
                    }
                    case Opcode.Multiply: {
                        Intcode[Intcode[_currentAddress + 3]] = GetParamValue(1) * GetParamValue(2);
                        _currentAddress += 4;
                        break;
                    }
                    case Opcode.ReadInput: {
                        Intcode[Intcode[_currentAddress + 1]] = await ReadAsync(cancellationToken);
                        _currentAddress += 2;
                        break;
                    }
                    case Opcode.WriteOutput: {
                        await WriteAsync(GetParamValue(1), cancellationToken);
                        _currentAddress += 2;
                        break;
                    }
                    case Opcode.JumpIfTrue: {
                        if (GetParamValue(1) != 0) {
                            _currentAddress = GetParamValue(2);
                        } else {
                            _currentAddress += 3;
                        }
                        break;
                    }
                    case Opcode.JumpIfFalse: {
                        if (GetParamValue(1) == 0) {
                            _currentAddress = GetParamValue(2);
                        } else {
                            _currentAddress += 3;
                        }
                        break;
                    }
                    case Opcode.LessThan: {
                        if (GetParamValue(1) < GetParamValue(2)) {
                            Intcode[Intcode[_currentAddress + 3]] = 1;
                        } else {
                            Intcode[Intcode[_currentAddress + 3]] = 0;
                        }
                        _currentAddress += 4;
                        break;
                    }
                    case Opcode.Equals: {
                        if (GetParamValue(1) == GetParamValue(2)) {
                            Intcode[Intcode[_currentAddress + 3]] = 1;
                        } else {
                            Intcode[Intcode[_currentAddress + 3]] = 0;
                        }
                        _currentAddress += 4;
                        break;
                    }
                    case Opcode.Halt:
                        _outputChannel.Writer.Complete();
                        return;
                    default:
                        throw new Exception();
                }
                int GetParamValue(int index) {
                    ParamMode mode = paramModes[index - 1];
                    if (mode == ParamMode.Positional)
                        return Intcode[Intcode[_currentAddress + index]];
                    return Intcode[_currentAddress + index];
                }
            }
        }

        public void Execute() {
            ExecuteAsync().GetAwaiter().GetResult();
        }
    }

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
