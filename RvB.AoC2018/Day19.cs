using System.Linq.Expressions;

namespace RvB.AoC2018;

class Day19 : AoCDay {
    enum OpCode {
        addr, addi, mulr, muli, banr, bani, borr, bori, setr, seti, gtir, gtri, gtrr, eqir, eqri, eqrr
    }

    class Computer {
        public int[] Register { get; set; } = new int[6];

        public int IP { get; set; }

        Dictionary<OpCode, Func<int, int, int>> _operations;
        Dictionary<OpCode, string> _operationCodes;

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
            _operationCodes = new() {
                { OpCode.addr, $"Register[a] + Register[b]" },
                { OpCode.addi, $"Register[a] + b" },
                { OpCode.mulr, $"Register[a] * Register[b]" },
                { OpCode.muli, $"Register[a] * b" },
                { OpCode.banr, $"Register[a] & Register[b]" },
                { OpCode.bani, $"Register[a] & b" },
                { OpCode.borr, $"Register[a] * b" },
                { OpCode.bori, $"Register[a] | b" },
                { OpCode.setr, $"Register[a]" },
                { OpCode.seti, $"a" },
                { OpCode.gtir, $"a > Register[b] ? 1 : 0" },
                { OpCode.gtri, $"Register[a] > b ? 1 : 0" },
                { OpCode.gtrr, $"Register[a] > Register[b] ? 1 : 0" },
                { OpCode.eqir, $"a == Register[b] ? 1 : 0" },
                { OpCode.eqri, $"Register[a] == b ? 1 : 0" },
                { OpCode.eqrr, $"Register[a] == Register[b] ? 1 : 0" }
            };
        }

        public void Execute(Instruction instruction) {
            var (a, b, c) = (instruction.A, instruction.B, instruction.C);
            Register[c] = _operations[instruction.OpCode](a, b);
        }

        public string GenerateCode(Instruction instruction, int idxReg) {
            var code = _operationCodes[instruction.OpCode];
            code = code.Replace("a", $"{instruction.A}");
            code = code.Replace("b", $"{instruction.B}");
            return code;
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
        var idxReg = int.Parse(firstLine.Split(" ").Skip(1).First());
        foreach (var line in enumerator) {
            var (opcode, a, b, c) = line.Split(" ");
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

    void CSharpified(int[] Register) {
        goto line17;
    line01:
        Register[3] = 1;
    line02:
        Register[5] = 1;
    line03:
        Register[2] = Register[3] * Register[5];
        Register[2] = Register[2] == Register[4] ? 1 : 0;
        if (Register[2] == 1)
            Register[0] = Register[3] + Register[0];
        Register[5] = Register[5] + 1;
        Register[2] = Register[5] > Register[4] ? 1 : 0;
        if (Register[2] == 0)
            goto line03;
        Register[3] = Register[3] + 1;
        Register[2] = Register[3] > Register[4] ? 1 : 0;
        if (Register[2] == 0)
            goto line02;
        goto end;
    line17:
        Register[4] = Register[4] + 2;
        Register[4] = Register[4] * Register[4];
        Register[4] = 19 * Register[4];
        Register[4] = Register[4] * 11;
        Register[2] = Register[2] + 6;
        Register[2] = Register[2] * 22;
        Register[2] = Register[2] + 2;
        Register[4] = Register[4] + Register[2];
        // Register[4] = 970
    line25:
        ;// Jump 26 + Register[0];
        if (Register[0] == 0)
            goto line26;
        if (Register[0] == 1)
            goto line27;
        ;
    line26:
        goto line01;
    line27:
        Register[2] = 27;
        Register[2] = Register[2] * 28;
        Register[2] = 29 + Register[2];
        Register[2] = 30 * Register[2];
        Register[2] = Register[2] * 14;
        Register[2] = Register[2] * 32;
        Register[4] = Register[4] + Register[2];
        Register[0] = 0;
        // Register[4] = 970 + 10550400 = 10551370
        goto line01;
    end:
        return;
    }

    public override object Part2(PuzzleInput input) {
        /*
        List<Instruction> instructions = [];
        var enumerator = input.GetLinesAsSpans();
        _ = enumerator.TryTake(out var firstLine);
        var idxReg = int.Parse(firstLine.Split(" ").Skip(1).First());
        foreach (var line in enumerator) {
            var (opcode, a, b, c) = line.Split(" ");
            instructions.Add(new(
                Enum.Parse<OpCode>(opcode),
                int.Parse(a),
                int.Parse(b),
                int.Parse(c)
                ));
        }

        int idx = 0;
        var comp = new Computer();
        comp.Register[0] = 1;

        var code = $"Register[0] = 1;{Environment.NewLine}";
        foreach (var inst in instructions) {
            var expr = comp.GenerateCode(inst, idxReg);
            expr = expr.Replace($"Register[{idxReg}]", $"{idx}");
            if (inst.C == idxReg) {
                code += $"line{idx:00}: Jump {expr} + 1;{Environment.NewLine}";
            } else {
                code += $"line{idx:00}: Register[{inst.C}] = {expr};{Environment.NewLine}";
            }
            idx += 1;
        }

        File.WriteAllText(@"c:\temp\aoc_day19.txt", code);

        idx = 0;
        while (idx >= 0 && idx < instructions.Count) {
            var instruction = instructions[idx];
            comp.Execute(instruction);
            comp.Register[idxReg]++;
            idx = comp.Register[idxReg];
            if (idx == 16) {
                ;
            }
        }
        return comp.Register[0];
        */

        // Analysing the code, it turns out it calculates the sum of all factors of, in my case, 10551370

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
