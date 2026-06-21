namespace RvB.AoC2023;

public class Day25 : AoCDay {
    public override object Part1(PuzzleInput input) {
        var graph = new Graph<int>(GraphType.Undirected);
        Dictionary<string, int> vertices = [];

        foreach (var line in input.GetLines()) {
            var (c1, part1) = line.Split(": ");
            var name = c1.ToString();
            if (!vertices.TryGetValue(name, out var n1)) {
                n1 = vertices.Count;
                vertices.Add(name, n1);
            }
            foreach (var other in part1.Split(' ')) {
                var otherName = other.ToString();
                if (!vertices.TryGetValue(otherName, out var n2)) {
                    n2 = vertices.Count;
                    vertices[otherName] = n2;
                }
                graph.AddEdge(n1, n2);
            }
        }
        var cut = FindCut(graph, graph.VertexCount / 25, 3);
        return cut.Count * (graph.VertexCount - cut.Count);
    }

    public static HashSet<int> FindCut(Graph<int> graph, int noCrossings, int k) {
        HashSet<int>? canReach = null;
        var rand = Random.Shared;
        do {
            var crossingCounts = new Dictionary<(int from, int to), int>();
            for (int i = 0; i < noCrossings; i++) {
                var v1 = graph[rand.Next(graph.VertexCount)];
                var v2 = graph[rand.Next(graph.VertexCount)];

                var path = graph.ShortestPath(v1, v2).GetEnumerator();
                if (path.MoveNext()) {
                    var prev = path.Current.Vertex;
                    while (path.MoveNext()) {
                        var next = path.Current.Vertex;
                        var key = prev.CompareTo(next) == -1 ? (prev, next) : (next, prev);
                        crossingCounts.AddOrUpdate(key, 1);
                        prev = next;
                    }
                }
            }
            // Remove the k edges that we are guessing make the min cut
            var g2 = new Graph<int>(graph);
            foreach (var ((v1, v2), _) in crossingCounts.OrderByDescending(kv => kv.Value).Take(k)) {
                graph.RemoveEdge(v1, v2);
            }

            var first = g2.Vertices.First();
            canReach = g2.Reachable(first).Select(r => r.Vertex).ToHashSet();
            canReach.Add(first);
        } while (canReach.Count == graph.VertexCount);
        return canReach;
    }
}

/*
public class Alternative : AoCDay {
    public override object Part1(PuzzleInput input) {
        var graph = new Graph<int>(GraphType.Undirected);
        Dictionary<string, int> vertices = [];

        foreach (var line in input.GetLines()) {
            var (c1, part1) = line.Split(": ");
            var name = c1.ToString();
            if (!vertices.TryGetValue(name, out var n1)) {
                n1 = vertices.Count;
                vertices.Add(name, n1);
            }
            foreach (var other in part1.Split(' ')) {
                var otherName = other.ToString();
                if (!vertices.TryGetValue(otherName, out var n2)) {
                    n2 = vertices.Count;
                    vertices[otherName] = n2;
                }
                graph.AddEdge(n1, n2);
            }
        }

        var dist = ComputeMinDistances();
        var result = Solve();
        return result;

        int[,] ComputeMinDistances() {
            var distances = new int[graph.VertexCount, graph.VertexCount];
            Parallel.ForEach(graph.Vertices, vertex => {
                BFS(vertex);

            });
            return distances;

            void BFS(GraphVertex<int> start) {
                Queue<GraphVertex<int>> toDo = new(graph.VertexCount);
                toDo.Enqueue(start);
                distances[start, start] = 0;
                while (toDo.TryDequeue(out var u)) {
                    foreach (var v in u.Connections) {
                        if (distances[start, v] != 0)
                            continue;
                        var dist = distances[start, u] + 1;
                        distances[start, v] = dist;
                        toDo.Enqueue(v);
                    }
                }
            }
        }

        int Solve() {
            var graph1 = new Graph<int>(graph);
            foreach (var v1 in graph.Edges) {
                if (!CanBeBridge(v1))
                    continue;
                foreach (var v2 in graph.Edges) {
                    if (v1 == v2 || !CanBeBridge(v2))
                        continue;
                    foreach (var v3 in graph.Edges) {
                        if (v3 == v1 || v3 == v2 || !CanBeBridge(v3))
                            continue;
                        graph1.RemoveEdge(v1.Vertex1, v1.Vertex2);
                        graph1.RemoveEdge(v2.Vertex1, v2.Vertex2);
                        graph1.RemoveEdge(v3.Vertex1, v3.Vertex2);
                        int comp = CountComponent(graph1.Vertices.First());
                        if (comp < graph1.VertexCount) {
                            return comp * (graph1.VertexCount - comp);
                        }
                        graph1.AddEdge(v1.Vertex1, v1.Vertex2);
                        graph1.AddEdge(v2.Vertex1, v2.Vertex2);
                        graph1.AddEdge(v3.Vertex1, v3.Vertex2);
                    }
                }
            }
            Debug.Assert(false);
            return -1;
        }

        bool CanBeBridge(GraphEdge<int> edge) {
            int tries = 300, failures = 0;
            for (int i = 0; i < tries; i++) {
                int randomVertex = Random.Shared.Next(0, graph.VertexCount);
                if (Math.Abs(dist[edge.Vertex1, randomVertex] - dist[edge.Vertex2, randomVertex]) == 0)
                    failures++;
            }
            return 20 * failures <= tries;
        }

        int CountComponent(GraphVertex<int> v) {
            var vis = new bool[v.Graph.VertexCount];
            int ans = 0;

            void dfs(GraphVertex<int> x) {
                vis[x] = true;
                ans += 1;
                foreach (var u in x.Connections)
                    if (!vis[u])
                        dfs(u);
            }
            dfs(v);
            return ans;
        }
    }
}

https://github.com/WilliamVernaschi/aoc2023/blob/main/Cpp/day25.cpp

It's essentially the simplest possible algorithm but runs in < 90ms on my slow hardware:

(pseudocode)

for edge1 in edges:
  for edge2 in edges:
    for edge3 in edges:

      if not pairwise_distinct(edge1, edge2, edge3):
        continue

      remove_edge(edge1)
      remove_edge(edge2)
      remove_edge(edge3)

      if not graph_is_connected():
        # {edge1, edge2, edge3} are the min-cut edges
        return get_answer()

      add_edge(edge1)
      add_edge(edge2)
      add_edge(edge3)

this is O(E⁴ + VE³), clearly too slow, but it can be optimized:

for edge1 in edges:
  if not can_be_min_cut_edge(edge1):
    continue
  remove_edge(edge1)

  for edge2 in edges:
    if not can_be_min_cut_edge(edge2):
      continue
    remove_edge(edge2)

    for edge3 in edges:
      if not can_be_min_cut_edge(edge3):
        continue
      remove_edge(edge3)

      if not pairwise_distinct(edge1, edge2, edge3):
        continue

      if not graph_is_connected():
        # {edge1, edge2, edge3} are the min-cut edges
        return get_answer()

      add_edge(edge3)
    add_edge(edge2)
  add_edge(edge1)
it's still O(E⁴ + VE³), but if we find that edge1 is not a valid edge, then we cut that branch and save O(E³ + VE²) operations (a lot).

The can_be_min_cut_edge function needs to check for a necessary, but not sufficient condition, here's what I chose:

def can_be_min_cut_edge(edge):
  failures = 0
  tries = 300

  for i in range(tries):
    w = randint(0, n-1)
    if abs(d(w, edge.from) - d(w, edge.to)) == 0:
      failures++

  return failures <= tries*0.05
looks very simple, but it's actually kinda tricky,

----------     -----------
         |     |         |
         a-----b     x   |
   w     |     |         |
         c-----d         |
         |     |         |
         e-----f         |
         |     |         |
----------     -----------
On most occasions, there is just one shortest path from w to b, which is trough a, this leads us to believe that if (a,b) is a valid edge,
then abs(d(w,b)-d(w,a)) == 1 for any randomly chosen w, however, there can be a path going from trough w~>c, then c-d, then d~>x,
then x~>b that has the same length as w~>a, in that case, abs(d(w,a)-d(w,b)) == 0, but (a,b) is a valid edge.
The chances of this happening are so low that I chose to say that it's a false positive if this happens <= 5% of times,

that's it.

P.S: the algorithm can be improved from removing 3 edges and checking for connectivity to removing 2 edges and checking for a single bridge in O(E³ + VE²),
but I prefer the elegance of this method better.
*/
