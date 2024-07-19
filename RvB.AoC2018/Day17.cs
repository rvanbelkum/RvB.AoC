using System.Drawing;
using System.Text.RegularExpressions;

namespace RvB.AoC2018;

class Day17 : AoCDay {
    class Grid {
        char[,] grid;
        int leftOffset;
        int topOffset;
        Dictionary<Point, bool> reachable = new Dictionary<Point, bool>();
        public Grid(Point leftTop, Point rightBottom) {
            grid = new char[rightBottom.X - leftTop.X + 1, rightBottom.Y - leftTop.Y + 1];
            leftOffset = leftTop.X;
            topOffset = leftTop.Y;
        }
        public int ReachableCount { get { return reachable.Count; } }
        public int ReachableCountFixed {
            get {
                return reachable.Values.Where(x => x).Count();
            }
        }
        public bool AlreadyReachable(Point p) {
            return reachable.ContainsKey(p);
        }
        public void AddReachable(Point p) {
            //if (p == new Point(78+leftOffset, 417+topOffset)) Debugger.Break();
            if (!reachable.ContainsKey(p)) {
                reachable.Add(p, true);
            }
        }
        public bool GetReachable(Point p) {
            return reachable[p];
        }
        public void SetReachable(Point p) {
            reachable[p] = false;
        }
        public int MinX { get { return leftOffset; } }
        public int MaxX { get { return grid.GetLength(0) - 1 + leftOffset; } }
        public int MaxY { get { return grid.GetLength(1) - 1 + topOffset; } }
        public void SetCell(Point p, char c) { grid[p.X - leftOffset, p.Y - topOffset] = c; }
        public char GetCell(Point p) { return grid[p.X - leftOffset, p.Y - topOffset]; }
        public void DisplayGrid() {
            int w = grid.GetLength(0);
            int h = grid.GetLength(1);
            for (int y = 0; y < h; ++y) {
                for (int x = 0; x < w; ++x) {
                    if (grid[x, y] == '#')
                        Console.Write("#");
                    else if (reachable.ContainsKey(new Point(x + leftOffset, y + topOffset))) {
                        if (reachable[new Point(x + leftOffset, y + topOffset)])
                            Console.Write("~");
                        else
                            Console.Write("|");
                    } else
                        Console.Write(".");
                }
                Console.WriteLine();
            }
        }
    }
    bool PourHorz(Grid grid, Point start) {
        bool result = true;
        var added = new List<Point>();
        var next = new Point(start.X - 1, start.Y);
        while (next.X >= grid.MinX && grid.GetCell(next) != '#') {
            if (grid.AlreadyReachable(next)) {
                result = grid.GetReachable(next);
                break;
            }
            grid.AddReachable(next);
            added.Add(next);
            if (next.Y < grid.MaxY && grid.GetCell(new Point(next.X, next.Y + 1)) != '#') {
                if (!PourVert(grid, next)) {
                    result = false;
                    break;
                }
            }
            next.X--;
        }
        next = new Point(start.X + 1, start.Y);
        while (next.X <= grid.MaxX && grid.GetCell(next) != '#') {
            if (grid.AlreadyReachable(next)) {
                result = grid.GetReachable(next);
                break;
            }
            grid.AddReachable(next);
            added.Add(next);
            if (next.Y < grid.MaxY && grid.GetCell(new Point(next.X, next.Y + 1)) != '#') {
                if (!PourVert(grid, next)) {
                    result = false;
                    break;
                }
            }
            next.X++;
        }
        if (result == false) {
            foreach (var p in added) {
                grid.SetReachable(p);
            }
        }
        return result;
    }
    bool PourVert(Grid grid, Point start) {
        var next = new Point(start.X, start.Y + 1);
        var added = new List<Point>();
        bool result = true;
        while (!grid.AlreadyReachable(next) && next.Y <= grid.MaxY && grid.GetCell(next) != '#') {
            grid.AddReachable(next);
            added.Add(next);
            next.Y++;
        }
        if (next.Y > grid.MaxY)
            result = false;
        else if (grid.AlreadyReachable(next))
            result = grid.GetReachable(next);
        if (result == true) {
            next.Y--;
            while (next.Y > start.Y) {
                if (!PourHorz(grid, next)) {
                    result = false;
                    break;
                }
                added.Remove(next);
                next.Y--;
            }
        }
        if (result == false) {
            foreach (var p in added) {
                grid.SetReachable(p);
            }
        }
        return result;
    }
    public override object Part1(PuzzleInput input) {
        var re = new Regex(@"([xy])=(\d+), ([xy])=(\d+)\.\.(\d+)");
        string[] items = input.AsLineArray;
        int minX = int.MaxValue, maxX = int.MinValue;
        int minY = int.MaxValue, maxY = int.MinValue;
        foreach (string item in items) {
            var m = re.Match(item);
            if (m.Groups[1].Value == "x") {
                minX = Math.Min(minX, int.Parse(m.Groups[2].Value));
                maxX = Math.Max(maxX, int.Parse(m.Groups[2].Value));

                minY = Math.Min(minY, int.Parse(m.Groups[4].Value));
                maxY = Math.Max(maxY, int.Parse(m.Groups[5].Value));
            } else {
                minY = Math.Min(minY, int.Parse(m.Groups[2].Value));
                maxY = Math.Max(maxY, int.Parse(m.Groups[2].Value));

                minX = Math.Min(minX, int.Parse(m.Groups[4].Value));
                maxX = Math.Max(maxX, int.Parse(m.Groups[5].Value));
            }
        }
        Console.WriteLine($"({minX},{minY})-({maxX},{maxY})");

        minX--;
        maxX++;
        var grid = new Grid(new Point(minX, 1), new Point(maxX, maxY));
        foreach (string item in items) {
            var m = re.Match(item);
            if (m.Groups[1].Value == "x") {
                int x = int.Parse(m.Groups[2].Value);
                int y1 = int.Parse(m.Groups[4].Value);
                int y2 = int.Parse(m.Groups[5].Value);
                for (int y = y1; y <= y2; ++y) {
                    grid.SetCell(new Point(x, y), '#');
                }
            } else {
                int y = int.Parse(m.Groups[2].Value);
                int x1 = int.Parse(m.Groups[4].Value);
                int x2 = int.Parse(m.Groups[5].Value);
                for (int x = x1; x <= x2; ++x) {
                    grid.SetCell(new Point(x, y), '#');
                }
            }

        }
        var waterSource = new Point(500, 0);
        var reachable = new List<Point>();
        PourVert(grid, waterSource);

        grid.DisplayGrid();
        return $"Reachable={grid.ReachableCount}, Reachable Fixed={grid.ReachableCountFixed}";
    }

    public override object Part2(PuzzleInput input) {
        return 0;
    }
}
