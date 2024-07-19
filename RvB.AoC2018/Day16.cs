namespace RvB.AoC2018;

class Computer {
    public string[] Opcodes { get { return new string[] { "addr", "addi", "mulr", "muli", "banr", "bani", "borr", "bori", "setr", "seti", "gtir", "gtri", "gtrr", "eqir", "eqri", "eqrr" }; } }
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

class Day16 : AoCDay {
    public override object Part1(PuzzleInput input) {
        string[] items = input.AsLineArray;
        int i = 0;
        int TotalMatches = 0;
        int Total = 0;
        var comp = new Computer();

        while (i < items.Length) {
            if (items[i].StartsWith("Before: ")) {
                ++Total;
                int[] before = items[i++].Substring(9, 10).Split(", ").Select(x => int.Parse(x)).ToArray();
                int[] oper = items[i++].Split(" ").Select(x => int.Parse(x)).ToArray();
                int[] after = items[i++].Substring(9, 10).Split(", ").Select(x => int.Parse(x)).ToArray();

                int matches = 0;
                for (int opcode = 0; opcode < comp.Opcodes.Length; ++opcode) {
                    before.CopyTo(comp.Register, 0);
                    comp.Execute(comp.Opcodes[opcode], oper[1], oper[2], oper[3]);
                    if (comp.Register[0] == after[0] && comp.Register[1] == after[1] && comp.Register[2] == after[2] && comp.Register[3] == after[3]) {
                        if (++matches == 3) {
                            TotalMatches++;
                            break;
                        }
                    }
                }
            } else {
                i++;
            }
        }
        return $"Samples with 3 or more matches: {TotalMatches} (out of {Total})";
    }

    public override object Part2(PuzzleInput input) {
        string[] items = input.AsLineArray;
        int itemNr = 0;
        var comp = new Computer();

        var candidates = new Dictionary<int, List<int>>();
        while (itemNr < items.Length && items[itemNr].Length > 0) {
            if (items[itemNr].StartsWith("Before: ")) {
                int[] before = items[itemNr++].Substring(9, 10).Split(", ").Select(x => int.Parse(x)).ToArray();
                int[] oper = items[itemNr++].Split(" ").Select(x => int.Parse(x)).ToArray();
                int[] after = items[itemNr++].Substring(9, 10).Split(", ").Select(x => int.Parse(x)).ToArray();

                for (int opcode = 0; opcode < comp.Opcodes.Length; ++opcode) {
                    before.CopyTo(comp.Register, 0);
                    comp.Execute(comp.Opcodes[opcode], oper[1], oper[2], oper[3]);
                    if (comp.Register[0] == after[0] && comp.Register[1] == after[1] && comp.Register[2] == after[2] && comp.Register[3] == after[3]) {
                        if (!candidates.ContainsKey(oper[0]))
                            candidates[oper[0]] = new List<int>();
                        if (!candidates[oper[0]].Contains(opcode))
                            candidates[oper[0]].Add(opcode);
                    }
                }
                itemNr++;
            }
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

        comp.Register = new int[] { 0, 0, 0, 0 };
        while (itemNr < items.Length) {
            if (items[itemNr].Length > 0) {
                int[] oper = items[itemNr].Split(" ").Select(x => int.Parse(x)).ToArray();
                comp.Execute(comp.Opcodes[map[oper[0]]], oper[1], oper[2], oper[3]);
                Console.WriteLine($"Registers: {string.Join(", ", comp.Register)}");
            }
            itemNr++;
        }
        return comp.Register[0];
    }
}
