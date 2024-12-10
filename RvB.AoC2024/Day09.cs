namespace RvB.AoC2024;

using Block = (int Id, long StartPosition, int Length);

public class Day09 : AoCDay {
    /*
    * BlockChecksum = 
    * Id * (position + (position + 1) + .. + (position + length-1))
    * =>
    * Id * (Length * position + length * (length -1 ) / 2
    */
    static long BlockChecksum(Block block)
        => block.Id * (block.Length * block.StartPosition + (block.Length * (block.Length - 1)) / 2);

    public override object? Part1(PuzzleInput input) {
        var blocks = new List<Block>();
        var position = 0;
        var idx = 0;
        foreach (var c in input.Text) {
            var length = c - '0';
            if (idx % 2 == 0) {
                blocks.Add((idx / 2, position, length));
            } else {
                blocks.Add((0, position, length));
            }
            idx += 1;
            position += length;
        }

        var checksum = 0L;
        var i = 0;
        var j = blocks.Count - 1;
        while (i < j) {
            checksum += BlockChecksum(blocks[i]);
            i += 1;
            while (blocks[i].Length > 0) {
                if (blocks[i].Length >= blocks[j].Length) {
                    checksum += BlockChecksum((j / 2, blocks[i].StartPosition, blocks[j].Length));
                    blocks[i] = (blocks[i].Id, blocks[i].StartPosition + blocks[j].Length, blocks[i].Length - blocks[j].Length);
                    j -= 2;
                } else {
                    checksum += BlockChecksum((j / 2, blocks[i].StartPosition, blocks[i].Length));
                    blocks[j] = (blocks[j].Id, blocks[j].StartPosition, blocks[j].Length - blocks[i].Length);
                    blocks[i] = (blocks[i].Id, blocks[i].StartPosition, 0);
                }
            }
            i += 1;
        }
        if (blocks[j].Length > 0) {
            checksum += BlockChecksum(blocks[j]);
        }
        return checksum;
    }

    public override object? Part2(PuzzleInput input) {
        var blocks = new List<Block>();
        var spacesBySize = new SortedSet<long>[10];
        Enumerable.Range(0, 10).ForEach(i => spacesBySize[i] = []);
        var position = 0;
        var idx = 0;
        foreach (var c in input.Text) {
            var length = c - '0';
            if (idx % 2 == 0) {
                blocks.Add((idx / 2, position, length));
            } else if (length > 0) {
                spacesBySize[length].Add(position);
            }
            idx += 1;
            position += length;
        }
        var checksum = 0L;
        while (blocks.Count > 0) {
            var blockToProcess = blocks[^1];
            if (TryExtractSpace(blockToProcess, out var emptySize, out var emptyPosition)) {
                checksum += BlockChecksum((blockToProcess.Id, emptyPosition, blockToProcess.Length));
                emptySize -= blockToProcess.Length;
                if (emptySize > 0) {
                    emptyPosition += blockToProcess.Length;
                    spacesBySize[emptySize].Add(emptyPosition);
                }
            } else {
                checksum += BlockChecksum((blockToProcess.Id, blockToProcess.StartPosition, blockToProcess.Length));
            }
            blocks.Remove(blockToProcess);
        }
        return checksum;

        bool TryExtractSpace(Block block, out int size, out long position) {
            var requested = block.Length;
            int sizeFound = -1;
            long positionFound = block.StartPosition;
            while (requested < spacesBySize.Length) {
                if (spacesBySize[requested].Count > 0) {
                    var pos = spacesBySize[requested].ElementAt(0);
                    if (pos < positionFound) {
                        sizeFound = requested;
                        positionFound = pos;
                    }
                }
                requested += 1;
            }
            if (sizeFound != -1) {
                size = sizeFound;
                position = positionFound;
                spacesBySize[sizeFound].Remove(positionFound);
                return true;
            }
            size = default;
            position = default;
            return false;
        }
    }
}
