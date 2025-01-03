using System.Drawing;

namespace RvB.AoC2018;

class Day15 : AoCDay {
    enum CellContent {
        Empty = 0,
        Wall = 1,
        Elf = 2,
        Goblin = 3
    }

    enum UnitType {
        Elf = 2,
        Goblin = 3
    }

    class Unit {
        public char Symbol { get; }
        public UnitType Type { get; }
        public Point Position { get; private set; }
        public int HitPoints { get; private set; } = 200;

        public Unit(UnitType type, char symbol, Point position) {
            Symbol = symbol;
            Type = type;
            Position = position;
        }

        public void DecreaseHitPoints(int n) {
            HitPoints -= n;
        }

        public void SetPosition(Point position) => Position = position;
    }

    class BattleField {
        private List<Unit> _units = [];
        public CellContent[,] Grid;
        public bool ElfHasDied = false;

        public BattleField(int width, int heigth) {
            Grid = new CellContent[width, heigth];
        }

        public BattleField(BattleField bf) {
            Grid = (CellContent[,])bf.Grid.Clone();
            _units = new(bf._units);
        }

        public void AddUnit(UnitType type, char symbol, Point position) {
            _units.Add(new Unit(type, symbol, position));
            if (type == UnitType.Elf)
                Grid[position.X, position.Y] = CellContent.Elf;
            else
                Grid[position.X, position.Y] = CellContent.Goblin;
        }

        public void MoveUnit(Unit u, Point q) {
            var c = Grid[u.Position.X, u.Position.Y];
            Grid[u.Position.X, u.Position.Y] = CellContent.Empty;
            u.SetPosition(q);
            Grid[u.Position.X, u.Position.Y] = c;
        }

        public void RemoveUnit(Unit u) {
            //Grid[u.Position.X, u.Position.Y] = CellContent.Empty;
            _units.Remove(u);
        }

        public void SortUnits() {
            _units.Sort((c, d) => {
                if (c.Position.Y < d.Position.Y)
                    return -1;
                if (c.Position.Y == d.Position.Y && c.Position.X < d.Position.X)
                    return -1;
                return 1;
            });
        }

        class Path {
            public Point Current;
            public Point First;
            public int Dist = 0;
            public Path(Point current, Point first, int dist) {
                Current = current;
                First = first;
                Dist = dist;
            }
        }

        Path? Check(Queue<Path> queue, Path p0, Point p1, CellContent typeToFind) {
            var next = new Path(p1, p1, p0.Dist + 1);
            if (!p0.First.IsEmpty)
                next.First = p0.First;

            var nType = Grid[p1.X, p1.Y];
            if (nType == typeToFind) {
                return p0;
            } else if (nType == CellContent.Empty) {
                queue.Enqueue(next);
            }
            return null;
        }

        public IEnumerable<Point> Neighbors(Point p) {
            yield return new Point(p.X, p.Y - 1);
            yield return new Point(p.X - 1, p.Y);
            yield return new Point(p.X + 1, p.Y);
            yield return new Point(p.X, p.Y + 1);
        }

        public bool HasAttackNeighbor(Unit u, CellContent typeToFind) {
            var neighbors = new List<Point>();
            foreach (var q in Neighbors(u.Position)) {
                if (Grid[q.X, q.Y] == typeToFind)
                    neighbors.Add(q);
            }
            if (neighbors.Count > 0) {
                foreach (var unit in _units) {
                    if (neighbors.Contains(unit.Position) && unit.HitPoints > 0) {
                        return true;
                    }
                }
            }
            return false;
        }

        public Unit? GetAttackNeighbor(Unit u, CellContent typeToFind) {
            var neighbors = new List<Point>();
            foreach (var q in Neighbors(u.Position)) {
                if (Grid[q.X, q.Y] == typeToFind)
                    neighbors.Add(q);
            }
            if (neighbors.Count > 0) {
                Unit? minHPUnit = null;
                foreach (var unit in _units) {
                    if (neighbors.Contains(unit.Position) && unit.HitPoints > 0) {
                        if (minHPUnit is null || unit.HitPoints < minHPUnit.HitPoints) {
                            minHPUnit = unit;
                        }
                    }
                }
                return minHPUnit;
            }
            return null;
        }

        public bool FindNextMove(in Unit u, CellContent typeToFind, out Point nextPosition) {
            var queue = new Queue<Path>();
            var visited = new Dictionary<Point, int>();
            //SortedList<int, Path> candidates = new SortedList<int, Path>();
            var candidates = new List<Path>();
            int minLength = int.MaxValue;
            queue.Enqueue(new Path(u.Position, Point.Empty, 0));
            while (queue.Count > 0) {
                var path = queue.Dequeue();
                var p0 = path.Current;
                if (visited.ContainsKey(p0)) {
                    continue;
                }
                visited.Add(p0, 1);

                foreach (var p1 in Neighbors(p0)) {
                    if (visited.ContainsKey(p1)) {
                        continue;
                    }
                    var q = Check(queue, path, p1, typeToFind);
                    if (q != null) {
                        //u.NextPosition = q.First;
                        //return true;
                        if (q.Dist < minLength) {
                            candidates.Clear();
                            candidates.Add(q);
                            minLength = q.Dist;
                        } else if (q.Dist == minLength) {
                            candidates.Add(q);
                        }
                        //candidates.Add(q.Dist, q);
                    }
                }
            }
            if (candidates.Count == 1) {
                nextPosition = candidates[0].First;
                return true;
            }
            if (candidates.Count > 1) {
                candidates.Sort((path1, path2) => {
                    if (path1.Current.Y < path2.Current.Y || (path1.Current.Y == path2.Current.Y && path1.Current.X < path2.Current.X))
                        return -1;
                    if (path1.Current == path2.Current) {
                        if (path1.First.Y < path2.First.Y || (path1.First.Y == path2.First.Y && path1.First.X < path2.First.X))
                            return -1;
                    }
                    return 1;
                });
                nextPosition = candidates[0].First;
                return true;
            }
            nextPosition = Point.Empty;
            return false;
        }

        public bool DoRound(int elfPower = 3, bool stopIfElfDied = false) {
            SortUnits();
            bool stuck = false;

            int elf = 0, goblin = 0;
            foreach (var unit in _units) {
                if (unit.Type == UnitType.Elf)
                    elf++;
                else
                    goblin++;
            }

            foreach (var unit in _units) {
                if (unit.HitPoints > 0) {
                    var match = (CellContent)((int)CellContent.Elf + (int)CellContent.Goblin - (int)Grid[unit.Position.X, unit.Position.Y]);
                    if (match == CellContent.Elf && elf == 0 || match == CellContent.Goblin && goblin == 0) {
                        stuck = true;
                        break;
                    }
                    if (!HasAttackNeighbor(unit, match)) {
                        if (FindNextMove(unit, match, out var nextPosition)) {
                            MoveUnit(unit, nextPosition);
                        }
                    }
                    var n = GetAttackNeighbor(unit, match);
                    if (n != null) {
                        if (n.HitPoints > 0) {
                            if (n.Type == UnitType.Goblin)
                                n.DecreaseHitPoints(elfPower);
                            else
                                n.DecreaseHitPoints(3);
                            if (n.HitPoints <= 0) {
                                Grid[n.Position.X, n.Position.Y] = CellContent.Empty;
                                if (n.Type == UnitType.Elf) {
                                    ElfHasDied = true;
                                    elf--;
                                    if (stopIfElfDied)
                                        return false;
                                } else
                                    goblin--;
                            }
                        }
                    }
                }
            }
            for (int u = _units.Count - 1; u >= 0; --u) {
                if (_units[u].HitPoints <= 0)
                    RemoveUnit(_units[u]);
            }
            return !stuck;
        }

        public void Display() {
            for (int y = 0; y < Grid.GetLength(1); ++y) {
                string lineScores = "\t";
                string line = "";
                for (int x = 0; x < Grid.GetLength(0); ++x) {
                    if (Grid[x, y] == CellContent.Wall) {
                        line += '#';
                    } else if (Grid[x, y] == CellContent.Elf) {
                        //line += 'E';
                        Unit u = _units.Where(u => u.Position.X == x && u.Position.Y == y).ToArray()[0];
                        line += u.Symbol;
                        lineScores += $"{u.Symbol}({u.HitPoints}) ";
                    } else if (Grid[x, y] == CellContent.Goblin) {
                        Unit u = _units.Where(u => u.Position.X == x && u.Position.Y == y).ToArray()[0];
                        line += u.Symbol;
                        lineScores += $"G({u.HitPoints}) ";
                    } else {
                        line += '.';
                    }
                }
                line += lineScores;
                Console.WriteLine(line);
            }
            Console.WriteLine();
        }

        public int HitPoints() => _units.Sum(u => u.HitPoints);
    }

    public override object Part1(PuzzleInput input) {
        string[] rows = input.GetLinesAsSpans().ToArray();
        var bf = new BattleField(rows[0].Length, rows.Length);
        int elf = 0, goblin = 0;
        for (int y = 0; y < rows.Length; ++y) {
            for (int x = 0; x < rows[y].Length; ++x) {
                if (rows[y][x] == '#') {
                    bf.Grid[x, y] = CellContent.Wall;
                } else {
                    if (rows[y][x] == 'G') {
                        char s = (char)('A' + goblin++);
                        bf.AddUnit(UnitType.Goblin, s, new Point(x, y));
                    } else if (rows[y][x] == 'E') {
                        char s = (char)('a' + elf++);
                        bf.AddUnit(UnitType.Elf, s, new Point(x, y));
                    }
                }
            }
        }
        //bf.Display();
        int round = 0;
        while (bf.DoRound()) {
            //bf.Display();
            round += 1;
        }
        int hitPoints = bf.HitPoints();
        return round * hitPoints;
    }

    public override object Part2(PuzzleInput input) {
        int result = 0;
        int elfPower = 4;
        //Console.WriteLine($"Elf Power={elfPower}");

        string[] rows = input.GetLinesAsSpans().ToArray();
        var bf0 = new BattleField(rows[0].Length, rows.Length);
        int elf = 0, goblin = 0;
        for (int y = 0; y < rows.Length; ++y) {
            for (int x = 0; x < rows[y].Length; ++x) {
                if (rows[y][x] == '#') {
                    bf0.Grid[x, y] = CellContent.Wall;
                } else {
                    if (rows[y][x] == 'G') {
                        char s = (char)('A' + goblin++);
                        bf0.AddUnit(UnitType.Goblin, s, new Point(x, y));
                    } else if (rows[y][x] == 'E') {
                        char s = (char)('a' + elf++);
                        bf0.AddUnit(UnitType.Elf, s, new Point(x, y));
                    }
                }
            }
        }

        while (true) {
            bf0 = new BattleField(rows[0].Length, rows.Length);
            elf = 0;
            goblin = 0;
            for (int y = 0; y < rows.Length; ++y) {
                for (int x = 0; x < rows[y].Length; ++x) {
                    if (rows[y][x] == '#') {
                        bf0.Grid[x, y] = CellContent.Wall;
                    } else {
                        if (rows[y][x] == 'G') {
                            char s = (char)('A' + goblin++);
                            bf0.AddUnit(UnitType.Goblin, s, new Point(x, y));
                        } else if (rows[y][x] == 'E') {
                            char s = (char)('a' + elf++);
                            bf0.AddUnit(UnitType.Elf, s, new Point(x, y));
                        }
                    }
                }
            }

            var bf = bf0;
            //bf.Display();
            int round = 0;
            while (bf.DoRound(elfPower)) {
                //bf.Display();
                round += 1;
            }

            if (!bf.ElfHasDied) {
                int hitPoints = bf.HitPoints();
                result = round * hitPoints;
                break;
            }
            elfPower++;
        }
        return result;
    }
}
