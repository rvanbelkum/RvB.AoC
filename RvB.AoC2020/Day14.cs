namespace RvB.AoC2020;

class Day14 : AoCDay {
    private const string MaskPrefix = "mask = ";

    public override object Part1(PuzzleInput input) {
        long andMask = 0xFFFFF;
        long orMask = 0;
        Dictionary<int, long> memory = [];

        foreach (var line in input.GetLinesAsSpans()) {
            if (line.StartsWith(MaskPrefix)) {
                var mask = line[MaskPrefix.Length..];
                andMask = orMask = 0;
                foreach (var c in mask) {
                    andMask = (andMask << 1) + ((c == '1' || c == 'X') ? 1 : 0);
                    orMask = (orMask << 1) + ((c == '1') ? 1 : 0);
                }
            } else {
                line.Slice("mem[".Length).SplitSpan("] = ").TryTake(out long address, out long value);
                value &= andMask;
                value |= orMask;
                memory[(int)address] = value;
            }
        }
        return memory.Values.Aggregate((i, j) => i + j);
    }

    public override object Part2(PuzzleInput input) {
        long orMask = 0;
        Dictionary<long, long> memory = [];
        List<long> bits = [];

        foreach (var line in input.GetLinesAsSpans()) {
            if (line.StartsWith(MaskPrefix)) {
                var mask = line[MaskPrefix.Length..];
                orMask = 0;
                foreach (var c in mask) {
                    orMask = (orMask << 1) + ((c == '1') ? 1 : 0);
                }
                long bitValue = 1;
                bits.Clear();
                for (int i = mask.Length - 1; i >= 0; i -= 1) {
                    if (mask[i] == 'X') {
                        bits.Add(bitValue);
                    }
                    bitValue <<= 1;
                }
            } else {
                _ = line.Slice("mem[".Length).SplitSpan("] = ").TryTake(out long address, out long value);
                address |= orMask;
                for (long i = 0; i < MathEx.Pow(2, bits.Count); ++i) {
                    long newAddress = address;
                    for (int b = 0; b < bits.Count; ++b) {
                        if ((i & MathEx.Pow(2, b)) == 0)
                            newAddress = newAddress & ~bits[b];
                        else
                            newAddress = newAddress | bits[b];
                    }
                    memory[newAddress] = value;
                }
            }
        }
        return memory.Values.Aggregate((i, j) => i + j);
    }
}
