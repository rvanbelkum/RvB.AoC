namespace RvB.AoC2020;

class Day16 : AoCDay {
    class FieldType {
        public string name;
        public List<Range> ranges = [];

        public FieldType(string name) => this.name = name;

        public bool IsFit(int value) {
            foreach (var range in ranges) {
                if (range.Start.Value <= value && value <= range.End.Value)
                    return true;
            }
            return false;
        }
    }

    public override object Part1(PuzzleInput input) {
        var (section1, _, section3) = input.AsSections();
        List<FieldType> fieldTypes = [];

        foreach (var line in section1) {
            var (name, rest) = line.SplitSpan(": ");
            FieldType type = new FieldType(name.ToString());
            var (range1, range2) = rest.SplitSpan(" or ");
            _ = range1.SplitSpan('-').TryTake(out int start, out int end);
            type.ranges.Add(new Range(start, end));
            _ = range2.SplitSpan('-').TryTake(out start, out end);
            type.ranges.Add(new Range(start, end));
            fieldTypes.Add(type);
        }

        long sum = 0;
        foreach (var line in section3.GetLines().Skip(1)) {
            var values = line.SplitSpan(',').ToNumberArray<int>();
            foreach (var value in values) {
                if (fieldTypes.All(ft => !ft.IsFit(value))) {
                    sum += value;
                }
            }
        }
        return sum;
    }

    public override object Part2(PuzzleInput input) {
        var (section1, section2, section3) = input.AsSections();
        List<FieldType> fieldTypes = new List<FieldType>();

        foreach (var line in section1) {
            var (name, rest) = line.SplitSpan(": ");
            FieldType type = new FieldType(name.ToString());
            var (range1, range2) = rest.SplitSpan(" or ");
            _ = range1.SplitSpan('-').TryTake(out int start, out int end);
            type.ranges.Add(new Range(start, end));
            _ = range2.SplitSpan('-').TryTake(out start, out end);
            type.ranges.Add(new Range(start, end));
            fieldTypes.Add(type);
        }

        var (_, valuesLine) = section2.GetLines();
        int[] myValues = valuesLine.SplitSpan(',').ToNumberArray<int>();

        var candidates = new Dictionary<int, List<FieldType>>();
        for (int j = 0; j < myValues.Length; ++j) {
            var allFieldTypes = new List<FieldType>();
            allFieldTypes.AddRange(fieldTypes);
            candidates[j] = allFieldTypes;
        }

        foreach (var line in section3.GetLines().Skip(1)) {
            var values = line.SplitSpan(',').ToNumberArray<int>();
            bool validValues = true;
            foreach (var value in values) {
                if (fieldTypes.All(ft => !ft.IsFit(value))) {
                    validValues = false;
                    break;
                }
            }
            if (validValues) {
                for (int i = 0; i < values.Length; ++i) {
                    foreach (var fieldType in fieldTypes) {
                        if (!fieldType.IsFit(values[i])) {
                            candidates[i].Remove(fieldType);
                        }
                    }
                }
            }
        }

        Dictionary<string, int> map = [];
        while (candidates.Count > 0) {
            var can = candidates.Where(k => k.Value.Count == 1).ToList();
            foreach (var c in can) {
                map[c.Value[0].name] = c.Key;
                candidates.Remove(c.Key);
            }
            foreach (var p in candidates) {
                foreach (var c in can) {
                    p.Value.Remove(c.Value[0]);
                }
            }
        }

        int[] indices = map.Where(k => k.Key.StartsWith("departure")).Select(e => e.Value).ToArray();
        long prd = 1;
        foreach (var idx in indices)
            prd *= myValues[idx];
        return prd;
    }
}
