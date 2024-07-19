namespace RvB.AoC2022;

public class Day09 : AoCDay {
    struct Pos { public int X; public int Y; }

    public override object Part1(PuzzleInput input) {
        long result = 0;

        var hPos = new Pos() { X = 0, Y = 0 };
        var tPos = new Pos() { X = 0, Y = 0 };
        HashSet<Pos> visited = new() { tPos };
        foreach (var instruction in input.AsLineArray) {
            char direction = instruction[0];
            int len = int.Parse(instruction[2..]);
            for (int i = 0; i < len; i++) {
                switch (direction) {
                    case 'U':
                        hPos.Y += 1;
                        break;
                    case 'D':
                        hPos.Y -= 1;
                        break;
                    case 'L':
                        hPos.X -= 1;
                        break;
                    case 'R':
                        hPos.X += 1;
                        break;
                }
                if (Math.Abs(tPos.Y - hPos.Y) + Math.Abs(tPos.X - hPos.X) == 3) {
                    tPos.Y += Math.Sign(hPos.Y - tPos.Y);
                    tPos.X += Math.Sign(hPos.X - tPos.X);
                } else if (Math.Abs(tPos.Y - hPos.Y) == 2) {
                    tPos.Y += Math.Sign(hPos.Y - tPos.Y);
                } else if (Math.Abs(tPos.X - hPos.X) == 2) {
                    tPos.X += Math.Sign(hPos.X - tPos.X);
                }
                visited.Add(tPos);
            }
        }
        result = visited.Count;

        return result;
    }
    public override object Part2(PuzzleInput input) {
        long result = 0;

        Pos[] positions = new Pos[10];
        for (var p = 0; p < positions.Length; p++)
            positions[p] = new();

        HashSet<Pos> visited = new() { positions[^1] };
        foreach (var instruction in input.AsLineArray) {
            char direction = instruction[0];
            int len = int.Parse(instruction[2..]);
            for (int i = 0; i < len; i++) {
                switch (direction) {
                    case 'U':
                        positions[0].Y += 1;
                        break;
                    case 'D':
                        positions[0].Y -= 1;
                        break;
                    case 'L':
                        positions[0].X -= 1;
                        break;
                    case 'R':
                        positions[0].X += 1;
                        break;
                }
                for (var p = 1; p < positions.Length; p++) {
                    if (Math.Abs(positions[p].Y - positions[p - 1].Y) + Math.Abs(positions[p].X - positions[p - 1].X) >= 3) {
                        positions[p].Y += Math.Sign(positions[p - 1].Y - positions[p].Y);
                        positions[p].X += Math.Sign(positions[p - 1].X - positions[p].X);
                    } else if (Math.Abs(positions[p].Y - positions[p - 1].Y) == 2) {
                        positions[p].Y += Math.Sign(positions[p - 1].Y - positions[p].Y);
                    } else if (Math.Abs(positions[p].X - positions[p - 1].X) == 2) {
                        positions[p].X += Math.Sign(positions[p - 1].X - positions[p].X);
                    }
                    visited.Add(positions[^1]);
                }
            }
        }
        result = visited.Count;

        return result;
    }
}
