using System.Text.RegularExpressions;

namespace RvB.AoC2022;

public class Day22 : AoCDay {
    public override object Part1(PuzzleInput input) {
        long result = 0;

        var (section1, section2) = input.AsSections();
        var gridLines = section1.GetLines().ToArray();
        char[][] grid = new char[gridLines.Length][];
        int lineNr = 0;
        foreach (var line in gridLines) {
            grid[lineNr++] = line.AsEnumerable().ToArray();
        }
        int y = 0;
        int x = grid[y].Select((c, i) => new { c, i }).Where(p => p.c == '.').Select(p => p.i).First();

        var directions = section2.AsStringRange();

        var dirs = new (int, int)[] { (1, 0), (0, 1), (-1, 0), (0, -1) };
        int dirIndex = 0;
        while (directions.Length > 0) {
            var l = 0;
            while (directions.Length > 0 && char.IsDigit(directions[0])) {
                l = 10 * l + (directions[0] - '0');
                directions = directions.Slice(1);
            }
            var (dx, dy) = dirs[dirIndex];
            for (int i = 0; i < l; i++) {
                var (x1, y1) = (x + dx, y + dy);
                if (y1 < 0 || y1 >= grid.Length || x1 < 0 || x1 >= grid[y1].Length || grid[y1][x1] == ' ') {
                    if (dx == 1) {
                        x1 = 0;
                    } else if (dx == -1) {
                        x1 = grid[y1].Length - 1;
                    } else if (dy == 1) {
                        y1 = 0;
                    } else if (dy == -1) {
                        y1 = grid.Length - 1;
                    }
                    while (x1 >= grid[y1].Length || grid[y1][x1] == ' ') {
                        (x1, y1) = (x1 + dx, y1 + dy);
                    }
                }
                if (grid[y1][x1] == '.') {
                    (x, y) = (x1, y1);
                } else if (grid[y1][x1] == '#') {
                    break;
                }
            }
            if (directions.Length > 0) {
                if (directions[0] == 'R') {
                    dirIndex = (dirIndex + 1) % dirs.Length;
                } else {
                    dirIndex = (dirIndex + dirs.Length - 1) % dirs.Length;
                }
                directions = directions.Slice(1);
            }
        }
        result = 1000 * (y + 1) + 4 * (x + 1) + dirIndex;

        return result;
    }

    public override object Part2(PuzzleInput input) {
        long result = 0;

        int blockSize = 50;
        var (section1, section2) = input.AsSections();
        var gridLines = section1.GetLines().ToArray();
        char[][] grid = new char[gridLines.Length][];
        int lineNr = 0;
        foreach (var line in gridLines) {
            grid[lineNr++] = line.AsEnumerable().ToArray();
        }
        int y = 0;
        int x = grid[y].Select((c, i) => new { c, i }).Where(p => p.c == '.').Select(p => p.i).First();

        var directions = section2.AsStringRange();

        var dirs = new (int, int)[] { (1, 0), (0, 1), (-1, 0), (0, -1) };
        int dirIndex = 0;

        /*
         * Layout:
         *      1  2
         *      3
         *    4 5
         *    6
         * 
         * BLOCK 2 > 5: (x,y,>) => (2 * BS - 1, 3 * BS - y - 1, <)
         * BLOCK 3 > 2: (x,y,>) => (BS + y, BS - 1, ^)
         * BLOCK 5 > 2: (x,y,>) => (3 * BS - 1, 3 * BS - y1 - 1, <)
         * BLOCK 6 > 5: (x,y,>) => (y1 - 2 * BS, 3 * BS - 1, ^)
         * 
         * BLOCK 6 v 2: (x,y,v) => (2 * BS + x, 0, v)
         * BLOCK 5 v 6: (x,y,v) => (BS -1, 2 * BS + x, <)
         * BLOCK 2 v 3: (x,y,v) => (2 * BS -1, x - BS, <)
         * 
         * BLOCK 1 < 4: (x,y,<) => (0, 3 * BS - y - 1, >)
         * BLOCK 3 < 4: (x,y,<) => (y - BS, 2 * BS, v)
         * BLOCK 4 < 1: (x,y,<) => (BS, 3 * BS - y - 1, >)
         * BLOCK 6 < 1: (x,y,<) => (y - 2 * BS, 0, v) 
         * 
         * BLOCK 4 ^ 3: (x,y,^) => (BS, BS + x, >)
         * BLOCK 1 ^ 6: (x,y,^) => (0, 2 * BS + x, >)
         * BLOCK 2 ^ 6: (x,y,^) => (x - 2 * BS, 4 * BS - 1, ^)
         */

        int BS = blockSize;
        var Right = new Func<(int, int), (int, int, int)>[] {
            (c) => (2 * BS - 1, 3 * BS - c.Item2 - 1, 2),
            (c) => (BS + c.Item2, BS - 1, 3),
            (c) => (3 * BS - 1, 3 * BS - c.Item2 - 1, 2),
            (c) => (c.Item2 - 2 * BS, 3 * BS - 1, 3)
        };
        var Bottom = new Func<(int, int), (int, int, int)>[] {
            (c) => (2 * BS + c.Item1, 0, 1),
            (c) => (BS -1, 2 * BS + c.Item1, 2),
            (c) => (2 * BS -1, c.Item1 - BS, 2)
        };
        var Left = new Func<(int, int), (int, int, int)>[] {
            (c) => (0, 3 * BS - c.Item2 - 1, 0),
            (c) => (c.Item2 - BS, 2 * BS, 1),
            (c) => (BS, 3 * BS - c.Item2 - 1, 0),
            (c) => (c.Item2 - 2 * BS, 0, 1)
        };
        var Top = new Func<(int, int), (int, int, int)>[] {
            (c) => (BS, BS + c.Item1, 0),
            (c) => (0, 2 * BS + c.Item1, 0),
            (c) => (c.Item1 - 2 * BS, 4 * BS - 1, 3)
        };

        while (directions.Length > 0) {
            var l = 0;
            while (directions.Length > 0 && char.IsDigit(directions[0])) {
                l = 10 * l + (directions[0] - '0');
                directions = directions.Slice(1);
            }
            var (dx, dy) = dirs[dirIndex];
            for (int i = 0; i < l; i++) {
                var (x1, y1) = (x + dx, y + dy);
                int newDirIndex = dirIndex;
                if (y1 < 0 || y1 >= grid.Length || x1 < 0 || x1 >= grid[y1].Length || grid[y1][x1] == ' ') {
                    if (dx > 0) {
                        int row = y1 / blockSize;
                        (x1, y1, newDirIndex) = Right[row]((x1, y1));
                    } else if (dy > 0) {
                        int col = x1 / blockSize;
                        (x1, y1, newDirIndex) = Bottom[col]((x1, y1));
                    } else if (dx < 0) {
                        int row = y1 / blockSize;
                        (x1, y1, newDirIndex) = Left[row]((x1, y1));
                    } else { //if (dy < 0) {
                        int col = x1 / blockSize;
                        (x1, y1, newDirIndex) = Top[col]((x1, y1));
                    }
                    (dx, dy) = dirs[newDirIndex];
                }
                if (grid[y1][x1] == '.') {
                    (x, y) = (x1, y1);
                } else if (grid[y1][x1] == '#') {
                    break;
                }
                dirIndex = newDirIndex;
            }
            if (directions.Length > 0) {
                if (directions[0] == 'R') {
                    dirIndex = (dirIndex + 1) % dirs.Length;
                } else {
                    dirIndex = (dirIndex + dirs.Length - 1) % dirs.Length;
                }
                directions = directions.Slice(1);
            }
        }
        result = 1000 * (y + 1) + 4 * (x + 1) + dirIndex;

        return result;
    }
}
