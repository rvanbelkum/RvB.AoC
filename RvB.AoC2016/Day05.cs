using RvB.Encryption;

namespace RvB.AoC2016;

public class Day05 : AoCDay {
    private static void CalcHash1(string doorId, ref int _nextIndex, ref bool _stop, Action<int, byte[]> process) {
        while (!_stop) {
            var index = Interlocked.Increment(ref _nextIndex);
            var hash = FastMD5.HashData($"{doorId}{index}");
            if (hash[0] == 0 && hash[1] == 0 && hash[2] < 16) {
                process(index, hash);
            }
        }
    }

    public override object? Part1(PuzzleInput input) {
        var doorId = input.AsStringRange().ToString();

        var results = new Dictionary<int, byte>();
        var stop = false;
        var nextIndex = 0;
        var found = 0;

        var threadCount = Environment.ProcessorCount - 1;
        var threads = new Thread[threadCount];
        for (var t = 0; t < threadCount; t += 1) {
            threads[t] = new Thread(() => CalcHash1(doorId, ref nextIndex, ref stop, Process));
            threads[t].Start();
        }
        foreach (var thread in threads) {
            thread.Join();
        }
        return string.Join("", results.Keys.Order().Select(i => FastMD5.HexChar[results[i]]));

        void Process(int index, byte[] hash) {
            if (!stop) {
                var f = Interlocked.Increment(ref found);
                if (f <= 8) {
                    results.Add(index, hash[2]);
                    if (f == 8) {
                        stop = true;
                    }
                }
            }
        }
    }

    private static void CalcHash2(string doorId, ref int _nextIndex, ref bool _stop, Action<int, byte[]> process) {
        while (!_stop) {
            var index = Interlocked.Increment(ref _nextIndex);
            var hash = FastMD5.HashData($"{doorId}{index}");
            if (hash[0] == 0 && hash[1] == 0 && hash[2] < 8) {
                process(index, hash);
            }
        }
    }

    public override object? Part2(PuzzleInput input) {
        var doorId = input.AsStringRange().ToString();

        var result = new char[8];
        int found = 0;

        var stop = false;
        var nextIndex = 0;

        var threadCount = Environment.ProcessorCount - 1;
        var threads = new Thread[threadCount];
        for (var t = 0; t < threadCount; t += 1) {
            threads[t] = new Thread(() => CalcHash2(doorId, ref nextIndex, ref stop, Process));
            threads[t].Start();
        }
        foreach (var thread in threads) {
            thread.Join();
        }
        return string.Join("", result);

        void Process(int index, byte[] hash) {
            if (!stop && result[hash[2]] == '\0') {
                result[hash[2]] = FastMD5.HexChar[hash[3] >> 4];
                if (Interlocked.Increment(ref found) == 8) {
                    stop = true;
                }
            }
        }
    }
}
