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
        public char Symbol;
        public UnitType Type;
        public Point Position;
        public int HitPoints = 200;
        public Point NextPosition;
        public Unit(UnitType type, char symbol, Point position) {
            Symbol = symbol;
            Type = type;
            Position = position;
        }
    }

    class BattleField {
        private List<Unit> Units = new List<Unit>();
        public CellContent[,] Grid;
        public bool ElfHasDied = false;
        public BattleField(int width, int heigth) {
            Grid = new CellContent[width, heigth];
        }
        public BattleField(CellContent[,] grid) {
            Grid = grid;
        }
        public void AddUnit(UnitType type, char symbol, Point position) {
            Units.Add(new Unit(type, symbol, position));
            if (type == UnitType.Elf)
                Grid[position.X, position.Y] = CellContent.Elf;
            else
                Grid[position.X, position.Y] = CellContent.Goblin;
        }
        public void MoveUnit(Unit u, Point q) {
            var c = Grid[u.Position.X, u.Position.Y];
            Grid[u.Position.X, u.Position.Y] = CellContent.Empty;
            u.Position = q;
            Grid[u.Position.X, u.Position.Y] = c;
        }
        public void RemoveUnit(Unit u) {
            //Grid[u.Position.X, u.Position.Y] = CellContent.Empty;
            Units.Remove(u);
        }
        public void SortUnits() {
            Units.Sort(delegate (Unit c, Unit d) { if (c.Position.Y < d.Position.Y) return -1; if (c.Position.Y == d.Position.Y && c.Position.X < d.Position.X) return -1; return 1; });
        }
        class Path {
            public Point Current;
            public Point First;
            public int Dist = 0;
            public Path(Point current, Point first, int dist) { Current = current; First = first; Dist = dist; }
        }
        Path Check(Queue<Path> queue, Path p0, Point p1, CellContent typeToFind) {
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
                foreach (var unit in Units) {
                    if (neighbors.Contains(unit.Position) && unit.HitPoints > 0) {
                        return true;
                    }
                }
            }
            return false;
        }
        public Unit GetAttackNeighbor(Unit u, CellContent typeToFind) {
            var neighbors = new List<Point>();
            foreach (var q in Neighbors(u.Position)) {
                if (Grid[q.X, q.Y] == typeToFind)
                    neighbors.Add(q);
            }
            if (neighbors.Count > 0) {
                var neighborUnits = new List<Unit>();
                foreach (var unit in Units) {
                    if (neighbors.Contains(unit.Position) && unit.HitPoints > 0) {
                        neighborUnits.Add(unit);
                    }
                }
                int minHP = int.MaxValue;
                foreach (var unit in neighborUnits) {
                    minHP = Math.Min(minHP, unit.HitPoints);
                }
                foreach (var unit in neighborUnits) {
                    if (unit.HitPoints == minHP) {
                        return unit;
                    }
                }
            }
            return null;
        }
        public bool FindNextMove(Unit u, CellContent typeToFind) {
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
                u.NextPosition = candidates[0].First;
                return true;
            } else if (candidates.Count > 1) {
                candidates.Sort(delegate (Path c, Path d) {
                    if (c.Current.Y < d.Current.Y || c.Current.Y == d.Current.Y && c.Current.X < d.Current.X)
                        return -1;
                    if (c.Current == d.Current) {
                        if (c.First.Y < d.First.Y || c.First.Y == d.First.Y && c.First.X < d.First.X)
                            return -1;
                    }
                    return 1;
                });
                u.NextPosition = candidates[0].First;
                int x = 0;
                return true;
            } else {
                u.NextPosition = Point.Empty;
                return false;
            }
        }
        public bool DoRound(int round, int elfPower = 3, bool stopIfElfDied = false) {
            SortUnits();
            bool stuck = false;

            int elf = 0, goblin = 0;
            foreach (var unit in Units) {
                if (unit.Type == UnitType.Elf)
                    elf++;
                else
                    goblin++;
            }

            foreach (var unit in Units) {
                if (unit.HitPoints > 0) {
                    var match = (CellContent)((int)CellContent.Elf + (int)CellContent.Goblin - (int)Grid[unit.Position.X, unit.Position.Y]);
                    unit.NextPosition = Point.Empty;
                    if (match == CellContent.Elf && elf == 0 || match == CellContent.Goblin && goblin == 0) {
                        stuck = true;
                        break;
                    }
                    if (!HasAttackNeighbor(unit, match)) {
                        if (FindNextMove(unit, match)) {
                            MoveUnit(unit, unit.NextPosition);
                        }
                    }
                    var n = GetAttackNeighbor(unit, match);
                    if (n != null) {
                        if (n.HitPoints > 0) {
                            if (n.Type == UnitType.Goblin)
                                n.HitPoints -= elfPower;
                            else
                                n.HitPoints -= 3;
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
            for (int u = Units.Count - 1; u >= 0; --u) {
                if (Units[u].HitPoints <= 0)
                    RemoveUnit(Units[u]);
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
                        Unit u = Units.Where(u => u.Position.X == x && u.Position.Y == y).ToArray()[0];
                        line += u.Symbol;
                        lineScores += $"{u.Symbol}({u.HitPoints}) ";
                    } else if (Grid[x, y] == CellContent.Goblin) {
                        Unit u = Units.Where(u => u.Position.X == x && u.Position.Y == y).ToArray()[0];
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
        public int HitPoints() {
            int sum = 0;
            foreach (var unit in Units) {
                sum += unit.HitPoints;
            }
            return sum;
        }
    }
    public override object Part1(PuzzleInput input) {
        string[] rows = input.AsLineArray;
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
        //Console.WriteLine($"Initial (Hit points={bf.HitPoints()})");
        bf.Display();
        int round = 0;
        while (bf.DoRound(++round)) {
            //Console.WriteLine($"After round {round} (Hit points={bf.HitPoints()}, Outcome={round * bf.HitPoints()})");
            bf.Display();
        }
        round--;
        int hitPoints = bf.HitPoints();
        return round * hitPoints;
    }

    public override object Part2(PuzzleInput input) {
        int result = 0;
        int elfPower = 4;
        while (true) {
            //Console.WriteLine($"Elf Power={elfPower}");
            string[] rows = input.AsLineArray;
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
            //Console.WriteLine($"Initial (Hit points={bf.HitPoints()})");
            //bf.Display();
            int round = 0;
            while (bf.DoRound(++round, elfPower)) {
                //Console.WriteLine($"After round {round} (Hit points={bf.HitPoints()}, Outcome={round * bf.HitPoints()})");
                //bf.Display();
            }
            round--;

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
