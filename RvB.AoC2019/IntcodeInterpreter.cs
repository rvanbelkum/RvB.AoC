global using IntcodeInterpreter = RvB.AoC2019.IntcodeInterpreter<int>;
using System.Numerics;
using System.Threading;
using System.Threading.Channels;

namespace RvB.AoC2019;

internal class IntcodeInterpreter<T> where T : struct, INumber<T> {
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

    private readonly T[] _intcode;
    private readonly Dictionary<int, T> _data = [];
    private int _currentAddress;
    private T _relativeBase = T.Zero;

    public T GetIntcode(int index) => GetValue(index);

    public IntcodeInterpreter(T[] intcode, int startAddress = 0) {
        _intcode = (T[])intcode.Clone();
        _currentAddress = startAddress;
    }

    public Task ExecuteAsync(ChannelReader<T> input, ChannelWriter<T> output, CancellationToken cancellationToken = default) {
        return ExecuteAsync(input, output, null, null, cancellationToken);
    }

    public void Execute(Func<CancellationToken, T>? input = null, Action<T, CancellationToken>? output = null, CancellationToken cancellationToken = default) {
        ExecuteAsync(null, null, input, output, cancellationToken).GetAwaiter().GetResult();
    }

    private static ValueTask<T> ReadAsync(ChannelReader<T>? inputAsync, Func<CancellationToken, T>? input, CancellationToken cancellationToken) {
        if (input is not null)
            return ValueTask.FromResult(input(cancellationToken));
        if (inputAsync is not null)
            return inputAsync.ReadAsync(cancellationToken);
        throw new InvalidOperationException();
    }

    private static ValueTask WriteAsync(T value, ChannelWriter<T>? outputAsync, Action<T, CancellationToken>? output, CancellationToken cancellationToken) {
        if (output is not null) {
            output(value, cancellationToken);
            return ValueTask.CompletedTask;
        }
        if (outputAsync is not null) {
            return outputAsync.WriteAsync(value, cancellationToken);
        }
        return ValueTask.CompletedTask;
    }

    private void SetValue(T index, T value) {
        SetValue(int.CreateChecked(index), value);
    }

    private void SetValue(int index, T value) {
        if ((uint)index < (uint)_intcode.Length) {
            _intcode[index] = value;
            return;
        }
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        _data[index] = value;
    }

    private T GetValue(T index) {
        return GetValue(int.CreateChecked(index));
    }

    private T GetValue(int index) {
        if ((uint)index < (uint)_intcode.Length) {
            return _intcode[index];
        }
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        if (_data.TryGetValue(index, out var data)) {
            return data;
        }
        return T.Zero;
    }

    private async Task ExecuteAsync(ChannelReader<T>? inputAsync, ChannelWriter<T>? outputAsync, Func<CancellationToken, T>? input, Action<T, CancellationToken>? output, CancellationToken cancellationToken = default) {
        while (!cancellationToken.IsCancellationRequested) {
            var (modes, opcode) = Math.DivRem(int.CreateChecked(_intcode[_currentAddress]), 100);
            var paramModes = new ParamMode[MAXPARAMS];
            int i = 0;
            while (i < paramModes.Length && modes > 0) {
                (modes, var paramMode) = Math.DivRem(modes, 10);
                paramModes[i++] = (ParamMode)paramMode;
            }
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
                    var read = await IntcodeInterpreter<T>.ReadAsync(inputAsync, input, cancellationToken);
                    SetParamValue(1, read);
                    _currentAddress += 2;
                    break;
                }
                case Opcode.WriteOutput: {
                    await IntcodeInterpreter<T>.WriteAsync(GetParamValue(1), outputAsync, output, cancellationToken);
                    _currentAddress += 2;
                    break;
                }
                case Opcode.JumpIfTrue: {
                    if (GetParamValue(1) != T.Zero) {
                        _currentAddress = int.CreateChecked(GetParamValue(2));
                    } else {
                        _currentAddress += 3;
                    }
                    break;
                }
                case Opcode.JumpIfFalse: {
                    if (GetParamValue(1) == T.Zero) {
                        _currentAddress = int.CreateChecked(GetParamValue(2));
                    } else {
                        _currentAddress += 3;
                    }
                    break;
                }
                case Opcode.LessThan: {
                    if (GetParamValue(1) < GetParamValue(2)) {
                        SetParamValue(3, T.One);
                    } else {
                        SetParamValue(3, T.Zero);
                    }
                    _currentAddress += 4;
                    break;
                }
                case Opcode.Equals: {
                    if (GetParamValue(1) == GetParamValue(2)) {
                        SetParamValue(3, T.One);
                    } else {
                        SetParamValue(3, T.Zero);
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
                    return;
                default:
                    throw new Exception();
            }

            void SetParamValue(int index, T value) {
                switch (paramModes[index - 1]) {
                    case ParamMode.Positional:
                        SetValue(GetValue(_currentAddress + index), value);
                        break;
                    case ParamMode.Relative:
                        SetValue(GetValue(_currentAddress + index) + _relativeBase, value);
                        break;
                    default:
                        throw new Exception();
                }
            }
            T GetParamValue(int index) {
                return paramModes[index - 1] switch {
                    ParamMode.Positional => GetValue(GetValue(_currentAddress + index)),
                    ParamMode.Relative => GetValue(GetValue(_currentAddress + index) + _relativeBase),
                    ParamMode.Immediate => GetValue(_currentAddress + index),
                    _ => throw new Exception()
                };
            }
        }
    }

}
