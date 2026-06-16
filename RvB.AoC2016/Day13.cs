namespace RvB.AoC2016;

using RvB.Graphs;
using Pos = (int X, int Y);

public class Day13 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var favoriteNumber = int.Parse(input.AsStringRange());

        Pos start = (1, 1);
        Pos end = (31, 39);

        return Dijkstra.CalcMinimalDistance(start, end, GetNext);

        IEnumerable<(Pos, int)> GetNext(Pos p) {
            foreach (var n in Neighbors.GetCardinalNeighbors(p)) {
                if (n.Col >= 0 && n.Row >= 0) {
                    if (!IsWall(n.Col, n.Row)) {
                        yield return (n, 1);
                    }
                }
            }
        }

        bool IsWall(int x, int y) {
            var num = (uint)(x * x + 3 * x + 2 * x * y + y + y * y + favoriteNumber);
            return (System.Runtime.Intrinsics.X86.Popcnt.PopCount(num) & 1) == 1;
        }
    }

    public override object? Part2(PuzzleInput input) {
        var favoriteNumber = int.Parse(input.AsStringRange());

        Pos start = (1, 1);
        // Add 1 to CalcMinimalDistances to include start position
        return 1 + Dijkstra.CalcMinimalDistances(start, GetNext, 50).Count();

        IEnumerable<(Pos, int)> GetNext(Pos p) {
            foreach (var n in Neighbors.GetCardinalNeighbors(p)) {
                if (n.Col >= 0 && n.Row >= 0) {
                    if (!IsWall(n.Col, n.Row)) {
                        yield return (n, 1);
                    }
                }
            }
        }

        bool IsWall(int x, int y) {
            var num = (uint)(x * x + 3 * x + 2 * x * y + y + y * y + favoriteNumber);
            return (System.Runtime.Intrinsics.X86.Popcnt.PopCount(num) & 1) == 1;
        }
    }
}
