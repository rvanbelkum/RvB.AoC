namespace RvB.AoC2018;

using Point = (int X, int Y);
using PointDist = ((int X, int Y) P, int D);

class Day20 : AoCDay {
    private class Phrase {
        public string? Chars;
        public List<Phrase> Options = [];
        public Phrase? NextChars = null;
    }

    private static Phrase MakePhrases(ReadOnlySpan<char> expr, ref int idx) {
        var phrase = new Phrase();
        string chars = "";
        while (expr[idx] != '$' && expr[idx] != '|' && expr[idx] != ')') {
            if (expr[idx] == '(') {
                idx++;
                phrase.Options.Add(MakePhrases(expr, ref idx));
                while (expr[idx] != ')') {
                    idx++;
                    phrase.Options.Add(MakePhrases(expr, ref idx));
                }
                idx++;
                if (expr[idx] != '$')
                    phrase.NextChars = MakePhrases(expr, ref idx);
            } else
                chars += expr[idx++];
        }
        phrase.Chars = chars;
        return phrase;
    }

    class Map {
        public HashSet<Point> Walls = [];
        public HashSet<Point> Rooms = [];
        public HashSet<Point> Doors = [];

        public void AddWall(Point p) { Walls.Add(p); }
        public void AddRoom(Point p) { Rooms.Add(p); }
        public void AddDoor(Point p) { Doors.Add(p); }
    }

    private static void ParseRegEx(Point p, Phrase phrase, Map map) {
        foreach (char c in phrase.Chars!) {
            map.AddRoom(p);
            map.AddWall((p.X - 1, p.Y - 1));
            map.AddWall((p.X - 1, p.Y + 1));
            map.AddWall((p.X + 1, p.Y - 1));
            map.AddWall((p.X + 1, p.Y + 1));
            switch (c) {
                case 'N': { p.Y--; map.AddDoor(p); p.Y--; break; }
                case 'E': { p.X--; map.AddDoor(p); p.X--; break; }
                case 'W': { p.X++; map.AddDoor(p); p.X++; break; }
                case 'S': { p.Y++; map.AddDoor(p); p.Y++; break; }
            }
        }
        if (phrase.Options != null) {
            foreach (var option in phrase.Options) {
                ParseRegEx(p, option, map);
            }
        }
        if (phrase.NextChars != null) {
            ParseRegEx(p, phrase.NextChars, map);
        }
    }

    private static int BFS(Point p, Map map) {
        var queue = new Queue<PointDist>();
        var visited = new HashSet<Point>();
        queue.Enqueue((p, 0));
        int maxDist = 0;
        while (queue.TryDequeue(out var pd)) {
            if (!visited.Add(pd.P)) {
                continue;
            }
            maxDist = Math.Max(maxDist, pd.D);
            if (map.Doors.Contains((pd.P.X - 1, pd.P.Y)))
                queue.Enqueue(((pd.P.X - 2, pd.P.Y), pd.D + 1));
            if (map.Doors.Contains((pd.P.X + 1, pd.P.Y)))
                queue.Enqueue(((pd.P.X + 2, pd.P.Y), pd.D + 1));
            if (map.Doors.Contains((pd.P.X, pd.P.Y - 1)))
                queue.Enqueue(((pd.P.X, pd.P.Y - 2), pd.D + 1));
            if (map.Doors.Contains((pd.P.X, pd.P.Y + 1)))
                queue.Enqueue(((pd.P.X, pd.P.Y + 2), pd.D + 1));
        }
        return maxDist;
    }

    public override object Part1(PuzzleInput input) {
        var p = (0, 0);

        int idx = 1;
        var phrase = MakePhrases(input.AsStringRange(), ref idx);
        var map = new Map();
        ParseRegEx(p, phrase, map);
        int dist = BFS(p, map);
        return dist;
    }

    private static int BFS2(Point p, Map map) {
        var queue = new Queue<PointDist>();
        var visited = new HashSet<Point>();
        queue.Enqueue(new PointDist() { P = p, D = 0 });
        int farRooms = 0;
        while (queue.TryDequeue(out var pd)) {
            if (!visited.Add(pd.P)) {
                continue;
            }
            if (pd.D >= 1000)
                farRooms++;
            if (map.Doors.Contains((pd.P.X - 1, pd.P.Y)))
                queue.Enqueue(((pd.P.X - 2, pd.P.Y), pd.D + 1));
            if (map.Doors.Contains((pd.P.X + 1, pd.P.Y)))
                queue.Enqueue(((pd.P.X + 2, pd.P.Y), pd.D + 1));
            if (map.Doors.Contains((pd.P.X, pd.P.Y - 1)))
                queue.Enqueue(((pd.P.X, pd.P.Y - 2), pd.D + 1));
            if (map.Doors.Contains((pd.P.X, pd.P.Y + 1)))
                queue.Enqueue(((pd.P.X, pd.P.Y + 2), pd.D + 1));
        }
        return farRooms;
    }

    public override object Part2(PuzzleInput input) {
        var p = (0, 0);

        int idx = 1;
        var phrase = MakePhrases(input.AsStringRange(), ref idx);
        var map = new Map();
        ParseRegEx(p, phrase, map);
        int dist = BFS2(p, map);
        return dist;
    }
}
