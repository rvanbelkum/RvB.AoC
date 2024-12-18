using System.Text.RegularExpressions;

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
        var lines = input.AsLineArray;
        int lineNr = 0;
        List<FieldType> fieldTypes = new List<FieldType>();
        Regex re = new Regex(@"(.+): (\d+)-(\d+) or (\d+)-(\d+)");
        while (lineNr < lines.Length && lines[lineNr] != "") {
            var line = lines[lineNr++];
            MatchCollection mc = re.Matches(line);
            foreach (Match m in mc) {
                FieldType type = new FieldType(m.Groups[1].Value);
                type.ranges.Add(new Range(int.Parse(m.Groups[2].Value), int.Parse(m.Groups[3].Value)));
                type.ranges.Add(new Range(int.Parse(m.Groups[4].Value), int.Parse(m.Groups[5].Value)));
                fieldTypes.Add(type);
            }
        }
        long sum = 0;
        lineNr += 5;
        while (lineNr < lines.Length && lines[lineNr] != "") {
            var line = lines[lineNr++];
            int[] values = line.Split(",").Select(e => int.Parse(e)).ToArray();
            foreach (var value in values) {
                bool fitsOne = false;
                foreach (var fieldType in fieldTypes) {
                    fitsOne |= fieldType.IsFit(value);
                }
                if (!fitsOne) {
                    sum += value;
                }
            }
        }
        return sum;
    }

    public override object Part2(PuzzleInput input) {
        var lines = input.AsLineArray;
        int lineNr = 0;
        List<FieldType> fieldTypes = new List<FieldType>();
        Regex re = new Regex(@"(.+): (\d+)-(\d+) or (\d+)-(\d+)");
        while (lineNr < lines.Length && lines[lineNr] != "") {
            var line = lines[lineNr++];
            MatchCollection mc = re.Matches(line);
            foreach (Match m in mc) {
                FieldType type = new FieldType(m.Groups[1].Value);
                type.ranges.Add(new Range(int.Parse(m.Groups[2].Value), int.Parse(m.Groups[3].Value)));
                type.ranges.Add(new Range(int.Parse(m.Groups[4].Value), int.Parse(m.Groups[5].Value)));
                fieldTypes.Add(type);
            }
        }

        lineNr += 2;
        int[] myValues = lines[lineNr].Split(",").Select(e => int.Parse(e)).ToArray();

        lineNr += 3;
        var candidates = new Dictionary<int, List<FieldType>>();
        for (int j = 0; j < myValues.Length; ++j) {
            var allFieldTypes = new List<FieldType>();
            allFieldTypes.AddRange(fieldTypes);
            candidates[j] = allFieldTypes;
        }
        while (lineNr < lines.Length && lines[lineNr] != "") {
            var line = lines[lineNr++];
            int[] values = line.Split(",").Select(e => int.Parse(e)).ToArray();
            bool validValues = true;
            foreach (var value in values) {
                bool fitsOne = false;
                foreach (var fieldType in fieldTypes) {
                    fitsOne |= fieldType.IsFit(value);
                }
                if (!fitsOne) {
                    validValues = false;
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
        Dictionary<string, int> map = new Dictionary<string, int>();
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
