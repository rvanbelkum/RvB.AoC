namespace RvB.AoC2021;

class Parser {
    public Parser(string binPackets) {
        BinPackets = binPackets;
    }

    long ParseLiteral() {
        bool last = false;
        long literal = 0;
        while (!last) {
            last = BinPackets[_index] == '0';
            var nibble = Convert.ToInt32(BinPackets.Substring(_index + 1, 4), 2);
            literal = 16 * literal + nibble;
            _index += 5;
        }
        return literal;
    }
    public long ParsePackets() {
        long result = 0;
        int version = Convert.ToInt32(BinPackets.Substring(_index, 3), 2);
        VersionSum += version;
        int typeId = Convert.ToInt32(BinPackets.Substring(_index + 3, 3), 2);
        _index += 6;
        if (typeId == 4) {
            result = ParseLiteral();
        } else {
            var subResults = new List<long>();
            if (BinPackets[_index] == '0') {
                var subPacketsLength = Convert.ToInt32(BinPackets.Substring(_index + 1, 15), 2);
                _index += 16;
                var index0 = _index;
                while (_index - index0 < subPacketsLength) {
                    subResults.Add(ParsePackets());
                }
            } else {
                var numSubPackets = Convert.ToInt32(BinPackets.Substring(_index + 1, 11), 2);
                _index += 12;
                for (int i = 0; i < numSubPackets; ++i) {
                    subResults.Add(ParsePackets());
                }
            }
            switch (typeId) {
                case 0:
                    result = subResults.Sum();
                    break;
                case 1:
                    result = subResults[0];
                    foreach (var s in subResults.Skip(1))
                        result *= s;
                    break;
                case 2:
                    result = subResults.Min();
                    break;
                case 3:
                    result = subResults.Max();
                    break;
                case 5:
                    result = subResults[0] > subResults[1] ? 1 : 0;
                    break;
                case 6:
                    result = subResults[0] < subResults[1] ? 1 : 0;
                    break;
                case 7:
                    result = subResults[0] == subResults[1] ? 1 : 0;
                    break;
            }
        }
        return result;
    }

    string BinPackets { get; }
    int _index = 0;
    public int VersionSum { get; private set; } = 0;
}

public class Day16 : AoCDay {
    public override object Part1(PuzzleInput input) {
        var packets = input.AsStringRange();
        var binPackets = "";
        foreach (var c in packets) {
            var b = Convert.ToString(Convert.ToInt32(c.ToString(), 16), 2);
            binPackets += b.PadLeft(4, '0');
        }

        var p = new Parser(binPackets);
        p.ParsePackets();

        return p.VersionSum;
    }

    public override object Part2(PuzzleInput input) {
        var packets = input.AsStringRange();
        var binPackets = "";
        foreach (var c in packets) {
            var b = Convert.ToString(Convert.ToInt32(c.ToString(), 16), 2);
            binPackets += b.PadLeft(4, '0');
        }

        var p = new Parser(binPackets);
        var result = p.ParsePackets();

        return result;
    }
}
