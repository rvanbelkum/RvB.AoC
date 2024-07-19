using System.Diagnostics;
using System.Reflection.Metadata;
using System.Runtime.Intrinsics;

namespace RvB.AoC2022;

public class Day21 : AoCDay {
    interface IOperation {
        long Operation(long lhs, long rhs);
        long ResolveRHS(long result, long lhs);
        long ResolveLHS(long result, long rhs);
    }
    class Add : IOperation {
        public long Operation(long lhs, long rhs) => lhs + rhs;
        public long ResolveLHS(long result, long rhs) => result - rhs;
        public long ResolveRHS(long result, long lhs) => result - lhs;
    }
    class Substract : IOperation {
        public long Operation(long lhs, long rhs) => lhs - rhs;
        public long ResolveLHS(long result, long rhs) => result + rhs;
        public long ResolveRHS(long result, long lhs) => lhs - result;
    }
    class Multiply : IOperation {
        public long Operation(long lhs, long rhs) => lhs * rhs;
        public long ResolveLHS(long result, long rhs) => result / rhs;
        public long ResolveRHS(long result, long lhs) => result / lhs;
    }
    class Divide : IOperation {
        public long Operation(long lhs, long rhs) => lhs / rhs;
        public long ResolveLHS(long result, long rhs) => result * rhs;
        public long ResolveRHS(long result, long lhs) => lhs / result;
    }

    class Monkey {
        public string Name;
        public long? Num = null;
        public Monkey op1 = null;
        public Monkey op2 = null;
        public IOperation Op = null;
        public long Value {
            get {
                if (Num.HasValue)
                    return Num.Value;
                else
                    return Op.Operation(op1.Value, op2.Value);
            }
        }
        public bool DependsOn(Monkey monkey) {
            if (this == monkey)
                return true;
            if (Num.HasValue)
                return false;
            return op1.DependsOn(monkey) || op2.DependsOn(monkey);
        }
        public long Solve(long result, Monkey var) {
            if (this == var)
                return result;
            if (Num.HasValue)
                return Num.Value;
            bool dop1 = op1.DependsOn(var);
            bool dop2 = op2.DependsOn(var);
            if (!dop1 && !dop2) {
                return Op.Operation(op1.Value, op2.Value);
            } else if (dop1) {
                var rhs = op2.Value;
                var lhs = Op.ResolveLHS(result, rhs);
                return op1.Solve(lhs, var);
            } else {
                var lhs = op1.Value;
                var rhs = Op.ResolveRHS(result, lhs);
                return op2.Solve(rhs, var);
            }
        }
    }
    public override object Part1(PuzzleInput input) {
        long result = 0;

        var lines = input.AsLineArray;
        Dictionary<string, Monkey> monkeys = new();
        foreach (var monkeyLine in input.AsLineArray) {
            var parts = monkeyLine.Split(": ");
            var name = parts[0];
            monkeys[name] = new Monkey() { Name = name };
        }
        foreach (var monkeyLine in input.AsLineArray) {
            var parts = monkeyLine.Split(": ");
            var name = parts[0];
            var instruction = parts[1].Split(' ');
            if (instruction.Length == 1) {
                monkeys[name].Num = int.Parse(instruction[0]);
            } else {
                monkeys[name].op1 = monkeys[instruction[0]];
                monkeys[name].op2 = monkeys[instruction[2]];
                switch (instruction[1]) {
                    case "+":
                        monkeys[name].Op = new Add();
                        break;
                    case "-":
                        monkeys[name].Op = new Substract();
                        break;
                    case "*":
                        monkeys[name].Op = new Multiply();
                        break;
                    case "/":
                        monkeys[name].Op = new Divide();
                        break;
                }
            }
        }
        result = monkeys["root"].Value;

        return result;
    }

    public override object Part2(PuzzleInput input) {
        long result = 0;

        var lines = input.AsLineArray;
        Dictionary<string, Monkey> monkeys = new();
        foreach (var monkeyLine in input.AsLineArray) {
            var parts = monkeyLine.Split(": ");
            var name = parts[0];
            monkeys[name] = new Monkey() { Name = name };
        }
        var compares = new Monkey[2];
        foreach (var monkeyLine in input.AsLineArray) {
            var parts = monkeyLine.Split(": ");
            var name = parts[0];
            var instruction = parts[1].Split(' ');
            if (instruction.Length == 1) {
                monkeys[name].Num = int.Parse(instruction[0]);
            } else if (name == "root") {
                compares[0] = monkeys[instruction[0]];
                compares[1] = monkeys[instruction[2]];
            } else {
                monkeys[name].op1 = monkeys[instruction[0]];
                monkeys[name].op2 = monkeys[instruction[2]];
                switch (instruction[1]) {
                    case "+":
                        monkeys[name].Op = new Add();
                        break;
                    case "-":
                        monkeys[name].Op = new Substract();
                        break;
                    case "*":
                        monkeys[name].Op = new Multiply();
                        break;
                    case "/":
                        monkeys[name].Op = new Divide();
                        break;
                }
            }
        }

        var human = monkeys["humn"];

        var d1 = compares[0].DependsOn(human);
        var d2 = compares[1].DependsOn(human);
        if (d2) {
            compares = compares.Reverse().ToArray();
        }
        long constant = compares[1].Value;
        var variable = compares[0];

        result = compares[0].Solve(constant, human);
        human.Num = result;
        Debug.Assert(variable.Value == constant);

        return result;
    }
}
