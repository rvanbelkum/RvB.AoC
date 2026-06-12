namespace RvB.Infi2025;

public class Day24 : AoCDay {
    enum StatementType {
        PushLiteral,
        PushSymbol,
        Add,
        JmpOs,
        Return
    }
    struct Statement {
        public StatementType Type;
        public int Value;

        public Statement(StatementType type) : this() => Type = type;
    }

    private static List<Statement> GenerateStatements(PuzzleInput input) {
        var statements = new List<Statement>();
        foreach (var line in input.GetLines()) {
            if (line == "ret") {
                statements.Add(new(StatementType.Return));
            } else if (line == "add") {
                statements.Add(new(StatementType.Add));
            } else {
                var parts = line.Split(' ');
                if (parts[0] == "push") {
                    if (int.TryParse(parts[1], out var value)) {
                        statements.Add(new(StatementType.PushLiteral) { Value = value });
                    } else {
                        value = (parts[1] == "x") ? 0 : (parts[1] == "y" ? 1 : 2);
                        statements.Add(new(StatementType.PushSymbol) { Value = value });
                    }
                } else if (parts[0] == "jmpos") {
                    statements.Add(new(StatementType.JmpOs) { Value = int.Parse(parts[1]) });
                } else {
                    throw new NotImplementedException();
                }
            }
        }
        return statements;
    }

    private static int CalculateValue(List<Statement> program, int x, int y, int z) {
        int[] coord = [x, y, z];
        var stack = new Stack<int>();
        var pc = 0;
        var stmt = program[pc];
        while (stmt.Type != StatementType.Return) {
            switch (stmt.Type) {
                case StatementType.PushSymbol: {
                    stack.Push(coord[stmt.Value]);
                    break;
                }
                case StatementType.PushLiteral:
                    stack.Push(stmt.Value);
                    break;
                case StatementType.Add:
                    stack.Push(stack.Pop() + stack.Pop());
                    break;
                case StatementType.JmpOs: {
                    var value = stack.Pop();
                    if (value >= 0) {
                        pc += stmt.Value;
                    }
                    break;
                }
            }
            stmt = program[++pc];
        }
        return stack.Pop();
    }

    public override object? Part1(PuzzleInput input) {
        var program = GenerateStatements(input);
        var sum = 0;
        foreach (var (x, y, z) in Cartesian.Product(Enumerable.Range(0, 30), Enumerable.Range(0, 30), Enumerable.Range(0, 30))) {
            sum += CalculateValue(program, x, y, z);
        }
        return sum;
    }

    public override object? Part2(PuzzleInput input) {
        var program = GenerateStatements(input);
        var points = new HashSet<(int x, int y, int z)>();
        foreach (var (x, y, z) in Cartesian.Product(Enumerable.Range(0, 30), Enumerable.Range(0, 30), Enumerable.Range(0, 30))) {
            var result = CalculateValue(program, x, y, z);
            if (result > 0) {
                points.Add((x, y, z));
            }
        }
        var clouds = 0;
        while (points.Count > 0) {
            var point = points.First();
            points.Remove(point);
            var toDo = new Queue<(int, int, int)>();
            toDo.Enqueue(point);
            while (toDo.TryDequeue(out point)) {
                foreach (var (dx, dy, dz) in Cartesian.Product([-1, 0, 1], [-1, 0, 1], [-1, 0, 1])) {
                    var neighbor = (point.x + dx, point.y + dy, point.z + dz);
                    if (points.Remove(neighbor)) {
                        toDo.Enqueue(neighbor);
                    }
                }
            }
            clouds += 1;
        }
        return clouds;
    }
}
