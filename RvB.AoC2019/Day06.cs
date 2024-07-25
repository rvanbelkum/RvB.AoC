using RvB.Graphs;

namespace RvB.AoC2019;

public class Day06 : AoCDay {

    class Node {
        public string Name { get; }
        public Node? Center;
        public List<Node> Orbitors = [];

        public Node(string name) => Name = name;
    }

    Dictionary<string, Node> ReadNodes(PuzzleInput input) {
        Dictionary<string, Node> nodes = [];
        foreach (var line in input.GetLinesAsSpans()) {
            var (c, o) = line.Split(")");
            var center = c.ToString();
            var orbitor = o.ToString();

            if (!nodes.TryGetValue(center, out var centerNode)) {
                centerNode = new(center);
                nodes.Add(center, centerNode);
            }
            if (!nodes.TryGetValue(orbitor, out var orbitorNode)) {
                orbitorNode = new(orbitor);
                nodes.Add(orbitor, orbitorNode);
            }
            orbitorNode.Center = centerNode;
            centerNode.Orbitors.Add(orbitorNode);
        }
        return nodes;
    }

    public override object? Part1(PuzzleInput input) {
        var nodes = ReadNodes(input);
        var node = nodes["COM"];
        return Count(node, 0);

        int Count(Node node, int offset) {
            int count = offset;
            foreach (var orbitor in node.Orbitors) {
                count += Count(orbitor, offset + 1);
            }
            return count;
        }
    }

    public override object? Part2(PuzzleInput input) {
        var nodes = ReadNodes(input);

        var dist = Dijkstra.CalcMinimalDistance(nodes["YOU"], nodes["SAN"], Connected);
        return dist - 2;

        IEnumerable<(Node, int)> Connected(Node n) {
            if (n.Center != null)
                yield return (n.Center, 1);
            foreach (var node in n.Orbitors) {
                yield return (node, 1);
            }
        }
    }
}
