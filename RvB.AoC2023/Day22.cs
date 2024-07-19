namespace RvB.AoC2023;

using System.Collections.Generic;
using System.Diagnostics;
using Point = (int X, int Y, int Z);

public class Day22 : AoCDay {
    class Block {
        public bool InPlay { get; set; } = true;

        public Block(int id) {
            Id = id;
        }
        public Point Min { get; set; }
        public Point Max { get; set; }
        public int Id { get; }

        public HashSet<Block> XYOverlapsAbove = [];
        public HashSet<Block> XYOverlapsBelow = [];

        public IEnumerable<Block> XYOverlapsAboveInPlay => XYOverlapsAbove.Where(b => b.InPlay);

        public IEnumerable<Block> XYOverlapsBelowInPlay => XYOverlapsBelow.Where(b => b.InPlay);

        public void OverlapXY(Block b) {
            if (Min.X > b.Max.X || Max.X < b.Min.X || Min.Y > b.Max.Y || Max.Y < b.Min.Y) {
                return;
            }
            if (Max.Z > b.Min.Z) {
                XYOverlapsBelow.Add(b);
                b.XYOverlapsAbove.Add(this);
            } else if (Min.Z < b.Max.Z) {
                XYOverlapsAbove.Add(b);
                b.XYOverlapsBelow.Add(this);
            } else {
                Debugger.Break();
            }
        }

        public void Drop() {
            if (XYOverlapsBelow.Count > 0) {
                var maxZ = XYOverlapsBelow.Select(b => b.Max.Z).Max();
                var diff = Min.Z - maxZ - 1;
                if (diff > 0) {
                    Min = (Min.X, Min.Y, Min.Z - diff);
                    Max = (Max.X, Max.Y, Max.Z - diff);
                }
            } else if (Min.Z > 1) {
                var diff = Min.Z - 1;
                Min = (Min.X, Min.Y, Min.Z - diff);
                Max = (Max.X, Max.Y, Max.Z - diff);
            }
        }

        public override string ToString() => $"Block {Id}: ({Min.X},{Min.Y},{Min.Z}) - ({Max.X},{Max.Y},{Max.Z})";
    }

    public override object Part1(PuzzleInput input) {
        long result = 0;

        var lines = input.GetLinesAsSpans().AsRange;
        var blocks = new Block[lines.Count()];
        int l = 0;
        foreach (var line in lines) {
            var (part0, part1) = line.Split("~");
            var p1 = part0.Split(",").ToNumberArray<int>();
            var p2 = part1.Split(",").ToNumberArray<int>();
            blocks[l++] = new(l) {
                Min = (Math.Min(p1[0], p2[0]), Math.Min(p1[1], p2[1]), Math.Min(p1[2], p2[2])),
                Max = (Math.Max(p1[0], p2[0]), Math.Max(p1[1], p2[1]), Math.Max(p1[2], p2[2]))
            };
        }
        blocks = [.. blocks.OrderBy(b => b.Max.Z)];
        for (var i = 0; i < blocks.Length; i++) {
            for (var j = i + 1; j < blocks.Length; j++) {
                blocks[i].OverlapXY(blocks[j]);
            }
            blocks[i].Drop();
        }

        foreach (var block in blocks) {
            bool canBeDisintegrated = true;
            foreach (var above in block.XYOverlapsAbove.Where(b => b.Min.Z == block.Max.Z + 1)) {
                if (above.XYOverlapsBelow.Count == 1) {
                    canBeDisintegrated = false;
                } else if (above.XYOverlapsBelow.Count > 1) {
                    var maxZ = above.XYOverlapsBelow.Where(b => b != block).Select(b => b.Max.Z).Max();
                    if (above.Min.Z > maxZ + 1) {
                        canBeDisintegrated = false;
                    }
                }
            }
            if (canBeDisintegrated) {
                result += 1;
            }
        }

        return result;
    }

    static HashSet<Block> GetFallingBlocks(Block[] blocks, Block block) {
        block.InPlay = false;
        HashSet<Block> fallingBlocks = [];

        PriorityQueue<Block, int> toDo = new();
        toDo.Enqueue(block, block.Max.Z);
        while (toDo.TryDequeue(out var b, out _)) {
            foreach (var above in b.XYOverlapsAboveInPlay.OrderBy(b => b.Min.Z)) {
                if (!above.XYOverlapsBelowInPlay.Any()) {
                    fallingBlocks.Add(above);
                    toDo.Enqueue(above, above.Max.Z);
                    above.InPlay = false;
                } else {
                    var maxZ = above.XYOverlapsBelowInPlay.Select(b => b.Max.Z).Max();
                    if (above.Min.Z > maxZ + 1) {
                        fallingBlocks.Add(above);
                        toDo.Enqueue(above, above.Max.Z);
                        above.InPlay = false;
                    }
                }
            }
        }
        fallingBlocks.ForEach(b => b.InPlay = true);
        block.InPlay = true;
        return fallingBlocks;
    }

    public override object Part2(PuzzleInput input) {
        long result = 0;

        var lines = input.GetLinesAsSpans().AsRange;
        var blocks = new Block[lines.Count()];
        int l = 0;
        foreach (var line in lines) {
            var (part0, part1) = line.Split("~");
            var p1 = part0.Split(",").ToNumberArray<int>();
            var p2 = part1.Split(",").ToNumberArray<int>();
            blocks[l++] = new(l) {
                Min = (Math.Min(p1[0], p2[0]), Math.Min(p1[1], p2[1]), Math.Min(p1[2], p2[2])),
                Max = (Math.Max(p1[0], p2[0]), Math.Max(p1[1], p2[1]), Math.Max(p1[2], p2[2]))
            };
        }
        blocks = [.. blocks.OrderBy(b => b.Max.Z)];
        for (var i = 0; i < blocks.Length; i++) {
            for (var j = i + 1; j < blocks.Length; j++) {
                blocks[i].OverlapXY(blocks[j]);
            }
            blocks[i].Drop();
        }

        var falling = new Dictionary<Block, HashSet<Block>>();
        foreach (var block in blocks.Reverse()) {
            falling[block] = GetFallingBlocks(blocks, block);
        }
        result = falling.Sum(h => h.Value.Count);

        return result;
    }
}
