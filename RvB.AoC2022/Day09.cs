namespace RvB.AoC2022;

using Pos = (int X, int Y);

public class Day09 : AoCDay {
    public override object Part1(PuzzleInput input) {
        Pos hPos = (0, 0);
        Pos tPos = (0, 0);
        HashSet<Pos> visited = [tPos];
        foreach (var instruction in input.GetLinesAsSpans()) {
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
        return visited.Count;
    }

    public override object Part2(PuzzleInput input) {
        Pos[] positions = new Pos[10];

        HashSet<Pos> visited = [positions[^1]];
        foreach (var instruction in input.GetLinesAsSpans()) {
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
        return visited.Count;
    }
}
