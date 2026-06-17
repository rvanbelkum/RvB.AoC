using System.Runtime.InteropServices;

namespace RvB.AoC2022;

public class Day17 : AoCDay {
    private readonly (int x, int y)[][] _blocks = [
        // ####
        [(0, 0), (1, 0), (2, 0), (3, 0)],
        // .#.
        // ###
        // .#.
        [(1, 0), (0, 1), /*(1, 1),*/ (2, 1), (1, 2)], // Don't need the inner one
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

    private class Area {
        private const int Width = 7;

        private readonly HashSet<(int x, int y)> _area = [];
        private readonly int[] _heights = new int[Width];

        private int _height = 0;

        public int Height => _height;

        public long FingerPrint() {
            var min = _heights.Min();
            return _heights.Aggregate(0L, (x, y) => 256 * x + y - min);
        }

        public bool CanMoveLeft((int x, int y)[] block, int x, int y) {
            foreach (var point in block) {
                if (x + point.x < 1 || _area.Contains((x + point.x - 1, point.y + y))) {
                    return false;
                }
            }
            return true;
        }

        public bool CanMoveRight((int x, int y)[] block, int x, int y) {
            foreach (var point in block) {
                if (x + point.x + 1 >= Width || _area.Contains((x + point.x + 1, point.y + y))) {
                    return false;
                }
            }
            return true;
        }

        public bool CanMoveDown((int x, int y)[] block, int x, int y) {
            foreach (var point in block) {
                if (point.y + y < 1 || _area.Contains((x + point.x, point.y + y - 1))) {
                    return false;
                }
            }
            return true;
        }

        public void PlaceBlock((int x, int y)[] block, int x, int y) {
            foreach (var point in block) {
                var height = y + point.y + 1;
                _height = Math.Max(_height, height);
                _heights[x] = Math.Max(_heights[x], height);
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
                if (winds[windIndex] == '>') {
                    if (area.CanMoveRight(block, leftX, bottomY)) {
                        leftX += 1;
                    }
                } else if (area.CanMoveLeft(block, leftX, bottomY)) {
                    leftX -= 1;
                }
                windIndex = (windIndex + 1) % winds.Length;

                if (!area.CanMoveDown(block, leftX, bottomY)) {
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
                if (winds[windIndex] == '>') {
                    if (area.CanMoveRight(block, leftX, bottomY)) {
                        leftX += 1;
                    }
                } else if (area.CanMoveLeft(block, leftX, bottomY)) {
                    leftX -= 1;
                }
                windIndex = (windIndex + 1) % winds.Length;

                if (!area.CanMoveDown(block, leftX, bottomY)) {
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
                ref var data = ref CollectionsMarshal.GetValueRefOrAddDefault(states, state, out var exists);
                if (exists) {
                    var blocksInCycle = blockCount - data.BlockCount;
                    var skippedCycles = (MaxBlockCount - blockCount) / blocksInCycle;
                    skippedHeight = skippedCycles * (area.Height - data.Height);
                    blockCount += skippedCycles * blocksInCycle;
                    foundCycle = true;
                } else {
                    data = (area.Height, (int)blockCount);
                }
            }
        }
        return area.Height + skippedHeight;
    }
}
