namespace RvB.AoC2024;

public class Day23 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var graph = new Graph<string>() { GraphType = GraphType.Undirected };
        foreach (var connection in input.GetLinesAsSpans()) {
            var (s, e) = connection.SplitSpan('-');
            graph.AddEdge(s.ToString(), e.ToString());
        }
        HashSet<string> visited = [];
        foreach (var edge in graph.Edges) {
            if (edge.Vertex1[0] == 't' || edge.Vertex2[0] == 't') {
                foreach (var n in graph.Neighbors(edge.Vertex1)) {
                    if (n == edge.Vertex2) {
                        continue;
                    }
                    if (graph.ContainsEdge(n, edge.Vertex2)) {
                        var id = string.Join(",", new List<string> { edge.Vertex1, edge.Vertex2, n }.Order());
                        visited.Add(id);
                    }
                }
            }
        }
        return visited.Count;
    }

    private static HashSet<string> GetLargestSet(Graph<string> graph, ReadOnlySpan<string> vertices, HashSet<string> set, Dictionary<string, HashSet<string>> cache) {
        var id = string.Join(',', set.Order());
        if (cache.TryGetValue(id, out var value)) {
            return value;
        }

        var maxSet = new HashSet<string>(set);
        int i = 0;
        foreach (var vertex in vertices) {
            i += 1;
            if (set.Contains(vertex)) {
                continue;
            }
            var allConnected = true;
            foreach (var member in set) {
                if (!graph.ContainsEdge(vertex, member)) {
                    allConnected = false;
                    break;
                }
            }
            if (allConnected) {
                set.Add(vertex);
                var nextSet = GetLargestSet(graph, vertices.Slice(i), set, cache);
                if (nextSet.Count > maxSet.Count) {
                    maxSet = nextSet;
                }
                set.Remove(vertex);
            }
        }
        cache[id] = maxSet;
        return maxSet;
    }

    public override object? Part2(PuzzleInput input) {
        var graph = new Graph<string>() { GraphType = GraphType.Undirected };
        foreach (var connection in input.GetLinesAsSpans()) {
            var (s, e) = connection.SplitSpan('-');
            graph.AddEdge(s.ToString(), e.ToString());
        }

        var maxSet = new HashSet<string>();
        var cache = new Dictionary<string, HashSet<string>>();
        var vertices = graph.Vertices.Select(v => v.Vertex).ToArray().AsSpan();
        int i = 0;
        foreach (var vertex in vertices) {
            i += 1;
            var sset = GetLargestSet(graph, vertices.Slice(i), [vertex], cache);
            if (sset.Count > maxSet.Count) {
                maxSet = sset;
            }
        }
        return string.Join(',', maxSet.Order());
    }
}
