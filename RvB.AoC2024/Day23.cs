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

    private static (string Id, int Count) GetLargestSet(HashSet<int> edges, ReadOnlySpan<int> vertices, List<int> set, Dictionary<string, (string Id, int Count)> cache) {
        var id = string.Join(',', set);
        if (cache.TryGetValue(id, out var value)) {
            return value;
        }

        string? maxSet = null;
        int maxSetCount = 0;
        int i = 0;
        foreach (var vertex in vertices) {
            i += 1;
            var allConnected = true;
            var vertexHigh = vertex << 16;
            foreach (var member in set) {
                if (!edges.Contains(vertexHigh + member)) {
                    allConnected = false;
                    break;
                }
            }
            if (allConnected) {
                set.Add(vertex);
                var (nextId, count) = GetLargestSet(edges, vertices.Slice(i), set, cache);
                if (count > maxSetCount) {
                    maxSet = nextId;
                    maxSetCount = count;
                }
                set.Remove(vertex);
            }
        }
        if (maxSet is null) {
            cache[id] = (id, set.Count);
            return (id, set.Count);
        }
        cache[id] = (maxSet, maxSetCount);
        return (maxSet, maxSetCount);
    }

    public override object? Part2(PuzzleInput input) {
        Dictionary<string, int> nodeName2Id = [];
        Dictionary<int, string> nodeId2Name = [];
        HashSet<int> edges = [];
        var lookup = nodeName2Id.GetAlternateLookup<ReadOnlySpan<char>>();
        foreach (var connection in input.GetLinesAsSpans()) {
            var (s, e) = connection.SplitSpan('-');
            if (!lookup.TryGetValue(s, out var sId)) {
                sId = nodeName2Id.Count + 1;
                lookup[s] = sId;
                nodeId2Name[sId] = s.ToString();
            }
            if (!lookup.TryGetValue(e, out var eId)) {
                eId = nodeName2Id.Count + 1;
                lookup[e] = eId;
                nodeId2Name[eId] = e.ToString();
            }
            edges.Add((sId << 16) + eId);
            edges.Add((eId << 16) + sId);
        }

        var maxSet = string.Empty;
        var maxSetCount = 0;
        var cache = new Dictionary<string, (string, int)>();
        var vertices = nodeName2Id.Select(v => v.Value).ToArray().AsSpan();
        int i = 0;
        foreach (var vertex in vertices) {
            i += 1;
            var (nextSet, count) = GetLargestSet(edges, vertices.Slice(i), [vertex], cache);
            if (count > maxSetCount) {
                maxSet = nextSet;
                maxSetCount= count;
            }
        }
        return string.Join(',', maxSet.Split(',').Select(m => nodeId2Name[int.Parse(m)]).Order());
    }
}
