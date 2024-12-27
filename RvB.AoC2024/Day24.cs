namespace RvB.AoC2024;

public class Day24 : AoCDay {
    private enum Operator {
        AND,
        OR,
        XOR
    }
    public override object? Part1(PuzzleInput input) {
        Dictionary<string, bool> resolved = [];
        var (section1, section2) = input.GetSectionsAsSpans();
        foreach (var item in section1.SplitAnySpan(["\r\n", "\n"])) {
            var (name, value) = item.SplitSpan(": ");
            resolved[name.ToString()] = value[0] == '1';
        }
        var rules = new Dictionary<(string, string), List<(Operator, string)>>();
        foreach (var item in section2.SplitAnySpan(["\r\n", "\n"])) {
            var (expr, output) = item.SplitSpan(" -> ");
            var (i1, op, i2) = expr.SplitSpan(' ');
            rules.AddOrUpdate((i1.ToString(), i2.ToString()), (Enum.Parse<Operator>(op.ToString()), output.ToString()));
        }
        while (rules.Count > 0) {
            var i = 0;
            while (i < rules.Count) {
                var ((i1, i2), r) = rules.ElementAt(i);
                if (resolved.TryGetValue(i1, out var v1) && resolved.TryGetValue(i2, out var v2)) {
                    foreach (var (op, o) in r) {
                        resolved[o] = op switch {
                            Operator.AND => v1 & v2,
                            Operator.OR => v1 | v2,
                            Operator.XOR => v1 ^ v2,
                            _ => throw new NotImplementedException(),
                        };
                    }
                    rules.Remove((i1, i2));
                } else {
                    i += 1;
                }
            }
        }
        var number = 0L;
        resolved.Where(r => r.Key[0] == 'z').OrderByDescending(r => r.Key).ForEach(r => number = (number << 1) + (r.Value ? 1 : 0));
        return number;
    }

    class Node {
        public static int MaxOutputBit;
        public string OutputName { get; }
        public string LeftName;
        public string RightName;
        public Operator Op;

        public Node(string name, string left, string right, Operator op) {
            OutputName = name;
            LeftName = left;
            RightName = right;
            Op = op;
        }

        public bool IsFinalOutput => OutputName[0] == 'z';

        public bool IsFinalOutputBit => OutputName == $"z{MaxOutputBit}";

        public override string ToString() => $"{LeftName} {Op} {RightName} => {OutputName}";

        public bool HasXYInputs()
            => (LeftName[0] == 'x' || LeftName[0] == 'y') && (RightName[0] == 'x' || RightName[0] == 'y');

        public bool Has00Inputs()
            => (LeftName, RightName) == ("x00", "y00") || (LeftName, RightName) == ("y00", "x00");
    }

    public override object? Part2(PuzzleInput input) {
        var (section1, section2) = input.GetSectionsAsSpans();
        List<Node> nodes = [];
        int maxX = 0, maxY = 0, maxZ = 0;
        foreach (var item in section2.SplitAnySpan(["\r\n", "\n"])) {
            var (expr, output) = item.SplitSpan(" -> ");
            var (i1, op, i2) = expr.SplitSpan(' ');
            var outputName = output.ToString();
            var node = new Node(outputName, i1.ToString(), i2.ToString(), Enum.Parse<Operator>(op));
            nodes.Add(node);
            UpdateMax(i1.ToString());
            UpdateMax(i2.ToString());
            UpdateMax(outputName);
        }
        Debug.Assert(maxX == maxY && maxZ == maxX + 1);
        Node.MaxOutputBit = maxZ;
        var wires = new HashSet<string>();
        foreach (var node in nodes) {
            var outputName = node.OutputName;
            if (node.IsFinalOutput && node.Op != Operator.XOR && !node.IsFinalOutputBit) {
                // both (a or b -> z), (a and b -> z) breaks adder
                wires.Add(outputName);
            }
            if (!node.IsFinalOutput && !node.HasXYInputs() && node.Op == Operator.XOR) {
                // non-xy xor non-xy -> non-z breaks adder
                wires.Add(outputName);
            }
            if (node.Op == Operator.XOR && node.HasXYInputs() && !node.Has00Inputs()) {
                if (!nodes.Any(n => (n.LeftName == outputName || n.RightName == outputName) && n.Op == Operator.XOR)) {
                    // (xy xor xy -> out) then !(out xor b -> c) or !(a xor out -> c) breaks adder
                    wires.Add(outputName);
                }
            }
            if (node.Op == Operator.AND && node.HasXYInputs() && !node.Has00Inputs()) {
                if (!nodes.Any(n => (n.LeftName == outputName || n.RightName == outputName) && n.Op == Operator.OR)) {
                    // (xy and xy -> out) then !(out or b -> c) or !(a or out -> c) breaks adder
                    wires.Add(outputName);
                }
            }
        }
        return string.Join(',', wires.Order());

        void UpdateMax(string name) {
            if (name[0] == 'x') {
                maxX = Math.Max(maxX, int.Parse(name[1..]));
            } else if (name[0] == 'y') {
                maxY = Math.Max(maxY, int.Parse(name[1..]));
            } else if (name[0] == 'z') {
                maxZ = Math.Max(maxZ, int.Parse(name[1..]));
            }
        }
    }
}
