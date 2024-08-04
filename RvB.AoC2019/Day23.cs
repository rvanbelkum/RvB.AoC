using System.Collections.Concurrent;

namespace RvB.AoC2019;

public class Day23 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var code = input.AsSpan().Split(",").ToNumberArray<long>();

        const int CompCount = 50;

        long result = 0;

        var cancellationSource = new CancellationTokenSource();
        var computers = new IntcodeInterpreter<long>[CompCount];
        var queues = new ConcurrentQueue<(long X, long Y)>[CompCount];
        var initialized = new bool[CompCount];
        var readerState = new int[CompCount];
        var writerState = new int[CompCount];
        var writerCache = new (int CompId, long X)[CompCount];
        var threads = new Thread[CompCount];
        for (var compId = 0; compId < CompCount; compId += 1) {
            queues[compId] = new();
            computers[compId] = new IntcodeInterpreter<long>(code);
            var address = compId;
            threads[compId] = new Thread(() => computers[address].Execute(c => Reader(address), (v, c) => Writer(address, v, c), cancellationSource.Token));
        }
        for (var compId = 0; compId < CompCount; compId += 1) {
            threads[compId].Start();
        }
        foreach (var thread in threads) {
            thread.Join();
        }
        return result;

        long Reader(int compId) {
            if (!initialized[compId]) {
                initialized[compId] = true;
                return compId;
            }
            var state = readerState[compId];
            if (state == 0) {
                if (queues[compId].TryPeek(out var item)) {
                    readerState[compId] = 1;
                    return item.X;
                }
            } else {
                if (queues[compId].TryDequeue(out var item)) {
                    readerState[compId] = 0;
                    //Console.WriteLine($"{compId} received ({item.X}, {item.Y})");
                    return item.Y;
                }
            }
            return -1;
        }
        void Writer(int compId, long value, CancellationToken cancellationToken) {
            var state = writerState[compId];
            if (state == 0) {
                writerCache[compId] = (int.CreateChecked(value), 0);
            } else if (state == 1) {
                writerCache[compId] = (writerCache[compId].CompId, value);
            } else {
                var destCompId = writerCache[compId].CompId;
                if (destCompId < queues.Length) {
                    queues[destCompId].Enqueue((writerCache[compId].X, value));
                    //Console.WriteLine($"{compId} sent to {destCompId} ({writerCache[compId].X}, {value})");
                } else if (destCompId == 255) {
                    result = value;
                    cancellationSource.Cancel();
                }
            }
            writerState[compId] = (state + 1) % 3;
        }
    }

    class Nic {
        private bool _initialized;
        private readonly Network _network;
        private readonly object _lock = new();
        private int _address;
        private int _idleCount = 0;

        public ConcurrentQueue<long> InputQueue { get; set; } = [];

        public Queue<long> OutputQueue { get; set; } = [];

        public Thread Thread { get; }

        public Nic(Network network, long[] code, int address, CancellationToken cancellationToken) {
            _initialized = false;
            var comp = new IntcodeInterpreter<long>(code);
            Thread = new Thread(() => comp.Execute(Reader, Writer, cancellationToken));
            _network = network;
            _address = address;
        }

        public void Start() => Thread.Start();

        public void Post(long x, long y) {
            lock (_lock) {
                InputQueue.Enqueue(x);
                InputQueue.Enqueue(y);
            }
        }

        private long Reader(CancellationToken token) {
            if (!_initialized) {
                _initialized = true;
                return _address;
            }
            lock (_lock) {
                if (InputQueue.TryDequeue(out var value)) {
                    _idleCount = 0;
                    _network.ReportIdleCount(_address, _idleCount);
                    return value;
                }
            }
            _idleCount += 1;
            _network.ReportIdleCount(_address, _idleCount);
            return -1;
        }

        private void Writer(long value, CancellationToken token) {
            //_idleCount = 0;
            //_network.ReportIdleCount(_address, _idleCount);
            if (OutputQueue.Count < 2) {
                OutputQueue.Enqueue(value);
                return;
            }
            var dest = OutputQueue.Dequeue();
            var x = OutputQueue.Dequeue();
            var y = value;
            _network.Post(int.CreateChecked(dest), x, y);
        }
    }

    class Network {
        const int NICS = 50;
        private readonly CancellationTokenSource _tokenSource;
        private object _lock = new();

        private Nic[] _nics = new Nic[NICS];
        private int[] _idles = new int[NICS];
        private bool _hasWakeUp = false;
        private (long X, long Y) _wakeUp = (0, 0);
        private bool _hasPreviousWakeUp = false;
        private (long X, long Y) _previousWakeUp = (0, 0);
        private long _result = 0;
        private bool _finished = false;

        public Network(long[] code, CancellationTokenSource tokenSource) {
            for (var nic = 0; nic < NICS; nic += 1) {
                _nics[nic] = new(this, code, nic, tokenSource.Token);
            }
            _tokenSource = tokenSource;
        }

        public void ReportIdleCount(int nic, int idleCount) {
            lock (_lock) {
                if (_finished)
                    return;
                _idles[nic] = idleCount;
                if (idleCount > 0 && _hasWakeUp) {
                    if (_idles.All(i => i > 100)) {
                        if (_hasPreviousWakeUp && _wakeUp.Y == _previousWakeUp.Y) {
                            _finished = true;
                            _result = _wakeUp.Y;
                            _tokenSource.Cancel();
                        }
                        _nics[0].Post(_wakeUp.X, _wakeUp.Y);
                        _previousWakeUp = _wakeUp;
                        _hasPreviousWakeUp = true;
                        _hasWakeUp = false;
                    }
                }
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
            foreach (var nic in _nics) {
                nic.Start();
            }
            foreach (var nic in _nics) {
                nic.Thread.Join();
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
