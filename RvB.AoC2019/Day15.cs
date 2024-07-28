using RvB.Graphs;
using Location = (int X, int Y);

namespace RvB.AoC2019;

public class Day15 : AoCDay {
    enum Content {
        Wall,
        Free,
        FreeFullyExplored
    }
    enum MoveDirection {
        North = 1,
        South = 2,
        West = 3,
        East = 4
    }
    enum Status {
        HitWall = 0,
        MovedSuccessfully = 1,
        ArrivedAtDestination = 2
    }

    void Display(Dictionary<Location, (Content Content, Location Previous)> visited, Location currentPosition) {
        var minX = visited.Keys.Min(k => k.X);
        var maxX = visited.Keys.Max(k => k.X);
        var minY = visited.Keys.Min(k => k.Y);
        var maxY = visited.Keys.Max(k => k.Y);
        for (var y = minY; y <= maxY; y++) {
            for (var x = minX; x <= maxX; x++) {
                if ((x, y) == currentPosition) {
                    Console.Write('D');
                } else if ((x, y) == (0, 0)) {
                    Console.Write('$');
                } else if (visited.TryGetValue((x, y), out var r)) {
                    switch (r.Content) {
                        case Content.Free:
                            Console.Write('.');
                            break;
                        case Content.FreeFullyExplored:
                            Console.Write(',');
                            break;
                        case Content.Wall:
                            Console.Write('#');
                            break;
                    }
                } else {
                    Console.Write(' ');
                }
            }
            Console.WriteLine();
        }
    }

    private (Location Destination, HashSet<Location> PathLocations) GeneratePathLocations(long[] code) {
        Location currentPosition = (0, 0);
        Location destinationPosition = default;
        MoveDirection direction = MoveDirection.North;
        Dictionary<Location, (Content Content, Location Previous)> visited = new() {
            [currentPosition] = (Content.Free, (0, 0)),
        };
        List<MoveDirection> backtrack = [];
        var comp = new IntcodeInterpreter<long>(code);
        var cancellationTokenSource = new CancellationTokenSource();

        comp.Execute(Reader, Writer, cancellationTokenSource.Token);
        return (destinationPosition, visited.Where(v => v.Value.Content == Content.FreeFullyExplored).Select(v => v.Key).ToHashSet());

        static Location GetNextPosition(Location position, MoveDirection direction) {
            return direction switch {
                MoveDirection.North => (position.X, position.Y - 1),
                MoveDirection.South => (position.X, position.Y + 1),
                MoveDirection.West => (position.X - 1, position.Y),
                MoveDirection.East => (position.X + 1, position.Y),
                _ => throw new NotImplementedException(),
            };
        }
        static MoveDirection GetDirection(Location l1, Location l2) {
            if (l2.X > l1.X)
                return MoveDirection.East;
            else if (l2.X < l1.X)
                return MoveDirection.West;
            else if (l2.Y > l1.Y)
                return MoveDirection.South;
            else
                return MoveDirection.North;
        }
        void Backtrack() {
            var (_, previousPosition) = visited[currentPosition];
            visited[currentPosition] = (Content.FreeFullyExplored, previousPosition);
            backtrack.Add(GetDirection(currentPosition, previousPosition));
            currentPosition = previousPosition;
            while (currentPosition != (0, 0) && visited[currentPosition].Content == Content.FreeFullyExplored) {
                (_, previousPosition) = visited[currentPosition];
                backtrack.Add(GetDirection(currentPosition, previousPosition));
                currentPosition = previousPosition;
            }
        }
        long Reader(CancellationToken cancellationToken) {
            if (backtrack.Count > 0) {
                return (long)backtrack[0];
            }
            return (long)direction;
        }
        void Writer(long value, CancellationToken cancellationToken) {
            if (backtrack.Count > 0) {
                backtrack.RemoveAt(0);
                if (backtrack.Count == 0) {
                    var candidates = Neighbors.GetNeighbors(currentPosition, Neighbors.OrthogonalNeighbors)
                        .Where(neighbor => !visited.ContainsKey(neighbor))
                        .ToArray();
                    if (candidates.Length > 0) {
                        direction = GetDirection(currentPosition, candidates[0]);
                        return;
                    }
                    if (currentPosition == (0, 0) && visited[currentPosition].Content == Content.FreeFullyExplored) {
                        cancellationTokenSource.Cancel();
                    }
                    Backtrack();
                    return;
                }
            }
            var nextPosition = GetNextPosition(currentPosition, direction);
            switch ((Status)value) {
                case Status.HitWall: {
                    bool hasNextCandidate = false;
                    Location nextCandidate = default;
                    if (!visited.ContainsKey(nextPosition)) {
                        visited[nextPosition] = (Content.Wall, currentPosition);
                    }
                    var candidates = Neighbors.GetNeighbors(currentPosition, Neighbors.OrthogonalNeighbors)
                        .Where(neighbor => !visited.ContainsKey(neighbor))
                        .ToArray();
                    if (candidates.Length > 0) {
                        hasNextCandidate = true;
                        nextCandidate = candidates[0];
                    }
                    if (!hasNextCandidate) {
                        Backtrack();
                    } else {
                        direction = GetDirection(currentPosition, nextCandidate);
                    }
                    break;
                }
                case Status.MovedSuccessfully: {
                    visited[nextPosition] = (Content.Free, currentPosition);
                    currentPosition = nextPosition;
                    break;
                }
                case Status.ArrivedAtDestination: {
                    visited[nextPosition] = (Content.Free, currentPosition);
                    currentPosition = nextPosition;
                    destinationPosition = currentPosition;
                    break;
                }
            }
        }
    }

    public override object? Part1(PuzzleInput input) {
        var code = input.AsSpan().Split(",").ToNumberArray<long>();

        var (destinationPosition, pathLocations) = GeneratePathLocations(code);
        return Dijkstra.CalcMinimalDistance((0, 0), destinationPosition, GetNeighbors);

        IEnumerable<(Location, int)> GetNeighbors(Location location) {
            foreach (var neighbor in Neighbors.GetNeighbors(location, Neighbors.OrthogonalNeighbors)) {
                if (pathLocations.Contains(neighbor)) {
                    yield return (neighbor, 1);
                }
            }
        }
    }

    public override object? Part2(PuzzleInput input) {
        var code = input.AsSpan().Split(",").ToNumberArray<long>();

        var (destinationPosition, pathLocations) = GeneratePathLocations(code);

        HashSet<Location> generation = [destinationPosition];
        HashSet<Location> visited = [destinationPosition];
        var minutes = 0;
        var positionsToGo = pathLocations.Count - 1;
        while (positionsToGo > 0) {
            HashSet<Location> nextGeneration = [];
            foreach (var location in generation) {
                foreach (var neighbor in Neighbors.GetNeighbors(location, Neighbors.OrthogonalNeighbors)) {
                    if (pathLocations.Contains(neighbor) && !visited.Contains(neighbor)) {
                        if (nextGeneration.Add(neighbor))
                            positionsToGo -= 1;
                        visited.Add(neighbor);
                    }
                }
            }
            generation = nextGeneration;
            minutes += 1;
        }
        return minutes;
    }
}
