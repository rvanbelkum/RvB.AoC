using System.Diagnostics;

namespace RvB.AoC2022;

public class Day23 : AoCDay {
    struct Position {
        public int X;
        public int Y;
        public Position(int x, int y) {
            X = x;
            Y = y;
        }
    }
    class Elve {
        static Position[] s_dirs = new Position[] {
            new(0, -1),
            new(0, 1),
            new(-1, 0),
            new(1, 0)
        };
        int _dirIndex = 0;

        public Position Position { get; set; }
        public Elve(int x, int y) {
            Position = new(x, y);
        }
        public Position? Choose(Dictionary<Position, Elve> elves) {
            int dirIndex = _dirIndex;
            _dirIndex = (_dirIndex + 1) % s_dirs.Length;

            bool ok = true;
            for (int y = -1; ok && y <= 1; ++y) {
                for (int x = -1; x <= 1; ++x) {
                    if (x == 0 && y == 0)
                        continue;
                    if (elves.ContainsKey(new(Position.X + x, Position.Y + y))) {
                        ok = false;
                        break;
                    }
                }
            }
            if (ok)
                return null;

            for (int d = 0; d < s_dirs.Length; ++d) {
                var dir = s_dirs[(dirIndex + d) % s_dirs.Length];
                ok = true;
                if (dir.X == 0) {
                    for (int x = -1; x <= 1; ++x) {
                        if (elves.ContainsKey(new(Position.X + x, Position.Y + dir.Y))) {
                            ok = false;
                            break;
                        }
                    }
                } else {
                    for (int y = -1; y <= 1; ++y) {
                        if (elves.ContainsKey(new(Position.X + dir.X, Position.Y + y))) {
                            ok = false;
                            break;
                        }
                    }
                }
                if (ok)
                    return new(Position.X + dir.X, Position.Y + dir.Y);
            }
            return null;
        }
    }
    class Elve2 {
        static Position[] s_dirs = new Position[] {
            new(0, -1),
            new(0, 1),
            new(-1, 0),
            new(1, 0)
        };
        int _dirIndex = 0;

        public (int,int) Position { get; set; }
        public Elve2(int x, int y) {
            Position = new(x, y);
        }
        public (int,int)? Choose(Dictionary<(int,int), Elve2> elves) {
            int dirIndex = _dirIndex;
            _dirIndex = (_dirIndex + 1) % s_dirs.Length;

            bool ok = true;
            for (int y = -1; ok && y <= 1; ++y) {
                for (int x = -1; x <= 1; ++x) {
                    if (x == 0 && y == 0)
                        continue;
                    if (elves.ContainsKey((Position.Item1 + x, Position.Item2 + y))) {
                        ok = false;
                        break;
                    }
                }
            }
            if (ok)
                return null;

            for (int d = 0; d < s_dirs.Length; ++d) {
                var dir = s_dirs[(dirIndex + d) % s_dirs.Length];
                ok = true;
                if (dir.X == 0) {
                    for (int x = -1; x <= 1; ++x) {
                        if (elves.ContainsKey((Position.Item1 + x, Position.Item2 + dir.Y))) {
                            ok = false;
                            break;
                        }
                    }
                } else {
                    for (int y = -1; y <= 1; ++y) {
                        if (elves.ContainsKey((Position.Item1 + dir.X, Position.Item2 + y))) {
                            ok = false;
                            break;
                        }
                    }
                }
                if (ok)
                    return (Position.Item1 + dir.X, Position.Item2 + dir.Y);
            }
            return null;
        }
    }
    public override object Part1(PuzzleInput input) {
        long result = 0;
        bool draw = false;

        int row = 0;
        var elveDict = new Dictionary<Position, Elve>();

        foreach (var line in input.AsLineArray) {
            foreach (var col in line.Select((c, i) => new { c, i }).Where(p => p.c == '#').Select(p => p.i)) {
                elveDict.Add(new(col, row), new(col, row));
            }
            row += 1;
        }

        for (var round = 0; round < 10; ++round) {
            Dictionary<Position, List<Elve>> choicesByPos = new();
            foreach (var elve in elveDict.Values) {
                var p = elve.Choose(elveDict);
                if (p.HasValue) {
                    //Console.WriteLine($"({elve.Position.X}, {elve.Position.Y}) => ({p.Value.X}, {p.Value.Y})");
                    if (choicesByPos.TryGetValue(p.Value, out var choices)) {
                        choices.Add(elve);
                    } else {
                        choicesByPos[p.Value] = new() { elve };
                    }
                }
            }
            foreach (var x in choicesByPos.Where(c => c.Value.Count == 1)) {
                foreach (var elve in x.Value) {
                    bool b = elveDict.Remove(elve.Position);
                    Debug.Assert(b);
                    elveDict.Add(x.Key, elve);
                    elve.Position = x.Key;
                }
            }
            if (draw) {
                var minXd = elveDict.Keys.Min(e => e.X);
                var maxXd = elveDict.Keys.Max(e => e.X);
                var minYd = elveDict.Keys.Min(e => e.Y);
                var maxYd = elveDict.Keys.Max(e => e.Y);
                Console.WriteLine($"After round: {round + 1}");
                for (var y = minYd; y <= maxYd; ++y) {
                    for (var x = minXd; x <= maxXd; ++x) {
                        if (elveDict.ContainsKey(new(x, y))) {
                            Console.Write('#');
                        } else
                            Console.Write('.');
                    }
                    Console.WriteLine();
                }
                Console.WriteLine();
            }
        }
        var minX = elveDict.Keys.Min(e => e.X);
        var maxX = elveDict.Keys.Max(e => e.X);
        var minY = elveDict.Keys.Min(e => e.Y);
        var maxY = elveDict.Keys.Max(e => e.Y);
        result = (maxX - minX + 1) * (maxY - minY + 1) - elveDict.Count;

        return result;
    }

    public override object Part2(PuzzleInput input) {
        long result = 0;

        int row = 0;
        var elveDict = new Dictionary<(int,int), Elve2>();

        foreach (var line in input.AsLineArray) {
            foreach (var col in line.Select((c, i) => new { c, i }).Where(p => p.c == '#').Select(p => p.i)) {
                elveDict.Add(new(col, row), new(col, row));
            }
            row += 1;
        }

        var round = 1;
        while (true) {
            Dictionary<(int,int), List<Elve2>> choicesByPos = new();
            foreach (var elve in elveDict.Values) {
                var p = elve.Choose(elveDict);
                if (p.HasValue) {
                    if (choicesByPos.TryGetValue(p.Value, out var choices)) {
                        choices.Add(elve);
                    } else {
                        choicesByPos[p.Value] = new() { elve };
                    }
                }
            }
            bool moved = false;
            foreach (var x in choicesByPos.Where(c => c.Value.Count == 1)) {
                foreach (var elve in x.Value) {
                    bool b = elveDict.Remove(elve.Position);
                    Debug.Assert(b);
                    elveDict.Add(x.Key, elve);
                    elve.Position = x.Key;
                    moved = true;
                }
            }
            if (!moved)
                break;
            round += 1;
        }
        var minX = elveDict.Keys.Min(e => e.Item1);
        var maxX = elveDict.Keys.Max(e => e.Item1);
        var minY = elveDict.Keys.Min(e => e.Item2);
        var maxY = elveDict.Keys.Max(e => e.Item2);
        result = round;

        return result;
    }
}
