using RvB.Graphs;

namespace RvB.AoC2019;

public class Day06 : AoCDay {

    class Node {
        public string Name { get; }
        public Node? Center;
        public List<Node> Orbiters = [];

        public Node(string name) => Name = name;
    }

    Dictionary<string, Node> ReadNodes(PuzzleInput input) {
        Dictionary<string, Node> nodes = [];
        foreach (var line in input.GetLinesAsSpans()) {
            var (c, o) = line.Split(")");
            var center = c.ToString();
            var orbiter = o.ToString();

            if (!nodes.TryGetValue(center, out var centerNode)) {
                centerNode = new(center);
                nodes.Add(center, centerNode);
            }
            if (!nodes.TryGetValue(orbiter, out var orbiterNode)) {
                orbiterNode = new(orbiter);
                nodes.Add(orbiter, orbiterNode);
            }
            orbiterNode.Center = centerNode;
            centerNode.Orbiters.Add(orbiterNode);
        }
        return nodes;
    }

    public override object? Part1(PuzzleInput input) {
        var nodes = ReadNodes(input);
        var node = nodes["COM"];
        return Count(node, 0);

        int Count(Node node, int offset) {
            int count = offset;
            foreach (var orbiter in node.Orbiters) {
                count += Count(orbiter, offset + 1);
            }
            return count;
        }
    }

    public override object? Part2(PuzzleInput input) {
        var nodes = ReadNodes(input);

        var distance = Dijkstra.CalcMinimalDistance(nodes["YOU"], nodes["SAN"], Connected);
        return distance - 2;

        IEnumerable<(Node, int)> Connected(Node n) {
            if (n.Center != null)
                yield return (n.Center, 1);
            foreach (var node in n.Orbiters) {
                yield return (node, 1);
            }
        }
    }
}
