using RvB.Graphs;
using System.Security.Cryptography;
using System.Text;

namespace RvB.AoC2016;

using Node = ((int X, int Y) Pos, string Path);

public class Day17 : AoCDay {
    private static char[] s_udlr = ['U', 'D', 'L', 'R'];
    private static (int X, int Y)[] s_dirs = [(0, -1), (0, 1), (-1, 0), (1, 0)];

    public override object? Part1(PuzzleInput input) {
        var passcode = input.Text;

        byte[] hashBytes = new byte[16];

        Node start = ((0, 0), string.Empty);

        var paths = Dijkstra.GetMinimalPath(start, n => n.Pos.X == 3 && n.Pos.Y == 3, GetNext, 0).ToArray();
        return paths.Last().Node.Path;

        IEnumerable<(Node, int)> GetNext(Node node) {
            MD5.HashData(Encoding.UTF8.GetBytes($"{passcode}{node.Path}"), hashBytes);
            var hash = Convert.ToHexString(hashBytes);
            // up, down, left, and right
            // b, c, d, e, or f
            for (var i = 0; i < 4; i += 1) {
                if (hash[i] >= 'B') {
                    var (col, row) = (node.Pos.X + s_dirs[i].X, node.Pos.Y + s_dirs[i].Y);
                    if ((uint)col < (uint)4 && (uint)row < (uint)4) {
                        var path = node.Path + s_udlr[i];
                        yield return (((col, row), path), 1);
                    }
                }
            }
        }
    }

    public override object? Part2(PuzzleInput input) {
        var passcode = input.Text;

        byte[] hashBytes = new byte[16];

        Node start = ((0, 0), string.Empty);

        PriorityQueue<Node, int> toDo = new();
        toDo.Enqueue(start, 0);
        int maxDistance = 0;
        while (toDo.TryDequeue(out var node, out var distance)) {
            if (node.Pos == (3, 3)) {
                maxDistance = Math.Max(maxDistance, distance);
                continue;
            }
            MD5.HashData(Encoding.UTF8.GetBytes($"{passcode}{node.Path}"), hashBytes);
            var hash = Convert.ToHexString(hashBytes);
            // up, down, left, and right
            // b, c, d, e, or f
            for (var i = 0; i < 4; i += 1) {
                if (hash[i] >= 'B') {
                    var (col, row) = (node.Pos.X + s_dirs[i].X, node.Pos.Y + s_dirs[i].Y);
                    if ((uint)col < (uint)4 && (uint)row < (uint)4) {
                        toDo.Enqueue(((col, row), node.Path + s_udlr[i]), distance + 1);
                    }
                }
            }
        }
        return maxDistance;
    }
}
