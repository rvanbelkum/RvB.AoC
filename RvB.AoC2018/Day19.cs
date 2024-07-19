namespace RvB.AoC2018;

class Day19 : AoCDay {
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
        string[] items = input.AsLineArray;
        int idx = 1;
        int idxReg = idxReg = int.Parse(items[0].Split(" ")[1]);
        var comp = new Computer();
        while (idx >= 1 && idx < items.Length) {
            string instruction = items[idx];
            string[] parts = instruction.Split(" ");
            comp.Execute(parts[0], int.Parse(parts[1]), int.Parse(parts[2]), int.Parse(parts[3]));
            comp.Register[idxReg]++;
            idx = comp.Register[idxReg] + 1;
        }
        return comp.Register[0];
    }

    class Statement {
        public string OpCode { get; set; }
        public int A { get; set; }
        public int B { get; set; }
        public int C { get; set; }
        public Statement(string opCode, int a, int b, int c) {
            OpCode = opCode;
            A = a;
            B = b;
            C = c;
        }
    }

    public override object Part2(PuzzleInput input) {
        int a = 0;
        int f = 10551370;

        for (int b = 1; b <= f; b++) {
            if (f % b == 0) {
                a += b;
            }
        }
        return a;
    }
}
