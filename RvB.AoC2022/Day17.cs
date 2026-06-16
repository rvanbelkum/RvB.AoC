namespace RvB.AoC2022;

public class Day17 : AoCDay {
    class Block {
        public int Width;
        public int Height;
        public bool[][] Grid;

        public Block(string shape) {
            var rows = shape.Split("\r\n").Select(s => s.Trim()).ToArray();
            Height = rows.Length;
            Width = rows[0].Length;
            Grid = new bool[Height][];
            for (var row = 0; row < rows.Length; ++row) {
                Grid[row] = new bool[Width];
                for (var col = 0; col < rows[row].Length; ++col) {
                    Grid[row][col] = rows[row][col] == '#';
                }
            }
        }

        public void Draw() {
            foreach (var row in Grid) {
                foreach (var cell in row) {
                    Console.Write(cell ? '#' : '.');
                }
                Console.WriteLine();
            }
        }
    }

    [Flags]
    enum Touch {
        None = 0,
        Left = 1,
        Right = 2,
        Bottom = 4
    }
    class Area {
        private static readonly bool[] s_item = [true, true, true, true, true, true, true];
        private readonly List<bool[]> _floors = [s_item];

        public int Count => _floors.Count;

        public Touch Touches(Block block, int x, int y) {
            Touch touch = Touch.None;
            if (x + block.Width >= 7)
                touch |= Touch.Right;
            if (x <= 0)
                touch |= Touch.Left;
            if (y < _floors.Count + 1) {
                for (var row = block.Height - 1; row >= 0; row--) {
                    var floorRowNr = (block.Height - row) - 1 + y;
                    if (floorRowNr - 1 >= _floors.Count)
                        break;
                    for (var col = 0; col < block.Width; col++) {
                        if (block.Grid[row][col] && _floors[floorRowNr - 1][col + x])
                            touch |= Touch.Bottom;
                    }
                }
            }
            if (y < _floors.Count) {
                for (var row = block.Height - 1; row >= 0; row--) {
                    var floorRowNr = (block.Height - row) - 1 + y;
                    if (floorRowNr >= _floors.Count)
                        break;
                    for (var col = 0; col < block.Width; col++) {
                        if (x + col + 1 >= 7 || (block.Grid[row][col] && _floors[floorRowNr][x + col + 1])) {
                            touch |= Touch.Right;
                        }
                        if (x <= 0 || (block.Grid[row][col] && _floors[floorRowNr][x + col - 1])) {
                            touch |= Touch.Left;
                        }
                        Debug.Assert(!(block.Grid[row][col] && _floors[floorRowNr][x + col]));
                    }
                }
            }
            return touch;
        }

        public void PlaceBlock(Block block, int x, int y) {
            for (var row = block.Height - 1; row >= 0; row--) {
                bool[] blockRow = block.Grid[row];
                var floorRowNr = (block.Height - row) + y - 1;
                if (floorRowNr == _floors.Count)
                    _floors.Add(new bool[7]);
                int n = 0;
                for (var col = 0; col < blockRow.Length; ++col) {
                    Debug.Assert(!(_floors[floorRowNr][col + x] && blockRow[col]));
                    _floors[floorRowNr][col + x] |= blockRow[col];
                    if (_floors[floorRowNr][col + x])
                        n++;
                }
            }
        }

        public void Draw() {
            for (var row = _floors.Count - 1; row >= 0; row--) {
                for (var col = 0; col < _floors[row].Length; col++) {
                    Console.Write(_floors[row][col] ? '#' : '.');
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }
    }

    public override object Part1(PuzzleInput input) {
        var winds = input.AsStringRange();
        var blocks = new Block[] {
            new("####"),
            new(".#.\r\n###\r\n.#."),
            new("..#\r\n..#\r\n###"),
            new("#\r\n#\r\n#\r\n#"),
            new("##\r\n##")
        };

        int blockCount = 0;
        int windIndex = 0;
        var area = new Area();
        while (blockCount < 2022) {
            var block = blocks[blockCount % blocks.Length];
            int bottomY = area.Count + 3;
            int leftX = 2;
            while (true) {
                Touch touch;
                touch = area.Touches(block, leftX, bottomY);
                bool moved = false;
                if (winds[windIndex] == '>') {
                    if (!touch.HasFlag(Touch.Right)) {
                        leftX += 1;
                        moved = true;
                    }
                } else {
                    if (!touch.HasFlag(Touch.Left)) {
                        leftX -= 1;
                        moved = true;
                    }
                }
                windIndex = (windIndex + 1) % winds.Length;

                if (moved)
                    touch = area.Touches(block, leftX, bottomY);
                if (touch.HasFlag(Touch.Bottom)) {
                    area.PlaceBlock(block, leftX, bottomY);
                    break;
                }
                bottomY -= 1;
            }
            blockCount += 1;
        }
        return area.Count - 1;
    }

    public override object Part2(PuzzleInput input) {
        long result = 0;

        var winds = input.AsStringRange();
        var blocks = new Block[] {
            new("####"),
            new(".#.\r\n###\r\n.#."),
            new("..#\r\n..#\r\n###"),
            new("#\r\n#\r\n#\r\n#"),
            new("##\r\n##")
        };

        // 0-14
        //15-19
        // Starting at 15, every 5 blocks the stack grows by this pattern:
        //   11, 7, 8, 9, 6, 6, 6
        //(1000000000000-15) / 5 = 199999999997
        // f(n) = f(n-1) + 11


        // Observed repetition starting at 140 and has a cycle of 347

        long n = 140;//15;
        long areaSize = 203;//25;
        long maxN = 1_000_000_000_000;
        int[] diffs = [11, 7, 8, 9, 6, 6, 6];

        var assetsPath = Path.GetFullPath($@"..\..\..\..\..\RvB.AoC.Assets\AoC2022\");
        diffs = File.ReadAllLines(Path.Combine(assetsPath, "Day17Pattern.txt")).Select(l => int.Parse(l)).ToArray();
        int diffIndex = 0;

        long diffSum = diffs.Sum();

        long k = (maxN - n) / (5 * diffs.Length);
        n += k * 5 * diffs.Length;
        areaSize += k * diffSum;

        while (n < maxN) {
            n += 5;
            areaSize += diffs[diffIndex];
            diffIndex %= diffs.Length;
        }

        result = areaSize;
        if (false) {
            int blockCount = 0;
            int windIndex = 0;
            var area = new Area();
            int prevAreaHeight = 0;

            int passes = 4;
            int[][] pass = new int[passes][];
            for (int i = 0; i < pass.Length; ++i)
                pass[i] = new int[winds.Length];
            int passNr = 0;
            int passIndex = 0;

            while (true) {
                if (blockCount % blocks.Length == 0) {
                    var areaCount = area.Count - 1;
                    if (passNr == 0 && passIndex >= 29 && passIndex < 30 + 347) {
                        Console.WriteLine(areaCount - prevAreaHeight);
                    }
                    if (passIndex == pass[passNr].Length) {
                        passIndex = 0;
                        passNr += 1;
                        if (passNr == pass.Length) {
                            for (int i = 0; i < pass.Length; ++i) {
                                File.WriteAllLines(@$"c:\temp\pass{i}.txt", pass[i].AsEnumerable().Select(p => p.ToString()));
                            }
                            Debugger.Break();
                        }
                    }
                    pass[passNr][passIndex++] = areaCount - prevAreaHeight;
                    prevAreaHeight = areaCount;
                }

                var blockIndex = blockCount++ % blocks.Length;
                var block = blocks[blockIndex];
                int bottomY = area.Count + 3;
                int leftX = 2;
                while (true) {
                    Touch touch;
                    touch = area.Touches(block, leftX, bottomY);
                    bool moved = false;
                    if (winds[windIndex] == '>') {
                        if (!touch.HasFlag(Touch.Right)) {
                            leftX += 1;
                            moved = true;
                        }
                    } else {
                        if (!touch.HasFlag(Touch.Left)) {
                            leftX -= 1;
                            moved = true;
                        }
                    }
                    windIndex = (windIndex + 1) % winds.Length;

                    if (moved)
                        touch = area.Touches(block, leftX, bottomY);
                    if (touch.HasFlag(Touch.Bottom)) {
                        area.PlaceBlock(block, leftX, bottomY);
                        break;
                    }
                    bottomY -= 1;
                }
            }
            result = area.Count - 1;
        }

        return result;
    }
}
