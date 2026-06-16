namespace RvB.AoC2016;

public class Day09 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var compressed = input.AsStringRange();
        var decompressedLength = 0;
        while (compressed.Length > 0) {
            var markerStart = compressed.IndexOf('(');
            if (markerStart != -1) {
                var markerEnd = compressed.IndexOf(')');
                decompressedLength += markerStart;
                compressed.Slice(markerStart + 1, markerEnd - markerStart - 1).Split('x').TryTake(out int length, out int repeat);
                decompressedLength += length * repeat;
                compressed = compressed[(markerEnd + length + 1)..];
            } else {
                decompressedLength += compressed.Length;
                break;
            }
        }
        return decompressedLength;
    }

    private static long GetDecompressedLength(StringRange compressed) {
        var decompressedLength = 0L;
        while (compressed.Length > 0) {
            var markerStart = compressed.IndexOf('(');
            if (markerStart != -1) {
                var markerEnd = compressed.IndexOf(')');
                decompressedLength += markerStart;
                compressed.Slice(markerStart + 1, markerEnd - markerStart - 1).Split('x').TryTake(out int length, out int repeat);
                decompressedLength += repeat * GetDecompressedLength(compressed.Slice(markerEnd + 1, length));
                compressed = compressed[(markerEnd + length + 1)..];
            } else {
                decompressedLength += compressed.Length;
                break;
            }
        }
        return decompressedLength;
    }

    public override object? Part2(PuzzleInput input) {
        var compressed = input.AsStringRange();
        var decompressedLength = GetDecompressedLength(compressed);
        return decompressedLength;
    }
}
