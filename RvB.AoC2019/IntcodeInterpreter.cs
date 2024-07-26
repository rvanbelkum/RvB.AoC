global using IntcodeInterpreter = RvB.AoC2019.IntcodeInterpreter<int>;
using System.Diagnostics.CodeAnalysis;
using System.Numerics;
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

    public readonly T[] Intcode;

    private int _currentAddress;
    private T _relativeBase = T.Zero;

    private Dictionary<int, T> _data = [];

    private readonly Channel<T>? _inputChannel;
    private readonly Channel<T>? _outputChannel;

    public Func<T>? Reader { get; set; }
    public Action<T>? Writer { get; set; }

    public ChannelWriter<T>? Input => _inputChannel?.Writer;

    public ChannelReader<T>? Output => _outputChannel?.Reader;

    private static T _2;
    private static T _3;
    private static T _10;
    private static T _100;

    static IntcodeInterpreter() {
        _2 = T.Parse("2", null);
        _3 = T.Parse("3", null);
        _10 = T.Parse("10", null);
        _100 = T.Parse("100", null);
    }

    public IntcodeInterpreter(T[] intcode, int startAddress = 0) {
        Intcode = (T[])intcode.Clone();
        _currentAddress = startAddress;
        _inputChannel = Channel.CreateBounded<T>(10);
        _outputChannel = Channel.CreateBounded<T>(10);
    }

    public IntcodeInterpreter(T[] intcode, Channel<T> inputChannel, Channel<T> outputChannel, int currentAddress = 0) {
        Intcode = (T[])intcode.Clone();
        _currentAddress = currentAddress;
        _inputChannel = inputChannel;
        _outputChannel = outputChannel;
    }

    public IntcodeInterpreter(T[] intcode, Func<T> reader, Action<T> writer, int currentAddress = 0) {
        Intcode = (T[])intcode.Clone();
        Reader = reader;
        Writer = writer;
        _currentAddress = currentAddress;
    }

    private async Task<T> ReadAsync(CancellationToken cancellationToken = default) {
        if (_inputChannel is not null)
            return await _inputChannel.Reader.ReadAsync(cancellationToken);
        if (Reader is not null)
            return Reader();
        throw new InvalidOperationException();
    }

    private async Task WriteAsync(T value, CancellationToken cancellationToken = default) {
        if (_outputChannel is not null) {
            await _outputChannel.Writer.WriteAsync(value, cancellationToken);
            return;
        }
        if (Writer is not null) {
            Writer(value);
            return;
        }
        throw new InvalidOperationException();
    }

    private void SetValue(T index, T value) {
        SetValue(int.CreateChecked(index), value);
    }

    private void SetValue(int index, T value) {
        if ((uint)index < (uint)Intcode.Length) {
            Intcode[index] = value;
            return;
        }
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        _data[index] = value;
    }

    private T GetValue(T index) {
        return GetValue(int.CreateChecked(index));
    }

    private T GetValue(int index) {
        if ((uint)index < (uint)Intcode.Length) {
            return Intcode[index];
        }
        ArgumentOutOfRangeException.ThrowIfNegative(index);
        if (_data.TryGetValue(index, out var data)) {
            return data;
        }
        return T.Zero;
    }

    public async Task ExecuteAsync(CancellationToken cancellationToken = default) {
        while (true) {
            var (q, opcode) = Math.DivRem(int.CreateChecked(Intcode[_currentAddress]), 100);
            var paramModes = new ParamMode[MAXPARAMS];
            int i = 0;
            while (i < paramModes.Length && q > 0) {
                (q, var r) = Math.DivRem(q, 10);
                paramModes[i++] = (ParamMode)r;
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
                    var read = await ReadAsync(cancellationToken);
                    SetParamValue(1, read);
                    _currentAddress += 2;
                    break;
                }
                case Opcode.WriteOutput: {
                    await WriteAsync(GetParamValue(1), cancellationToken);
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
                    _outputChannel?.Writer.Complete();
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

    public void Execute() {
        ExecuteAsync().GetAwaiter().GetResult();
    }
}
