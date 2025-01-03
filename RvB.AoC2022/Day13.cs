namespace RvB.AoC2022;

public class Day13 : AoCDay {
    interface IItem : IComparable {
        public int Compare(IItem item);
    }
    class IntItem : IItem {
        public int Value { get; set; }
        public int Compare(IItem item) {
            if (item is IntItem intItem)
                return Value - intItem.Value;
            var intList = new IntList([new IntItem() { Value = Value }]);
            return intList.Compare(item);
        }

        public int CompareTo(object? obj) {
            if (obj is not null && obj is IItem item)
                return Compare(item);
            return 0;
        }
    }
    class IntList : IItem {
        public IntList(List<IItem> items) => Items = items;

        public List<IItem> Items { get; set; }
        public int Compare(IItem item) {
            IntList intList = item switch {
                IntItem intItem => new IntList([intItem]),
                IntList il => il,
                _ => throw new InvalidOperationException()
            };
            for (int i = 0; i < Items.Count; i++) {
                if (i >= intList.Items.Count)
                    return 1;
                var result = Items[i].Compare(intList.Items[i]);
                if (result != 0)
                    return result;
            }
            if (Items.Count == intList.Items.Count)
                return 0;
            return -1;
        }

        public int Compare(IItem x, IItem y) {
            return x.Compare(y);
        }

        public int CompareTo(object? obj) {
            if (obj is not null && obj is IItem item)
                return Compare(item);
            return 0;
        }
    }

    static IItem ParseItem(ReadOnlySpan<char> packet, ref int index) {
        if (packet[index] == '[') {
            return ParseList(packet, ref index);
        }
        int v = 0;
        while (packet[index] >= '0' && packet[index] <= '9') {
            v = 10 * v + packet[index] - '0';
            index++;
        }
        return new IntItem() { Value = v };
    }

    static IntList ParseList(ReadOnlySpan<char> packet, ref int index) {
        // packet[0] == '['
        List<IItem> items = [];
        if (packet[index + 1] == ']') {
            index += 2;
        } else {
            do {
                index += 1;
                var item = ParseItem(packet, ref index);
                items.Add(item);
            } while (packet[index] == ',');
            index += 1;
        }
        return new IntList(items);
    }

    static IntList ParseList(ReadOnlySpan<char> packet) {
        int index = 0;
        return ParseList(packet, ref index);
    }

    public override object Part1(PuzzleInput input) {
        long result = 0;

        int pairIndex = 1;
        foreach (var pair in input.AsSections()) {
            var (line1, line2) = pair.GetLines();
            var items1 = ParseList(line1);
            var items2 = ParseList(line2);
            if (items1.Compare(items2) < 0) {
                result += pairIndex;
            }
            pairIndex += 1;
        }

        return result;
    }
    public override object Part2(PuzzleInput input) {
        long result = 0;

        List<IItem> packetList = [];
        foreach (var pair in input.AsSections()) {
            var (line1, line2) = pair.GetLines();
            packetList.Add(ParseList(line1));
            packetList.Add(ParseList(line2));
        }

        var s1 = ParseList("[[2]]");
        packetList.Add(s1);
        var s2 = ParseList("[[6]]");
        packetList.Add(s2);

        packetList.Sort();

        var specs = packetList.Select((p, i) => new { p, i }).Where(pi => pi.p.Compare(s1) == 0 || pi.p.Compare(s2) == 0).Select(pi => pi.i + 1).ToArray();
        result = specs[0] * specs[1];

        return result;
    }
}
