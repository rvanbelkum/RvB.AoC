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
            var intList = new IntList() { Items = new List<IItem>() { new IntItem() { Value = Value } } };
            return intList.Compare(item);
        }

        public int CompareTo(object obj) {
            if (obj is not null && obj is IItem item)
                return Compare(item);
            return 0;
        }
    }
    class IntList : IItem {
        public List<IItem> Items { get; set; }
        public int Compare(IItem item) {
            IntList intList;
            if (item is IntItem intItem) {
                intList = new IntList() { Items = new List<IItem>() { intItem } };
            } else {
                intList = item as IntList;
            }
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

        public int CompareTo(object obj) {
            if (obj is not null && obj is IItem item)
                return Compare(item);
            return 0;
        }
    }

    static IItem ParseItem(string packet, ref int index) {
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

    static IntList ParseList(string packet, ref int index) {
        // packet[0] == '['
        List<IItem> items = new();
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
        return new IntList() { Items = items };
    }

    static IntList ParseList(string packet) {
        int index = 0;
        return ParseList(packet, ref index);
    }

    public override object Part1(PuzzleInput input) {
        long result = 0;

        var packetPairs = input.AsSplitEmptyLines;
        int pairIndex = 1;
        foreach (var pair in packetPairs) {
            var lines = pair.AsLineArray;
            var items1 = ParseList(lines[0]);
            var items2 = ParseList(lines[1]);
            if (items1.Compare(items2) < 0) {
                result += pairIndex;
            }
            pairIndex += 1;
        }

        return result;
    }
    public override object Part2(PuzzleInput input) {
        long result = 0;

        var packets = input.AsSplitEmptyLines.SelectMany(s => s.AsLineArray).ToArray();
        List<IItem> packetList = new();
        foreach (var packet in packets) {
            packetList.Add(ParseList(packet));
        }
        var s1 = ParseList("[[2]]");
        packetList.Add(s1);
        var s2 = ParseList("[[6]]");
        packetList.Add(s2);

        packetList.Sort();

        var specs = packetList.Select((p,i) => new { p, i }).Where(pi => pi.p.Compare(s1) == 0 || pi.p.Compare(s2) == 0).Select(pi => pi.i + 1).ToArray();
        result = specs[0] * specs[1];

        return result;
    }
}
