namespace RvB.AoC2016;

using Node = (int Size, int Used, int Avail);

public class Day22 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var nodes = new List<Node>(); //new Grid<Node>(31, 31);
        foreach (var node in input.GetLinesAsSpans().Skip(2)) {
            var enumerator = node.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            enumerator.TryTake(out var name);
            var (sizeRaw, usedRaw, availRaw) = enumerator;
            var size = int.Parse(sizeRaw[..^1]);
            var used = int.Parse(usedRaw[..^1]);
            var avail = int.Parse(availRaw[..^1]);
            nodes.Add((size, used, avail));
        }
        var count = 0;
        for (int i = 0; i < nodes.Count; i += 1) {
            for (int j = i + 1; j < nodes.Count; j += 1) {
                if (nodes[i].Used > 0 && nodes[j].Avail >= nodes[i].Used) {
                    count += 1;
                } else if (nodes[j].Used > 0 && nodes[i].Avail >= nodes[j].Used) {
                    count += 1;
                }
            }
        }
        return count;
    }

    class State {
        public (int X, int Y) EmptyNode;
        public (int X, int Y) TargetData;

        public override bool Equals(object? obj) {
            if (obj is State state) {
                return EmptyNode == state.EmptyNode && TargetData == state.TargetData;
            }
            return false;
        }
        public override int GetHashCode() => HashCode.Combine(EmptyNode, TargetData);
    }

    public override object? Part2(PuzzleInput input) {
        var grid = new Grid<Node>(31, 31);
        foreach (var node in input.GetLinesAsSpans().Skip(2)) {
            var enumerator = node.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            enumerator.TryTake(out var name);
            var (_, x, y) = name.Split('-');
            var (sizeRaw, usedRaw, availRaw) = enumerator;
            var size = int.Parse(sizeRaw[..^1]);
            var used = int.Parse(usedRaw[..^1]);
            var avail = int.Parse(availRaw[..^1]);
            grid[int.Parse(x[1..]), int.Parse(y[1..])] = (size, used, avail);
        }

        var (_, emptyPos) = grid.Where(c => c.Value.Used == 0).First();
        var start = new State() { EmptyNode = emptyPos, TargetData = (grid.Width - 1, 0) };

        return Dijkstra.CalcMinimalDistance(start, state => state.TargetData == (0, 0), GetNextStates, 0);

        IEnumerable<(State, int)> GetNextStates(State state) {
            foreach (var n in grid.GetOrthogonalNeighbors(state.EmptyNode)) {
                if (grid[state.EmptyNode].Size >= grid[n].Used) {
                    var targetData = state.TargetData;
                    if (n == targetData)
                        targetData = state.EmptyNode;
                    var newState = new State() { EmptyNode = n, TargetData =  targetData };
                    yield return (newState, 1);
                }
            }
        }
    }
}
