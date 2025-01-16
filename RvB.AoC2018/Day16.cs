namespace RvB.AoC2018;

class Day16 : AoCDay {
    private class Computer {
        public static string[] Opcodes { get; } = ["addr", "addi", "mulr", "muli", "banr", "bani", "borr", "bori", "setr", "seti", "gtir", "gtri", "gtrr", "eqir", "eqri", "eqrr"];

        public int[] Register { get; set; } = new int[4];
        public void Execute(string opcode, int a, int b, int c) {
            switch (opcode) {
                case "addr": {
                    Register[c] = Register[a] + Register[b];
                    break;
                }
                case "addi": {
                    Register[c] = Register[a] + b;
                    break;
                }
                case "mulr": {
                    Register[c] = Register[a] * Register[b];
                    break;
                }
                case "muli": {
                    Register[c] = Register[a] * b;
                    break;
                }
                case "banr": {
                    Register[c] = Register[a] & Register[b];
                    break;
                }
                case "bani": {
                    Register[c] = Register[a] & b;
                    break;
                }
                case "borr": {
                    Register[c] = Register[a] | Register[b];
                    break;
                }
                case "bori": {
                    Register[c] = Register[a] | b;
                    break;
                }
                case "setr": {
                    Register[c] = Register[a];
                    break;
                }
                case "seti": {
                    Register[c] = a;
                    break;
                }
                case "gtir": {
                    if (a > Register[b])
                        Register[c] = 1;
                    else
                        Register[c] = 0;
                    break;
                }
                case "gtri": {
                    if (Register[a] > b)
                        Register[c] = 1;
                    else
                        Register[c] = 0;
                    break;
                }
                case "gtrr": {
                    if (Register[a] > Register[b])
                        Register[c] = 1;
                    else
                        Register[c] = 0;
                    break;
                }
                case "eqir": {
                    if (a == Register[b])
                        Register[c] = 1;
                    else
                        Register[c] = 0;
                    break;
                }
                case "eqri": {
                    if (Register[a] == b)
                        Register[c] = 1;
                    else
                        Register[c] = 0;
                    break;
                }
                case "eqrr": {
                    if (Register[a] == Register[b])
                        Register[c] = 1;
                    else
                        Register[c] = 0;
                    break;
                }
            }
        }
    }

    public override object Part1(PuzzleInput input) {
        int totalMatches = 0;
        var comp = new Computer();

        var sections = input.AsSections();
        while (sections.TryTake(out var section)) {
            if (section.AsSpan().Length == 0)
                break;
            var (b, o, a) = section.GetLines();
            var before = b["Before: [".Length..^1].SplitSpan(", ").ToNumberArray<int>();
            var oper = o.SplitSpan(' ').ToNumberArray<int>();
            var after = a["After:  [".Length..^1].SplitSpan(", ").ToNumberArray<int>();

            int matches = 0;
            foreach (var opcode in Computer.Opcodes) {
                before.CopyTo(comp.Register, 0);
                comp.Execute(opcode, oper[1], oper[2], oper[3]);
                if (comp.Register[0] == after[0] && comp.Register[1] == after[1] && comp.Register[2] == after[2] && comp.Register[3] == after[3]) {
                    if (++matches == 3) {
                        totalMatches++;
                        break;
                    }
                }
            }
        }
        return totalMatches;
    }

    public override object Part2(PuzzleInput input) {
        int itemNr = 0;
        var comp = new Computer();

        var candidates = new Dictionary<int, List<int>>();
        var sections = input.AsSections();
        while (sections.TryTake(out var section)) {
            if (section.AsSpan().Length == 0)
                break;
            var (b, o, a) = section.GetLines();
            var before = b["Before: [".Length..^1].SplitSpan(", ").ToNumberArray<int>();
            var oper = o.SplitSpan(' ').ToNumberArray<int>();
            var after = a["After:  [".Length..^1].SplitSpan(", ").ToNumberArray<int>();

            for (int iOpcode = 0; iOpcode < Computer.Opcodes.Length; ++iOpcode) {
                var opcode = Computer.Opcodes[iOpcode];
                before.CopyTo(comp.Register, 0);
                comp.Execute(opcode, oper[1], oper[2], oper[3]);
                if (comp.Register[0] == after[0] && comp.Register[1] == after[1] && comp.Register[2] == after[2] && comp.Register[3] == after[3]) {
                    if (!candidates.ContainsKey(oper[0]))
                        candidates[oper[0]] = new List<int>();
                    if (!candidates[oper[0]].Contains(iOpcode))
                        candidates[oper[0]].Add(iOpcode);
                }
            }
            itemNr++;
        }
        var map = new Dictionary<int, int>();
        int count;
        do {
            count = 0;
            foreach (int c in candidates.Keys) {
                if (candidates[c].Count == 1) {
                    int d = candidates[c][0];
                    candidates[c].Clear();
                    map.Add(c, d);
                    foreach (var l in candidates.Values)
                        l.Remove(d);
                } else {
                    count += candidates[c].Count;
                }
            }
        } while (count > 0);

        comp.Register = [0, 0, 0, 0];
        while (sections.TryTake(out var section)) {
            if (section.AsSpan().Length == 0) {
                continue;
            }
            foreach (var line in section) {
                var oper = line.SplitSpan(' ').ToNumberArray<int>();
                comp.Execute(Computer.Opcodes[map[oper[0]]], oper[1], oper[2], oper[3]);
            }
        }
        return comp.Register[0];
    }
}
