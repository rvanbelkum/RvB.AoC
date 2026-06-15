namespace RvB.Infi2025;

public class Day20 : AoCDay {
    /*
     *     __
     *    /xx\
     *   /xxxx\
     *  |......|
     *  |......|
     *   \xxxx/
     *    \xx/
     *     ¯¯
     * xxx = "Top"
     */
    private static long EvenSum(long last) {
        return last / 2 * (last / 2 + 1);
    }
    private static long OddSum(long last) {
        return (last + 1) / 2 * ((last + 1) / 2);
    }
    private static long GetAvailableSpace(long edgeSize) {
        var last = edgeSize + 2 * (edgeSize - 1);
        var topSize = ((last & 1) == 1)
            ? OddSum(last) - OddSum(edgeSize - 2)
            : EvenSum(last) - EvenSum(edgeSize - 2);
        var totalSize = topSize * 2;
        totalSize += edgeSize * edgeSize * 3;
        return totalSize;
    }
    private static int GetMinEdgeSize(long spaceRequired) {
        var edgeSize = 100;

        while (GetAvailableSpace(edgeSize) < spaceRequired) {
            edgeSize *= 2;
        }
        var min = edgeSize / 2;
        var max = edgeSize;
        while (min < max) {
            var mid = (min + max) / 2;
            var space = GetAvailableSpace(mid);
            if (space < spaceRequired) {
                min = mid + 1;
            } else {
                max = mid;
            }
        }
        return min;
    }

    public override object? Part1(PuzzleInput input) {
        var minSpace = 17_474_944;
        return GetMinEdgeSize(minSpace);
    }

    public override object? Part2(PuzzleInput input) {
        long[] minSpaces = [
            4_541_396_896,
            1_340_812_277,
            747_701_769,
            430_855_650,
            368_995_941,
            42_712_683
        ];
        var cloth = 0;
        foreach (var space in minSpaces) {
            var edgeSize = GetMinEdgeSize(space);
            cloth += edgeSize * 8;
        }
        return cloth;
    }
}
