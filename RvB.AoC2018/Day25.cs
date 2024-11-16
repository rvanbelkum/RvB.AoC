namespace RvB.AoC2018;

public class Day25 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        List<int[]> points = [];
        foreach (var line in input.GetLinesAsSpans()) {
            var point = line.SplitSpan(",").ToNumberArray<int>();
            points.Add(point);
        }

        Dictionary<int, List<int>> closeNeighborMatrix = [];
        for (int p1 = 0; p1 < points.Count; p1++) {
            List<int> closeNeighbors = [];
            for (int p2 = 0; p2 < points.Count; p2++) {
                if (p1 == p2)
                    continue;
                if (ManhattanDistance(points[p1], points[p2]) <= 3) {
                    closeNeighbors.Add(p2);
                }
            }
            closeNeighborMatrix[p1] = closeNeighbors;
        }

        var constellationCount = 0;
        while (closeNeighborMatrix.Count > 0) {
            var point = closeNeighborMatrix.Keys.First();
            Queue<int> queue = new();
            queue.Enqueue(point);
            while (queue.TryDequeue(out point)) {
                if (closeNeighborMatrix.TryGetValue(point, out var closeNeighbors)) {
                    foreach (var neighbor in closeNeighbors) {
                        queue.Enqueue(neighbor);
                    }
                    closeNeighborMatrix.Remove(point);
                }
            }
            constellationCount += 1;
        }
        return constellationCount;

        int ManhattanDistance(int[] p1, int[] p2) {
            return Math.Abs(p1[0] - p2[0]) + Math.Abs(p1[1] - p2[1]) + Math.Abs(p1[2] - p2[2]) + Math.Abs(p1[3] - p2[3]);
        }
    }

    public override object? Part2(PuzzleInput input) {
        return null;
    }
}
