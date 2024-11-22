namespace RvB.AoC2022;

public class Day12 : AoCDay {
    struct Pos {
        public int X;
        public int Y;
        public static Pos operator +(Pos pos1, Pos pos2) => new() { X = pos1.X + pos2.X, Y = pos1.Y + pos2.Y };
        public static bool operator ==(Pos pos1, Pos pos2) => pos1.X == pos2.X && pos1.Y == pos2.Y;
        public static bool operator !=(Pos pos1, Pos pos2) => !(pos1 == pos2);

        public override bool Equals(object? obj) {
            return obj is Pos pos && this == pos;
        }

        public override int GetHashCode() {
            return HashCode.Combine(X, Y);
        }
    }
    struct Visit {
        public Pos Pos;
        public int Dist;
    }
    static Pos[] s_directions = new Pos[] {
        new Pos(){ X = 1, Y = 0 },
        new Pos(){ X = -1, Y = 0 },
        new Pos(){ X = 0, Y = 1 },
        new Pos(){ X = 0, Y = -1 }
    };

    public override object Part1(PuzzleInput input) {
        long result = 0;

        Pos pos = new();
        Pos endPos = new();
        var grid = input.AsLineArray.Select(l => l.Select(c => c - 'a').ToArray()).ToArray();
        for (int r = 0; r < grid.Length; r++) {
            for (int c = 0; c < grid[r].Length; c++) {
                if (grid[r][c] == 'S' - 'a') {
                    pos = new Pos() { X = c, Y = r };
                    grid[r][c] = 0;
                } else if (grid[r][c] == 'E' - 'a') {
                    endPos = new Pos() { X = c, Y = r };
                    grid[r][c] = 25;
                }
            }
        }

        HashSet<Pos> visited = new();
        List<Visit> toInspect = new() { new() { Pos = pos, Dist = 0 } };

        bool done = false;
        while (!done && toInspect.Count > 0) {
            var visit = toInspect.OrderBy(i => i.Dist).First();
            toInspect.Remove(visit);
            pos = visit.Pos;
            if (visited.Contains(pos))
                continue;
            visited.Add(pos);
            foreach (var dir in s_directions) {
                var newPos = pos + dir;
                if (newPos.X < 0 || newPos.Y < 0 || newPos.Y >= grid.Length || newPos.X >= grid[0].Length)
                    continue;
                if (grid[newPos.Y][newPos.X] == grid[pos.Y][pos.X] + 1 || grid[newPos.Y][newPos.X] <= grid[pos.Y][pos.X]) {
                    if (newPos == endPos) {
                        done = true;
                        result = visit.Dist + 1;
                        break;
                    }
                    toInspect.Add(new() { Pos = newPos, Dist = visit.Dist + 1 });
                }
            }
        }

        return result;
    }
    public override object Part2(PuzzleInput input) {
        long result = 0;

        Pos endPos = new();
        var grid = input.AsLineArray.Select(l => l.Select(c => c - 'a').ToArray()).ToArray();
        for (int r = 0; r < grid.Length; r++) {
            for (int c = 0; c < grid[r].Length; c++) {
                if (grid[r][c] == 'S' - 'a') {
                    grid[r][c] = 0;
                } else if (grid[r][c] == 'E' - 'a') {
                    endPos = new Pos() { X = c, Y = r };
                    grid[r][c] = 25;
                }
            }
        }

        HashSet<Pos> visited = new();
        List<Visit> toInspect = new() { new() { Pos = endPos, Dist = 0 } };

        bool done = false;
        while (!done && toInspect.Count > 0) {
            var visit = toInspect.OrderBy(i => i.Dist).First();
            toInspect.Remove(visit);
            var pos = visit.Pos;
            if (visited.Contains(pos))
                continue;
            visited.Add(pos);
            foreach (var dir in s_directions) {
                var newPos = pos + dir;
                if (newPos.X < 0 || newPos.Y < 0 || newPos.Y >= grid.Length || newPos.X >= grid[0].Length)
                    continue;
                if (grid[newPos.Y][newPos.X] == grid[pos.Y][pos.X] - 1 || grid[newPos.Y][newPos.X] >= grid[pos.Y][pos.X]) {
                    if (grid[newPos.Y][newPos.X] == 0) {
                        done = true;
                        result = visit.Dist + 1;
                        break;
                    }
                    toInspect.Add(new() { Pos = newPos, Dist = visit.Dist + 1 });
                }
            }
        }

        return result;
    }
}
