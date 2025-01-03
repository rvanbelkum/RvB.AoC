using System.Drawing;
using System.Text.RegularExpressions;

namespace RvB.AoC2018;

class Day17 : AoCDay {
    class Grid {
        private readonly char[,] _grid;
        private readonly int _leftOffset;
        private readonly int _topOffset;
        private readonly Dictionary<Point, bool> _reachable = [];

        public Grid(Point leftTop, Point rightBottom) {
            _grid = new char[rightBottom.X - leftTop.X + 1, rightBottom.Y - leftTop.Y + 1];
            _leftOffset = leftTop.X;
            _topOffset = leftTop.Y;
        }
        public int ReachableCount { get { return _reachable.Count; } }
        public int ReachableCountFixed {
            get {
                return _reachable.Values.Where(x => x).Count();
            }
        }
        public int MinX { get { return _leftOffset; } }
        public int MaxX { get { return _grid.GetLength(0) - 1 + _leftOffset; } }
        public int MaxY { get { return _grid.GetLength(1) - 1 + _topOffset; } }
        public void SetCell(Point p, char c) { _grid[p.X - _leftOffset, p.Y - _topOffset] = c; }
        public char GetCell(Point p) { return _grid[p.X - _leftOffset, p.Y - _topOffset]; }

        public bool PourHorz(Point start) {
            bool result = true;
            var added = new List<Point>();
            var next = new Point(start.X - 1, start.Y);
            while (next.X >= MinX && GetCell(next) != '#') {
                if (_reachable.TryGetValue(next, out var r)) {
                    result = r;
                    break;
                }
                _reachable[next] = true;
                added.Add(next);
                if (next.Y < MaxY && GetCell(new Point(next.X, next.Y + 1)) != '#') {
                    if (!PourVert(next)) {
                        result = false;
                        break;
                    }
                }
                next.X--;
            }
            next = new Point(start.X + 1, start.Y);
            while (next.X <= MaxX && GetCell(next) != '#') {
                if (_reachable.TryGetValue(next, out var r)) {
                    result = r;
                    break;
                }
                _reachable[next] = true;
                added.Add(next);
                if (next.Y < MaxY && GetCell(new Point(next.X, next.Y + 1)) != '#') {
                    if (!PourVert(next)) {
                        result = false;
                        break;
                    }
                }
                next.X++;
            }
            if (!result) {
                foreach (var p in added) {
                    _reachable[p] = false;
                }
            }
            return result;
        }

        public bool PourVert(Point start) {
            var next = new Point(start.X, start.Y + 1);
            var added = new List<Point>();
            bool result = true;
            while (next.Y <= MaxY && GetCell(next) != '#' && _reachable.TryAdd(next, true)) {
                added.Add(next);
                next.Y++;
            }
            if (next.Y > MaxY)
                result = false;
            else if (_reachable.TryGetValue(next, out var r))
                result = r;
            if (result) {
                next.Y--;
                while (next.Y > start.Y) {
                    if (!PourHorz(next)) {
                        result = false;
                        break;
                    }
                    added.Remove(next);
                    next.Y--;
                }
            }
            if (!result) {
                foreach (var p in added) {
                    _reachable[p] = false;
                }
            }
            return result;
        }

        public void DisplayGrid() {
            int w = _grid.GetLength(0);
            int h = _grid.GetLength(1);
            for (int y = 0; y < h; ++y) {
                for (int x = 0; x < w; ++x) {
                    if (_grid[x, y] == '#') {
                        Console.Write("#");
                    } else if (_reachable.TryGetValue(new Point(x + _leftOffset, y + _topOffset), out var r)) {
                        if (r)
                            Console.Write("~");
                        else
                            Console.Write("|");
                    } else {
                        Console.Write(".");
                    }
                }
                Console.WriteLine();
            }
        }
    }

    public override object Part1(PuzzleInput input) {
        var re = new Regex(@"([xy])=(\d+), ([xy])=(\d+)\.\.(\d+)");
        int minX = int.MaxValue, maxX = int.MinValue;
        int minY = int.MaxValue, maxY = int.MinValue;
        foreach (var item in input.GetLinesAsSpans()) {
            var m = re.Match(item.ToString());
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

        minX--;
        maxX++;
        var grid = new Grid(new Point(minX, 1), new Point(maxX, maxY));
        foreach (var item in input.GetLinesAsSpans()) {
            var m = re.Match(item.ToString());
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
        var waterSource = new Point(500, minY - 1);
        var reachable = new List<Point>();
        grid.PourVert(waterSource);

        return grid.ReachableCount;
    }

    public override object Part2(PuzzleInput input) {
        var re = new Regex(@"([xy])=(\d+), ([xy])=(\d+)\.\.(\d+)");
        int minX = int.MaxValue, maxX = int.MinValue;
        int minY = int.MaxValue, maxY = int.MinValue;
        foreach (var item in input.GetLinesAsSpans()) {
            var m = re.Match(item.ToString());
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

        minX--;
        maxX++;
        var grid = new Grid(new Point(minX, 1), new Point(maxX, maxY));
        foreach (var item in input.GetLinesAsSpans()) {
            var m = re.Match(item.ToString());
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
        var waterSource = new Point(500, minY-1);
        grid.PourVert(waterSource);

        return grid.ReachableCountFixed;
    }
}
