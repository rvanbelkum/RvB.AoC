using System.Text.RegularExpressions;

namespace RvB.AoC2020;

class Day14 : AoCDay {
    public override object Part1(PuzzleInput input) {
        long andMask = 0xFFFFF;
        long orMask = 0;
        Dictionary<int, long> memory = new Dictionary<int, long>();
        Regex re = new Regex(@"mem\[(\d+)\] = (\d+)");
        foreach (var line in input.AsLineArray) {
            if (line.StartsWith("mask = ")) {
                string mask = line.Substring(7);
                andMask = Convert.ToInt64(mask.Replace('X', '1'), 2);
                orMask = Convert.ToInt64(mask.Replace('X', '0'), 2);
            } else {
                MatchCollection mc = re.Matches(line);
                foreach (Match m in mc) {
                    int address  = int.Parse(m.Groups[1].Value);
                    long value = long.Parse(m.Groups[2].Value);
                    value &= andMask;
                    value |= orMask;
                    memory[address] = value;
                }
            }
        }
        return memory.Values.Aggregate((i, j) => i + j);
    }

    public override object Part2(PuzzleInput input) {
        long orMask = 0;
        Dictionary<long, long> memory = new Dictionary<long, long>();
        Regex re = new Regex(@"mem\[(\d+)\] = (\d+)");
        List<long> bits = new List<long>();
        foreach (var line in input.AsLineArray) {
            if (line.StartsWith("mask = ")) {
                string mask = line.Substring(7);
                orMask = Convert.ToInt64(mask.Replace('X', '0'), 2);
                long bitValue = 1;
                bits.Clear();
                foreach (var ch in mask.ToCharArray().Reverse()) {
                    if (ch == 'X') {
                        bits.Add(bitValue);
                    }
                    bitValue *= 2;
                }
            } else {
                MatchCollection mc = re.Matches(line);
                foreach (Match m in mc) {
                    long address = int.Parse(m.Groups[1].Value);
                    address |= orMask;
                    long value = long.Parse(m.Groups[2].Value);
                    if (bits.Count > 0) {
                        for (long i = 0; i < Math.Pow(2, bits.Count); ++i) {
                            long newAddress = address;
                            for (int b = 0; b < bits.Count; ++b) {
                                if ((i & (long)Math.Pow(2, b)) == 0)
                                    newAddress = newAddress & ~bits[b];
                                else
                                    newAddress = newAddress | bits[b];
                            }
                            memory[newAddress] = value;
                        }
                    } else {
                        memory[address] = value;
                    }
                }
            }
        }
        return memory.Values.Aggregate((i, j) => i + j);
    }
}
