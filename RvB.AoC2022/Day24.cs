using System.Diagnostics.CodeAnalysis;

namespace RvB.AoC2022;

public class Day24 : AoCDay {
    class State {
        static readonly (int, int)[] s_directions = [(1, 0), (0, 1), (-1, 0), (0, -1)];
        static readonly char[] s_chars = ['.', '>', 'v', '2', '<', '2', '2', '3', '^', '2', '2', '3', '2', '3', '3', '4'];

        public static int[][]? Map;
        public static State? StartState;
        public static State? EndState;
        public static int InitialWait = 0;
        public int Distance;
        public int X;
        public int Y;

        [MemberNotNullWhen(true, nameof(StartState))]
        public static bool IsStartState(int x, int y) => StartState is not null && (x == StartState.X && y == StartState.Y);

        [MemberNotNullWhen(true, nameof(EndState))]
        public static bool IsEndState(int x, int y) => EndState is not null && (x == EndState.X && y == EndState.Y);

        public State() { }

        static void PrintMap(int[][] map) {
            for (var r = 0; r < map.Length; r++) {
                for (var c = 0; c < map[r].Length; c++) {
                    char t = s_chars[map[r][c]];
                    Console.Write(t);
                }
                Console.WriteLine();
            }
            Console.WriteLine("---\r\n");
        }

        public IEnumerable<(State, int)> GetConnectedNodes() {
            if (Map is null)
                throw new Exception();
            int relDistance = 1;
            int maxWait;
            if (IsStartState(X, Y)) {
                relDistance += InitialWait;
                maxWait = 0;
            } else {
                maxWait = 10;
            }
            while (maxWait >= 0) {
                foreach (var (dx, dy) in s_directions) {
                    var (x, y) = (X + dx, Y + dy);
                    if (x < 0 || y < 0 || y >= Map.Length || x >= Map[y].Length)
                        continue;
                    if (GetMapValue(x, y, Distance + relDistance) == 0) {
                        if (IsEndState(x, y)) {
                            EndState.Distance = Math.Min(EndState.Distance, Distance + relDistance);
                        }
                        yield return (new() { Distance = Distance + relDistance, X = x, Y = y }, relDistance);
                    }
                }
                // Can we wait a turn?
                if (GetMapValue(X, Y, Distance + relDistance) != 0) {
                    // No!
                    break;
                }
                relDistance += 1;
                maxWait -= 1;
            }
        }

        public static int GetMapValue(int x, int y, int distance) {
            if (Map is null)
                throw new Exception();
            if (x == 0 || y == 0 || y == Map.Length - 1 || x == Map[0].Length - 1)
                return Map[y][x];
            int l = Map.Length - 2;
            int w = Map[0].Length - 2;
            var xr = (x - 1 + distance) % w + 1;
            var xl = (x - 1 - distance) % w + 1;
            if (xl < 1)
                xl += w;
            var yb = (y - 1 + distance) % l + 1;
            var yt = (y - 1 - distance) % l + 1;
            if (yt < 1)
                yt += l;
            var v = 0;
            if ((Map[y][xl] & 1) == 1)
                v |= 1;
            if ((Map[y][xr] & 4) == 4)
                v |= 4;
            if ((Map[yt][x] & 2) == 2)
                v |= 2;
            if ((Map[yb][x] & 8) == 8)
                v |= 8;
            return v;
        }

        public override int GetHashCode() => HashCode.Combine(X, Y, Distance);

        public override bool Equals(object? obj) {
            return (obj is not null) && obj is State state && X == state.X && Y == state.Y && Distance == state.Distance;
        }

        public override string ToString() => $"{Distance}: ({X},{Y})";
    }

    static int[][] GetNextMap(int[][] map) {
        int[][] newMap = new int[map.Length][];

        for (var r = 0; r < map.Length; r++) {
            newMap[r] = new int[map[r].Length];
        }
        for (var r = 0; r < map.Length; r++) {
            for (var c = 0; c < map[r].Length; c++) {
                if (map[r][c] > 0) {
                    var (x, y) = (c, r);
                    if ((map[r][c] & 1) == 1) {
                        if (x == map[r].Length - 2)
                            newMap[y][1] |= 1;
                        else
                            newMap[y][x + 1] |= 1;
                    }
                    if ((map[r][c] & 2) == 2) {
                        if (y == map.Length - 2)
                            newMap[1][x] |= 2;
                        else
                            newMap[y + 1][x] |= 2;
                    }
                    if ((map[r][c] & 4) == 4) {
                        if (x == 1)
                            newMap[y][map[r].Length - 2] |= 4;
                        else
                            newMap[y][x - 1] |= 4;
                    }
                    if ((map[r][c] & 8) == 8) {
                        if (y == 1)
                            newMap[map.Length - 2][x] |= 8;
                        else
                            newMap[y - 1][x] |= 8;
                    }
                } else if (map[r][c] < 0) {
                    newMap[r][c] = map[r][c];
                }
            }
        }
        return newMap;
    }

    static int GCD(int a, int b) {
        while (b != 0) {
            (a, b) = (b, a % b);
        }
        return a;
    }
    static int LCM(int a, int b) {
        return (a * b) / GCD(a, b);
    }

    public override object Part1(PuzzleInput input) {
        long result = 0;

        var lines = input.AsLineArray;
        var map = lines
            .Select(l => l.Select(c => c switch {
                '.' => 0,
                '>' => 1,
                'v' => 2,
                '<' => 4,
                '^' => 8,
                _ => -1
            }).ToArray())
            .ToArray();
        var meX = map[0].Select((c, i) => new { c, i }).Where(c => c.c == 0).Select(c => c.i).First();
        var meY = 0;
        var endX = map[^1].Select((c, i) => new { c, i }).Where(c => c.c == 0).Select(c => c.i).First();
        var endY = map.Length - 1;

        var startState = new State() { Distance = 0, X = meX, Y = meY };
        var endState = new State() { Distance = int.MaxValue, X = endX, Y = endY };

        State.Map = map;
        State.StartState = startState;
        State.EndState = endState;
        result = Dijkstra.CalcMinimalDistance(startState, s => State.IsEndState(s.X, s.Y), n => n.GetConnectedNodes(), 0);

        return result;
    }

    public override object Part2(PuzzleInput input) {
        long result = 0;

        var lines = input.AsLineArray;
        var map = lines
            .Select(l => l.Select(c => c switch {
                '.' => 0,
                '>' => 1,
                'v' => 2,
                '<' => 4,
                '^' => 8,
                _ => -1
            }).ToArray())
            .ToArray();
        var meX = map[0].Select((c, i) => new { c, i }).Where(c => c.c == 0).Select(c => c.i).First();
        var meY = 0;
        var endX = map[^1].Select((c, i) => new { c, i }).Where(c => c.c == 0).Select(c => c.i).First();
        var endY = map.Length - 1;

        var startState = new State() { Distance = 0, X = meX, Y = meY };
        var endState = new State() { Distance = int.MaxValue, X = endX, Y = endY };
        State.Map = map;

        State.StartState = startState;
        State.EndState = endState;
        result = Dijkstra.CalcMinimalDistance(startState, s => State.IsEndState(s.X, s.Y), n => n.GetConnectedNodes(), 0);

        var dist = 0;
        var wait = 0;
        State.StartState = endState;
        startState.Distance = int.MaxValue;
        State.EndState = startState;
        while (dist == 0) {
            State.InitialWait = wait++;
            dist = Dijkstra.CalcMinimalDistance(endState, s => State.IsEndState(s.X, s.Y), n => n.GetConnectedNodes(), 0);
        }
        result += dist;

        State.StartState = startState;
        endState.Distance = int.MaxValue;
        State.EndState = endState;
        dist = 0;
        wait = 0;
        while (dist == 0) {
            State.InitialWait = wait++;
            dist = Dijkstra.CalcMinimalDistance(startState, s => State.IsEndState(s.X, s.Y), n => n.GetConnectedNodes(), 0);
        }
        result += dist;
        return result;
    }
}
