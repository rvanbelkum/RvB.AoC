using System.Collections.Concurrent;
using System.Net;
using System.Threading;

namespace RvB.AoC2019;

public class Day23 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var code = input.AsSpan().Split(",").ToNumberArray<long>();

        const int CompCount = 50;

        long result = 0;

        var cancellationSource = new CancellationTokenSource();
        var computers = new IntcodeInterpreter[CompCount];
        var queues = new ConcurrentQueue<(long X, long Y)>[CompCount];
        for (var compId = 0; compId < CompCount; compId += 1) {
            queues[compId] = new();
            computers[compId] = new IntcodeInterpreter(code);
            computers[compId].AddInput(compId);
        }
        bool finished = false;
        while (!finished) {
            for (var compId = 0; compId < CompCount; compId += 1) {
                var intcodeResult = computers[compId].Execute((count, _) => count == 3, cancellationSource.Token);
                switch (intcodeResult) {
                    case IntcodeResult.InputRequested: {
                            if (queues[compId].TryDequeue(out var item)) {
                                computers[compId].AddInput(item.X);
                                computers[compId].AddInput(item.Y);
                            } else {
                                computers[compId].AddInput(-1);
                            }
                            break;
                        }
                    case IntcodeResult.OutputProvided: {
                            var destCompId = computers[compId].GetOutput();
                            var x = computers[compId].GetOutput();
                            var y = computers[compId].GetOutput();
                            if (destCompId == 255) {
                                result = y;
                                cancellationSource.Cancel();
                            } else {
                                queues[destCompId].Enqueue((x, y));
                            }
                            break;
                        }
                    case IntcodeResult.Finished:
                    case IntcodeResult.Cancelled:
                        finished = true;
                        break;
                }
                if (finished)
                    break;
            }
        }
        return result;
    }

    class Nic {
        private readonly Network _network;
        private readonly int _address;
        private readonly CancellationToken _cancellationToken;
        private readonly IntcodeInterpreter _comp;
        private int _idleCount = 0;

        public Queue<(long X, long Y)> InputQueue { get; set; } = [];

        public Nic(Network network, long[] code, int address, CancellationToken cancellationToken) {
            _comp = new IntcodeInterpreter(code);
            _comp.AddInput(address);
            _network = network;
            _address = address;
            _cancellationToken = cancellationToken;
        }

        public void Execute() {
            var intcodeResult = _comp.Execute((count, _) => count == 3, _cancellationToken);
            switch (intcodeResult) {
                case IntcodeResult.InputRequested: {
                        if (InputQueue.TryDequeue(out var item)) {
                            _comp.AddInput(item.X);
                            _comp.AddInput(item.Y);
                            _idleCount = 0;
                        } else {
                            _comp.AddInput(-1);
                            _idleCount += 1;
                        }
                        _network.ReportIdleCount(_address, _idleCount);
                        break;
                    }
                case IntcodeResult.OutputProvided: {
                        var destCompId = (int)_comp.GetOutput();
                        var x = _comp.GetOutput();
                        var y = _comp.GetOutput();
                        _network.Post(destCompId, x, y);
                        break;
                    }
                case IntcodeResult.Finished:
                case IntcodeResult.Cancelled:
                    break;
            }
        }

        public void Post(long x, long y) {
            InputQueue.Enqueue((x, y));
        }
    }

    class Network {
        const int NICS = 50;
        private readonly CancellationTokenSource _tokenSource;

        private readonly Nic[] _nics = new Nic[NICS];
        private readonly int[] _idles = new int[NICS];
        private bool _hasWakeUp = false;
        private (long X, long Y) _wakeUp = (0, 0);
        private bool _hasPreviousWakeUp = false;
        private (long X, long Y) _previousWakeUp = (0, 0);
        private long _result = 0;

        public Network(long[] code, CancellationTokenSource tokenSource) {
            for (var nic = 0; nic < NICS; nic += 1) {
                _nics[nic] = new(this, code, nic, tokenSource.Token);
            }
            _tokenSource = tokenSource;
        }

        public void ReportIdleCount(int nic, int idleCount) {
            if (_tokenSource.IsCancellationRequested)
                return;
            _idles[nic] = idleCount;
            if (idleCount > 0 && _hasWakeUp && _idles.All(i => i > 0)) {
                if (_hasPreviousWakeUp && _wakeUp.Y == _previousWakeUp.Y) {
                    _result = _wakeUp.Y;
                    _tokenSource.Cancel();
                    return;
                }
                _nics[0].Post(_wakeUp.X, _wakeUp.Y);
                _previousWakeUp = _wakeUp;
                _hasPreviousWakeUp = true;
                _hasWakeUp = false;
            }
        }

        public void Post(int dest, long x, long y) {
            if (dest < NICS) {
                _nics[dest].Post(x, y);
            } else if (dest == 255) {
                _wakeUp = (x, y);
                _hasWakeUp = true;
            }
        }

        public long Start() {
            while (!_tokenSource.IsCancellationRequested) {
                foreach (var nic in _nics) {
                    nic.Execute();
                }
            }
            return _result;
        }
    }

    public override object? Part2(PuzzleInput input) {
        var code = input.AsSpan().Split(",").ToNumberArray<long>();
        var cancellationSource = new CancellationTokenSource();
        var network = new Network(code, cancellationSource);
        var result = network.Start();
        return result;
    }
}
