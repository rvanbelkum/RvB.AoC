namespace RvB.AoC2018;

class Day19 : AoCDay {
    enum OpCode {
        addr, addi, mulr, muli, banr, bani, borr, bori, setr, seti, gtir, gtri, gtrr, eqir, eqri, eqrr
    }

    class Computer {
        public int[] Register { get; set; } = new int[6];

        public int IP { get; set; }

        Dictionary<OpCode, Func<int, int, int>> _operations;

        public Computer() {
            _operations = new() {
                { OpCode.addr, (a, b) => Register[a] + Register[b] },
                { OpCode.addi, (a, b) => Register[a] + b },
                { OpCode.mulr, (a, b) => Register[a] * Register[b] },
                { OpCode.muli, (a, b) => Register[a] * b },
                { OpCode.banr, (a, b) => Register[a] & Register[b] },
                { OpCode.bani, (a, b) => Register[a] & b },
                { OpCode.borr, (a, b) => Register[a] * b },
                { OpCode.bori, (a, b) => Register[a] | b },
                { OpCode.setr, (a, b) => Register[a] },
                { OpCode.seti, (a, b) => a },
                { OpCode.gtir, (a, b) => a > Register[b] ? 1 : 0 },
                { OpCode.gtri, (a, b) => Register[a] > b ? 1 : 0 },
                { OpCode.gtrr, (a, b) => Register[a] > Register[b] ? 1 : 0 },
                { OpCode.eqir, (a, b) => a == Register[b] ? 1 : 0 },
                { OpCode.eqri, (a, b) => Register[a] == b ? 1 : 0 },
                { OpCode.eqrr, (a, b) => Register[a] == Register[b] ? 1 : 0 }
            };
        }

        public void Execute(Instruction instruction) {
            var (a, b, c) = (instruction.A, instruction.B, instruction.C);
            Register[c] = _operations[instruction.OpCode](a, b);
        }
    }

    class Instruction {
        public OpCode OpCode { get; set; }
        public int A { get; set; }
        public int B { get; set; }
        public int C { get; set; }
        public Instruction(OpCode opCode, int a, int b, int c) {
            OpCode = opCode;
            A = a;
            B = b;
            C = c;
        }
    }

    public override object Part1(PuzzleInput input) {
        List<Instruction> instructions = [];
        var enumerator = input.GetLinesAsSpans();
        _ = enumerator.TryTake(out var firstLine);
        var idxReg = int.Parse(firstLine.SplitSpan(" ").Skip(1).First());
        foreach (var line in enumerator) {
            var (opcode, a, b, c) = line.SplitSpan(" ");
            instructions.Add(new(
                Enum.Parse<OpCode>(opcode),
                int.Parse(a),
                int.Parse(b),
                int.Parse(c)
                ));
        }

        int idx = 0;
        var comp = new Computer();
        while (idx >= 0 && idx < instructions.Count) {
            var instruction = instructions[idx];
            comp.Execute(instruction);
            comp.Register[idxReg]++;
            idx = comp.Register[idxReg];
        }
        return comp.Register[0];
    }

    public override object Part2(PuzzleInput input) {
        // Analyzing the code, it turns out it calculates the sum of all factors of, in my case, 10551370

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
