namespace RvB.AoC2019;

using System.Linq;
using Location = (int X, int Y);
using Location3D = (int X, int Y, int Level);

public class Day24 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        HashSet<Location> bugs = [];
        {
            var y = 0;
            foreach (var line in input.GetLinesAsSpans()) {
                var x = 0;
                foreach (var c in line) {
                    if (c == '#') {
                        bugs.Add((x, y));
                    }
                    x += 1;
                }
                y += 1;
            }
        }
        Dictionary<int, HashSet<Location>> visited = [];
        visited.Add(CalcId(bugs), bugs);
        var result = 0;
        while (true) {
            HashSet<Location> newBugs = [];
            foreach (var bug in bugs) {
                ProcessLocation(bugs, newBugs, bug);
                foreach (var n in GetNeighbors(bug)) {
                    ProcessLocation(bugs, newBugs, n);
                }
            }
            bugs = newBugs;
            var id = CalcId(bugs);
            if (visited.ContainsKey(id)) {
                result = id;
                break;
            }
            visited[id] = bugs;
        }
        return result;

        static int CalcId(HashSet<Location> bugs)
            => bugs.Sum(b => 1 << (5 * b.Y + b.X));

        static IEnumerable<Location> GetNeighbors(Location bug) {
            foreach (var n in Neighbors.GetOrthogonalNeighbors(bug)) {
                if ((uint)n.Col < 5u && (uint)n.Row < 5u)
                    yield return n;
            }
        }
        static int CountNeighborBugs(HashSet<Location> bugs, Location bug)
            => GetNeighbors(bug).Where(bugs.Contains).Count();

        static void ProcessLocation(HashSet<Location> bugs, HashSet<Location> newBugs, Location bug) {
            var count = CountNeighborBugs(bugs, bug);
            if (bugs.Contains(bug)) {
                if (count == 1) {
                    newBugs.Add(bug);
                }
            } else {
                if (count == 1 || count == 2) {
                    newBugs.Add(bug);
                }
            }
        }
    }

    public override object? Part2(PuzzleInput input) {
        HashSet<Location3D> bugs = [];

        var y = 0;
        foreach (var line in input.GetLinesAsSpans()) {
            var x = 0;
            foreach (var c in line) {
                if (c == '#') {
                    bugs.Add((x, y, 0));
                }
                x += 1;
            }
            y += 1;
        }
        for (var i = 0; i < 200; i += 1) {
            HashSet<Location3D> newBugs = [];
            foreach (var bug in bugs) {
                ProcessLocation(bugs, newBugs, bug);
                foreach (var n in GetNeighbors(bug)) {
                    ProcessLocation(bugs, newBugs, n);
                }
            }
            bugs = newBugs;
        }
        return bugs.Count;

        static IEnumerable<Location3D> GetNeighbors(Location3D bug) {
            foreach (var n in Neighbors.GetOrthogonalNeighbors((bug.X, bug.Y))) {
                if (n == (2, 2)) {
                    if (bug.X == 1 && bug.Y == 2) {
                        foreach (var y in Enumerable.Range(0, 5)) { 
                            yield return (0, y, bug.Level + 1);
                        }
                    } else if (bug.X == 3 && bug.Y == 2) {
                        foreach (var y in Enumerable.Range(0, 5)) {
                            yield return (4, y, bug.Level + 1);
                        }
                    } else if (bug.X == 2 && bug.Y == 1) {
                        foreach (var x in Enumerable.Range(0, 5)) {
                            yield return (x, 0, bug.Level + 1);
                        }
                    } else if (bug.X == 2 && bug.Y == 3) {
                        foreach (var x in Enumerable.Range(0, 5)) {
                            yield return (x, 4, bug.Level + 1);
                        }
                    }

                } else if ((uint)n.Col < 5u && (uint)n.Row < 5u) {
                    yield return (n.Col, n.Row, bug.Level);
                } else if (n.Col < 0) {
                    if ((uint)n.Row < 5u)
                        yield return (1, 2, bug.Level - 1);
                    else if (n.Row < 0)
                        yield return (1, 1, bug.Level - 1);
                    else if (n.Row >= 5)
                        yield return (1, 3, bug.Level - 1);
                } else if (n.Col >= 5) {
                    if ((uint)n.Row < 5u)
                        yield return (3, 2, bug.Level - 1);
                    else if (n.Row < 0)
                        yield return (3, 1, bug.Level - 1);
                    else if (n.Row >= 5)
                        yield return (3, 3, bug.Level - 1);
                } else if (n.Row < 0) {
                    if ((uint)n.Col < 5u)
                        yield return (2, 1, bug.Level - 1);
                } else if (n.Row >= 5) {
                    if ((uint)n.Col < 5u)
                        yield return (2, 3, bug.Level - 1);
                }
            }
        }

        static int CountNeighborBugs(HashSet<Location3D> bugs, Location3D bug)
            => GetNeighbors(bug).Where(bugs.Contains).Count();

        static void ProcessLocation(HashSet<Location3D> bugs, HashSet<Location3D> newBugs, Location3D bug) {
            var count = CountNeighborBugs(bugs, bug);
            if (bugs.Contains(bug)) {
                if (count == 1) {
                    newBugs.Add(bug);
                }
            } else {
                if (count == 1 || count == 2) {
                    newBugs.Add(bug);
                }
            }
        }
    }
}
