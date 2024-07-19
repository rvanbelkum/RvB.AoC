namespace RvB.AoC2018;

class Day21 : AoCDay {
    class Computer {
        public string[] Opcodes { get { return ["addr", "addi", "mulr", "muli", "banr", "bani", "borr", "bori", "setr", "seti", "gtir", "gtri", "gtrr", "eqir", "eqri", "eqrr"]; } }
        public int[] Register { get; set; } = new int[6];
        public int IP { get; set; }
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
        var result = 0;

        string[] items = input.AsLineArray;
        int idx = 1;
        int idxReg = idxReg = int.Parse(items[0].Split(" ")[1]);
        var comp = new Computer();
        comp.Register[0] = 0;

        while (idx >= 1 && idx < items.Length) {
            string instruction = items[idx];
            string[] parts = instruction.Split(" ");
            comp.Execute(parts[0], int.Parse(parts[1]), int.Parse(parts[2]), int.Parse(parts[3]));
            comp.Register[idxReg]++;
            if (comp.Register[idxReg] == 28) {
                result = comp.Register[1];
                break;
            }
            idx = comp.Register[idxReg] + 1;
            //Console.WriteLine(idx);
        }
        //Console.WriteLine(comp.Register[0]);
        return result;
    }

    public override object Part2(PuzzleInput input) {
        int prev = 0;
        var seen = new HashSet<int>();

        int B = 65536;
        int E = 10605201;

        while (true) {
            E += B & 255;
            E &= 16777215;
            E *= 65899;
            E &= 16777215;

            if (B < 256) {
                // Find the last new value of E during instruction 28 before it cycles
                // That will be the last hit, so setting r[0] to its value results
                // in the most instructions among all possible terminating values.
                if (seen.Contains(E)) {
                    break;
                } else {
                    seen.Add(E);
                    prev = E;
                }
                B = E | 65536;
                E = 10605201;
            } else {
                B = B >> 8; // Math.Floor(B / 256);
            }
        }
        return prev;
    }
}
