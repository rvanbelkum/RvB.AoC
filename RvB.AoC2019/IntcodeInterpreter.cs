using System.Text;
using System.Threading.Channels;

namespace RvB.AoC2019;

public enum IntcodeResult {
    Finished,
    Cancelled,
    InputRequested,
    OutputProvided
}

internal class IntcodeInterpreter {
    enum ParamMode {
        Positional,
        Immediate,
        Relative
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
        AdjustRelativeBase,
        Halt = 99
    }

    const int MAXPARAMS = 3;

    private long[] _intcode;
    private readonly Queue<long> _inputBuffer = [];
    private readonly Queue<long> _outputBuffer = [];
    private Dictionary<long, long> _data = [];

    private long _currentAddress;
    private long _relativeBase = 0;
    Func<int, long, bool>? _bufferedOutputCondition = null;

    internal class State {
        public required long[] Intcode;
        public required Dictionary<long, long> Data;
        public required long Address;
        public required long Base;
    }

    public State SaveState() {
        Debug.Assert(_inputBuffer.Count == 0 && _outputBuffer.Count == 0);
        return new() { Intcode = (long[])_intcode.Clone(), Data = new(_data), Address = _currentAddress, Base = _relativeBase };
    }

    public void RestoreState(State state) {
        Debug.Assert(_inputBuffer.Count == 0 && _outputBuffer.Count == 0);
        _intcode = (long[])state.Intcode.Clone();
        _data = new(state.Data);
        _currentAddress = state.Address;
        _relativeBase = state.Base;
    }

    public long GetIntcode(int index) => GetValue(index);

    public IntcodeInterpreter(long[] intcode, int startAddress = 0) {
        _intcode = (long[])intcode.Clone();
        _currentAddress = startAddress;
    }

    public Task<IntcodeResult> ExecuteAsync(ChannelReader<long> input, ChannelWriter<long> output, CancellationToken cancellationToken = default) {
        return ExecuteAsync(input, output, null, null, cancellationToken);
    }

    public IntcodeResult Execute(Func<CancellationToken, long>? input = null, Action<long, CancellationToken>? output = null, CancellationToken cancellationToken = default) {
        return ExecuteAsync(null, null, input, output, cancellationToken).GetAwaiter().GetResult();
    }

    public IntcodeResult Execute(int outputBufferSize, CancellationToken cancellationToken = default) {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(outputBufferSize, nameof(outputBufferSize));
        return Execute((count, lastItem) => count == outputBufferSize, cancellationToken);
    }

    public IntcodeResult Execute(Func<int, long, bool> bufferedOutputCondition, CancellationToken cancellationToken = default) {
        _bufferedOutputCondition = bufferedOutputCondition;
        return ExecuteAsync(null, null, null, null, cancellationToken).GetAwaiter().GetResult();
    }

    public void AddInput(IEnumerable<long> input) {
        foreach (var item in input)
            _inputBuffer.Enqueue(item);
    }

    public void AddInput(long input) {
        _inputBuffer.Enqueue(input);
    }

    public long GetOutput() {
        if (_outputBuffer.TryDequeue(out var item))
            return item;
        throw new Exception("Not output available");
    }

    public string GetOutputAsText() {
        var text = new StringBuilder();
        while (_outputBuffer.TryDequeue(out var item))
            text.Append((char)item);
        return text.ToString();
    }

    private ValueTask<long> ReadAsync(ChannelReader<long>? inputAsync, Func<CancellationToken, long>? input, CancellationToken cancellationToken) {
        if (_inputBuffer.TryDequeue(out var item)) {
            return ValueTask.FromResult(item);
        }
        if (input is not null)
            return ValueTask.FromResult(input(cancellationToken));
        if (inputAsync is not null)
            return inputAsync.ReadAsync(cancellationToken);
        throw new InvalidOperationException();
    }

    private ValueTask WriteAsync(long value, ChannelWriter<long>? outputAsync, Action<long, CancellationToken>? output, CancellationToken cancellationToken) {
        if (output is not null) {
            output(value, cancellationToken);
            return ValueTask.CompletedTask;
        }
        if (outputAsync is not null) {
            return outputAsync.WriteAsync(value, cancellationToken);
        }
        _outputBuffer.Enqueue(value);
        return ValueTask.CompletedTask;
    }

    private void SetValue(long index, long value) {
        if ((uint)index < (uint)_intcode.Length) {
            _intcode[index] = value;
            return;
        }
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        _data[index] = value;
    }

    private long GetValue(long index) {
        if ((uint)index < (uint)_intcode.Length) {
            return _intcode[index];
        }
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        if (_data.TryGetValue(index, out var data)) {
            return data;
        }
        return 0;
    }

    private static readonly ParamMode[][] s_paramModes = new ParamMode[223][];

    static IntcodeInterpreter() {
        for (var p1 = 0; p1 <= 2; p1 += 1) {
            for (var p2 = 0; p2 <= 2; p2 += 1) {
                for (var p3 = 0; p3 <= 2; p3 += 2) {
                    s_paramModes[p3 * 100 + p2 * 10 + p1] = [(ParamMode)p1, (ParamMode)p2, (ParamMode)p3];
                }
            }
        }
    }

    private async Task<IntcodeResult> ExecuteAsync(ChannelReader<long>? inputAsync, ChannelWriter<long>? outputAsync, Func<CancellationToken, long>? input, Action<long, CancellationToken>? output, CancellationToken cancellationToken = default) {
        while (!cancellationToken.IsCancellationRequested) {
            var (modes, opcode) = Math.DivRem(_intcode[_currentAddress], 100);
            var paramModes = s_paramModes[modes];
            switch ((Opcode)opcode) {
                case Opcode.Add: {
                    SetParamValue(3, GetParamValue(1) + GetParamValue(2));
                    _currentAddress += 4;
                    break;
                }
                case Opcode.Multiply: {
                    SetParamValue(3, GetParamValue(1) * GetParamValue(2));
                    _currentAddress += 4;
                    break;
                }
                case Opcode.ReadInput: {
                    if (inputAsync is null && input == null && _inputBuffer.Count == 0) {
                        return IntcodeResult.InputRequested;
                    }
                    var read = await ReadAsync(inputAsync, input, cancellationToken);
                    SetParamValue(1, read);
                    _currentAddress += 2;
                    break;
                }
                case Opcode.WriteOutput: {
                    var outputValue = GetParamValue(1);
                    await WriteAsync(outputValue, outputAsync, output, cancellationToken);
                    _currentAddress += 2;
                    if (outputAsync is null && output is null) {
                        if (_bufferedOutputCondition is not null) {
                            if (_bufferedOutputCondition(_outputBuffer.Count, outputValue)) {
                                return IntcodeResult.OutputProvided;
                            }
                        } else {
                            return IntcodeResult.OutputProvided;
                        }
                    }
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
                        SetParamValue(3, 1);
                    } else {
                        SetParamValue(3, 0);
                    }
                    _currentAddress += 4;
                    break;
                }
                case Opcode.Equals: {
                    if (GetParamValue(1) == GetParamValue(2)) {
                        SetParamValue(3, 1);
                    } else {
                        SetParamValue(3, 0);
                    }
                    _currentAddress += 4;
                    break;
                }
                case Opcode.AdjustRelativeBase: {
                    _relativeBase += GetParamValue(1);
                    _currentAddress += 2;
                    break;
                }
                case Opcode.Halt:
                    outputAsync?.Complete();
                    return IntcodeResult.Finished;
                default:
                    throw new Exception($"Invalid opcode: {opcode}");
            }

            void SetParamValue(int index, long value) {
                switch (paramModes[index - 1]) {
                    case ParamMode.Positional:
                        SetValue(GetValue(_currentAddress + index), value);
                        break;
                    case ParamMode.Relative:
                        SetValue(GetValue(_currentAddress + index) + _relativeBase, value);
                        break;
                    default:
                        throw new Exception($"Invalid paramter mode: {paramModes[index - 1]}");
                }
            }
            long GetParamValue(int index) {
                return paramModes[index - 1] switch {
                    ParamMode.Positional => GetValue(GetValue(_currentAddress + index)),
                    ParamMode.Relative => GetValue(GetValue(_currentAddress + index) + _relativeBase),
                    ParamMode.Immediate => GetValue(_currentAddress + index),
                    _ => throw new Exception($"Invalid paramter mode: {paramModes[index - 1]}")
                };
            }
        }
        return IntcodeResult.Cancelled;
    }
}
