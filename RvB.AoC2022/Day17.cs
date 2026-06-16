namespace RvB.AoC2022;

public class Day17 : AoCDay {
    private readonly (int x, int y)[][] _blocks = [
        // ####
        [(0, 0), (1, 0), (2, 0), (3, 0)],
        // .#.
        // ###
        // .#.
        [(1, 0), (0, 1), (1, 1), (2, 1), (1, 2)],
        // ..#
        // ..#
        // ###
        [(0, 0), (1, 0), (2, 0), (2, 1), (2, 2)],
        // #
        // #
        // #
        // #
        [(0, 0), (0, 1), (0, 2), (0, 3)],
        // ##
        // ##
        [(0, 0), (1, 0), (0, 1), (1, 1)]
    ];

    [Flags]
    private enum Touch {
        None = 0,
        Left = 1,
        Right = 2,
        Bottom = 4
    }

    private class Area {
        private readonly HashSet<(int x, int y)> _area = [];
        private int[] _heights = new int[7];
        private int _height = 0;

        public int Height => _height;

        public long FingerPrint() {
            var min = _heights.Min();
            return _heights.Aggregate(0L, (x, y) => 256 * x + y - min);
        }

        public Touch Touches((int x, int y)[] block, int x, int y) {
            Touch touch = Touch.None;
            foreach (var point in block) {
                if (x + point.x + 1 >= 7 || _area.Contains((x + point.x + 1, point.y + y))) {
                    touch |= Touch.Right;
                }
                if (x + point.x - 1 < 0 || _area.Contains((x + point.x - 1, point.y + y))) {
                    touch |= Touch.Left;
                }
                if (point.y + y - 1 < 0 || _area.Contains((x + point.x, point.y + y - 1))) {
                    touch |= Touch.Bottom;
                }
            }
            return touch;
        }

        public void PlaceBlock((int x, int y)[] block, int x, int y) {
            foreach (var point in block) {
                _height = Math.Max(_height, y + point.y + 1);
                _heights[x] = Math.Max(_heights[x], _height);
                _area.Add((x + point.x, y + point.y));
            }
        }
    }

    public override object Part1(PuzzleInput input) {
        var winds = input.AsStringRange();
        int blockCount = 0;
        int windIndex = 0;
        var area = new Area();
        while (blockCount < 2022) {
            var block = _blocks[blockCount % _blocks.Length];
            int bottomY = area.Height + 3;
            int leftX = 2;
            while (true) {
                var touch = area.Touches(block, leftX, bottomY);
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
        return area.Height;
    }

    private record struct State {
        public long FingerPrint;
        public int BlockNr;
        public int WindIndex;
    }

    public override object Part2(PuzzleInput input) {
        const long MaxBlockCount = 1_000_000_000_000;

        var winds = input.AsStringRange();

        var blockCount = 0L;
        var foundCycle = false;
        var skippedHeight = 0L;

        var windIndex = 0;
        var area = new Area();
        var states = new Dictionary<State, (int Height, int BlockCount)>();
        while (blockCount < MaxBlockCount) {
            var block = _blocks[blockCount % _blocks.Length];
            int bottomY = area.Height + 3;
            int leftX = 2;
            while (true) {
                var touch = area.Touches(block, leftX, bottomY);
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

            if (!foundCycle) {
                var state = new State() {
                    FingerPrint = area.FingerPrint(),
                    WindIndex = windIndex,
                    BlockNr = (int)(blockCount % 5)
                };
                if (states.TryGetValue(state, out var data)) {
                    var cycleHeight = area.Height - states[state].Height;
                    var blocksInCycle = blockCount - states[state].BlockCount;
                    var skippedCycles = (MaxBlockCount - blockCount) / blocksInCycle;
                    skippedHeight = skippedCycles * cycleHeight;
                    blockCount += skippedCycles * blocksInCycle;
                    foundCycle = true;
                } else {
                    states[state] = (area.Height, (int)blockCount);
                }
            }
        }
        return area.Height + skippedHeight;
    }
}
