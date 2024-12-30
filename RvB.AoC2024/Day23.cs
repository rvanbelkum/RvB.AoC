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

    private static Lock s_lock = new();

    private static void GetLargestSet(HashSet<int> edges, ReadOnlySpan<int> vertices, List<int> set, ref List<int> maxSet) {
        if (set.Count + vertices.Length <= maxSet.Count) {
            return;
        }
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
                if (set.Count > maxSet.Count) {
                    lock (s_lock) {
                        // Test again since we now have the lock
                        if (set.Count > maxSet.Count) {
                            maxSet = new(set);
                        }
                    }
                }
                GetLargestSet(edges, vertices.Slice(i), set, ref maxSet);
                set.RemoveAt(set.Count - 1);
            }
        }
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

        List<int> maxSet = [];
        var vertices = nodeName2Id.Select(v => v.Value).ToArray();
        Parallel.ForEach(Enumerable.Range(0, vertices.Length), index => {
            GetLargestSet(edges, vertices.AsSpan().Slice(index + 1), [vertices[index]], ref maxSet);

        });
        return string.Join(',', maxSet!.Select(m => nodeId2Name[m]).Order());
    }
}
