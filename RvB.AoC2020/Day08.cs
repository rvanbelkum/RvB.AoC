namespace RvB.AoC2020;

class Day08 : AoCDay {
    class Instruction {
        public string name;
        public int arg;

        public Instruction(string name, int arg) {
            this.name = name;
            this.arg = arg;
        }
    }

    public override object Part1(PuzzleInput input) {
        List<Instruction> program = new List<Instruction>();
        foreach (var line in input.GetLinesAsSpans()) {
            var instruction = line.Slice(0, 3);
            int argument = int.Parse(line.Slice(4));
            program.Add(new Instruction(instruction.ToString(), argument));
        }
        Dictionary<int, bool> visited = new Dictionary<int, bool>();
        int lineNr = 0;
        int acc = 0;
        while (true) {
            if (visited.ContainsKey(lineNr))
                break;
            visited.Add(lineNr, true);
            switch (program[lineNr].name) {
                case "acc": acc += program[lineNr].arg; lineNr++; break;
                case "jmp": lineNr += program[lineNr].arg; break;
                case "nop": lineNr++; break;
            }
        }
        return acc;
    }

    bool HasInfiniteLoop(List<Instruction> program, ref int acc) {
        Dictionary<int, bool> visited = new Dictionary<int, bool>();
        int lineNr = 0;
        acc = 0;
        while (lineNr < program.Count) {
            if (visited.ContainsKey(lineNr))
                return true;
            visited.Add(lineNr, true);
            switch (program[lineNr].name) {
                case "acc": acc += program[lineNr].arg; lineNr++; break;
                case "jmp": lineNr += program[lineNr].arg; break;
                case "nop": lineNr++; break;
            }
        }
        return false;
    }

    public override object Part2(PuzzleInput input) {
        List<Instruction> program = new List<Instruction>();
        foreach (var line in input.GetLinesAsSpans()) {
            var instruction = line.Slice(0, 3);
            int argument = int.Parse(line.Slice(4));
            program.Add(new Instruction(instruction.ToString(), argument));
        }
        int acc = 0;
        for(int i=0; i < program.Count; ++i) {
            if (program[i].name == "jmp") {
                program[i].name = "nop";
                if (!HasInfiniteLoop(program, ref acc)) {
                    Console.WriteLine($"jmp => nop on line {i}");
                    break;
                }
                program[i].name = "jmp";
            } else if (program[i].name == "nop") {
                program[i].name = "jmp";
                if (!HasInfiniteLoop(program, ref acc)) {
                    Console.WriteLine($"nop => jmp on line {i}");
                    break;
                }
                program[i].name = "nop";
            }
        }
        return acc;
    }
}
