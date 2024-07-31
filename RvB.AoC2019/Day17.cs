using RvB.Collections;
using RvB.Numerics;
using System.Buffers;
using System.Collections.Generic;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Location = (int X, int Y);

namespace RvB.AoC2019;

public class Day17 : AoCDay {
    enum Direction {
        North = 1,
        South = 2,
        West = 3,
        East = 4
    }
    enum Rotation {
        L,
        R
    }

    (HashSet<Location> PathLocations, Location RobotLocation, Direction RobotDirection) ScanImage(long[] code) {
        Location robotLocation = default;
        Direction robotDirection = default;
        HashSet<Location> pathLocations = [];
        Location location = (0, 0);
        var comp = new IntcodeInterpreter<long>(code);
        comp.Execute(Reader, Writer);
        return (pathLocations, robotLocation, robotDirection);

        long Reader(CancellationToken token) => throw new NotImplementedException();

        void Writer(long value, CancellationToken token) {
            if (value == 10) {
                location = (0, location.Y + 1);

            } else {
                var c = (char)value;
                if (c != '.') {
                    if (c != '#') {
                        robotLocation = location;
                        robotDirection = c switch {
                            '^' => Direction.North,
                            'v' => Direction.South,
                            '>' => Direction.East,
                            '<' => Direction.West,
                            _ => throw new NotImplementedException()
                        };
                    }
                    pathLocations.Add(location);
                }
                location.X += 1;
            }
        }
    }

    public override object? Part1(PuzzleInput input) {
        var code = input.AsSpan().Split(",").ToNumberArray<long>();
        var (pathLocations, _, _) = ScanImage(code);

        HashSet<Location> crossings = [];
        var location = pathLocations.First();
        Queue<Location> todo = [];
        todo.Enqueue(location);
        HashSet<Location> visited = [];
        while (todo.TryDequeue(out location)) {
            if (!visited.Add(location)) {
                continue;
            }
            var neighbors = Neighbors.GetOrthogonalNeighbors(location).Where(pathLocations.Contains).ToArray();
            if (neighbors.Length > 2) {
                crossings.Add(location);
            }
            foreach (var neighbor in neighbors) {
                todo.Enqueue(neighbor);
            }
        }
        return crossings.Sum(c => c.X * c.Y);
    }

    void Display(HashSet<Location> PathLocations, Location RobotLocation, Direction RobotDirection) {
        var minX = PathLocations.Min(k => k.X);
        var maxX = PathLocations.Max(k => k.X);
        var minY = PathLocations.Min(k => k.Y);
        var maxY = PathLocations.Max(k => k.Y);
        for (var y = minY; y <= maxY; y++) {
            for (var x = minX; x <= maxX; x++) {
                if ((x, y) == RobotLocation) {
                    Console.Write('D');
                } else if (PathLocations.Contains((x, y))) {
                    Console.Write('#');
                } else {
                    Console.Write(' ');
                }
            }
            Console.WriteLine();
        }
    }

    private static int SumLength(Span<string> span) {
        var sum = 0;
        foreach (var item in span)
            sum += item.Length;
        return sum;
    }

    private static string Join(Span<string> span) {
        Span<char> buf = stackalloc char[21];
        int i = 0;
        foreach (var item in span) {
            item.CopyTo(buf.Slice(i));
            i += item.Length;
            buf[i++] = ',';
        }
        return buf[..(i - 1)].ToString();
    }

    private static bool FindSequences(string text, int count, List<string> sequences) {
        var steps = text.Split(',').AsSpan();
        for (var seqLength = 10; seqLength >= 2; seqLength -= 1) {
            for (var k = 0; k < steps.Length - seqLength; k += 1) {
                var seq = steps.Slice(k, seqLength);
                if (seq.Contains("X") || SumLength(seq) + seq.Length - 1 > 20)
                    continue;
                for (var m = k + seqLength; m < steps.Length - seqLength; m += 1) {
                    var seq2 = steps.Slice(m, seqLength);
                    if (!seq.SequenceEqual(seq2)) {
                        continue;
                    }
                    var seqStr = Join(seq);
                    var replace = text.Replace(seqStr, "X");
                    if (count > 1) {
                        if (FindSequences(replace, count - 1, sequences)) {
                            sequences.Add(seqStr);
                            return true;
                        }
                    } else {
                        if (replace.ContainsOnly("X,") && replace.Length <= 20) {
                            sequences.Add(seqStr);
                            return true;
                        }
                    }
                    break;
                }
            }
        }
        return false;
    }

    public override object? Part2(PuzzleInput input) {
        var code = input.AsSpan().Split(",").ToNumberArray<long>();

        var (pathLocations, robotLocation, robotDirection) = ScanImage(code);
        //Display(pathLocations, robotLocation, robotDirection);
        Location delta = robotDirection switch {
            Direction.North => (0, -1),
            Direction.South => (0, 1),
            Direction.West => (0, -1),
            Direction.East => (0, 1),
            _ => throw new NotImplementedException()
        };
        var pathLength = 1;
        var stepSequence = string.Empty;
        var lastRotation = string.Empty;
        while (true) {
            var nextLocation = (robotLocation.X + delta.X, robotLocation.Y + delta.Y);
            if (!pathLocations.Contains(nextLocation)) {
                var neighbors = Neighbors.GetOrthogonalNeighbors(robotLocation).Where(l => pathLocations.Contains(l) && l != (robotLocation.X - delta.X, robotLocation.Y - delta.Y)).ToArray();
                if (neighbors.Length == 0) {
                    stepSequence += $"{lastRotation},{pathLength}";
                    break;
                }
                if (neighbors.Length == 1) {
                    if (lastRotation != string.Empty) {
                        stepSequence += $"{lastRotation},{pathLength},";
                        pathLength = 1;
                    }
                    Location newDelta = (neighbors[0].Col - robotLocation.X, neighbors[0].Row - robotLocation.Y);
                    Rotation rotation;
                    if (delta.X == 0)
                        rotation = (newDelta.X == delta.Y) ? Rotation.L : Rotation.R;
                    else
                        rotation = (newDelta.Y == delta.X) ? Rotation.R : Rotation.L;
                    lastRotation = rotation.ToString();
                    delta = newDelta;
                    nextLocation = neighbors[0];
                } else {
                    throw new Exception();
                }
            } else {
                pathLength += 1;
            }
            robotLocation = nextLocation;
        }

        var movementFunctions = new List<string>();
        if (!FindSequences(stepSequence, 3, movementFunctions)) {
            throw new Exception();
        }
        var mainMovementRoutine = stepSequence;
        for (var seq = 0; seq < movementFunctions.Count; seq += 1) {
            mainMovementRoutine = mainMovementRoutine.Replace(movementFunctions[seq], ((char)(seq + 'A')).ToString());
            movementFunctions[seq] += "\n";
        }
        var inputText = mainMovementRoutine += "\n" + string.Join("", movementFunctions) + "n\n";
        var inputIndex = 0;
        long cleanup = 0;

        code[0] = 2;
        var comp = new IntcodeInterpreter<long>(code);
        comp.Execute(Reader, Writer);

        return cleanup;

        void Writer(long value, CancellationToken token) {
            cleanup = value;
        }

        long Reader(CancellationToken token) {
            if (inputIndex < inputText.Length) {
                return inputText[inputIndex++];
            }
            return 0;
        }
    }
}
