namespace RvB.AoC2016;

public class Day24 : AoCDay {
    class State {
        public (int X, int Y) Pos;
        public int CollectedItems;

        public override bool Equals(object? obj) {
            if (obj is State state) {
                return Pos == state.Pos && CollectedItems == state.CollectedItems;
            }
            return false;
        }

        public override int GetHashCode() => HashCode.Combine(Pos, CollectedItems);
    }

    public override object? Part1(PuzzleInput input) {
        int maxDigit = 0;

        var grid = GridFactory.Create(input.AsSpan(), Map);
        int allCollected = (int)Math.Pow(2, maxDigit + 1) - 1;
        var startPos = grid.Where(c => c.Value == '0').First().Pos;
        var startState = new State() { Pos = startPos, CollectedItems = 1 };
        return Dijkstra.CalcMinimalDistance(startState, s => s.CollectedItems == allCollected, GetNext, 0);

        IEnumerable<(State, int)> GetNext(State state) {
            foreach (var neighbor in grid.GetOrthogonalNeighbors(state.Pos)) {
                var c = grid[neighbor];
                if (c == '#')
                    continue;
                var collectedItems = state.CollectedItems;
                if (char.IsDigit(c)) {
                    collectedItems |= (int)Math.Pow(2, c - '0');
                }
                yield return (new State() { Pos = neighbor, CollectedItems = collectedItems }, 1);
            }
        }

        char Map(char c) {
            if (char.IsDigit(c)) {
                maxDigit = Math.Max(maxDigit, c - '0');
            }
            return c;
        }
    }

    public override object? Part2(PuzzleInput input) {
        int maxDigit = 0;

        var grid = GridFactory.Create(input.AsSpan(), Map);
        int allCollected = (int)Math.Pow(2, maxDigit + 1) - 1;
        var startPos = grid.Where(c => c.Value == '0').First().Pos;
        var startState = new State() { Pos = startPos, CollectedItems = 1 };
        var endState = new State() { Pos = startPos, CollectedItems = allCollected };
        return Dijkstra.CalcMinimalDistance(startState, endState, GetNext, 0);

        IEnumerable<(State, int)> GetNext(State state) {
            foreach (var neighbor in grid.GetOrthogonalNeighbors(state.Pos)) {
                var c = grid[neighbor];
                if (c == '#')
                    continue;
                var collectedItems = state.CollectedItems;
                if (char.IsDigit(c)) {
                    collectedItems |= (int)Math.Pow(2, c - '0');
                }
                yield return (new State() { Pos = neighbor, CollectedItems = collectedItems }, 1);
            }
        }

        char Map(char c) {
            if (char.IsDigit(c)) {
                maxDigit = Math.Max(maxDigit, c - '0');
            }
            return c;
        }
    }
}
