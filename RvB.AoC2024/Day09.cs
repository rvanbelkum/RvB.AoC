namespace RvB.AoC2024;

public class Day09 : AoCDay {
    private record class Block(int Id, long StartPosition, int Length) {
        public int Length { get; set; } = Length;
        public long StartPosition { get; set; } = StartPosition;

        public long Checksum() => BlockChecksum(Id, StartPosition, Length);
    }

    /*
    * BlockChecksum = 
    * Id * (position + (position + 1) + .. + (position + length-1))
    * =>
    * Id * (Length * position + length * (length -1 ) / 2
    */
    static long BlockChecksum(int Id, long StartPosition, int Length)
        => Id * (Length * StartPosition + (Length * (Length - 1)) / 2);

    public override object? Part1(PuzzleInput input) {
        var blocks = new List<Block>();
        var position = 0;
        var idx = 0;
        foreach (var c in input.Text) {
            var length = c - '0';
            if (idx % 2 == 0) {
                blocks.Add(new Block(idx / 2, position, length));
            } else {
                blocks.Add(new Block(0, position, length));
            }
            idx += 1;
            position += length;
        }

        var checksum = 0L;
        var i = 0;
        var j = blocks.Count - 1;
        while (i < j) {
            checksum += blocks[i].Checksum();
            i += 1;
            var emptyBlock = blocks[i];
            while (emptyBlock.Length > 0) {
                if (emptyBlock.Length >= blocks[j].Length) {
                    checksum += BlockChecksum(j / 2, emptyBlock.StartPosition, blocks[j].Length);
                    emptyBlock.Length -= blocks[j].Length;
                    emptyBlock.StartPosition += blocks[j].Length;
                    j -= 2;
                } else {
                    checksum += BlockChecksum(j / 2, emptyBlock.StartPosition, emptyBlock.Length);
                    blocks[j].Length -= emptyBlock.Length;
                    emptyBlock.Length = 0;
                }
            }
            i += 1;
        }
        if (blocks[j].Length > 0) {
            checksum += blocks[j].Checksum();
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
                blocks.Add(new Block(idx / 2, position, length));
            } else if (length > 0) {
                spacesBySize[length].Add(position);
            }
            idx += 1;
            position += length;
        }
        var checksum = 0L;
        while (blocks.Count > 0) {
            var blockToProcess = blocks[^1];
            if (TryGetSpace(blockToProcess, out var emptySize, out var emptyPosition)) {
                checksum += BlockChecksum(blockToProcess.Id, emptyPosition, blockToProcess.Length);
                spacesBySize[emptySize].Remove(emptyPosition);
                emptySize -= blockToProcess.Length;
                if (emptySize > 0) {
                    emptyPosition += blockToProcess.Length;
                    spacesBySize[emptySize].Add(emptyPosition);
                }
            } else {
                checksum += blockToProcess.Checksum();
            }
            blocks.Remove(blockToProcess);
        }
        return checksum;

        bool TryGetSpace(Block block, out int size, out long position) {
            var requested = block.Length;
            int sizeFound = -1;
            long positionFound = block.StartPosition;
            while (requested < spacesBySize.Length) {
                if (spacesBySize[requested].Count > 0 && spacesBySize[requested].ElementAt(0) < positionFound) {
                    sizeFound = requested;
                    positionFound = spacesBySize[requested].ElementAt(0);
                }
                requested += 1;
            }
            if (sizeFound != -1) {
                size = sizeFound;
                position = positionFound;
                return true;
            }
            size = default;
            position = default;
            return false;
        }
    }
}
