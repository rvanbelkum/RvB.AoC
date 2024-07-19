using System.Drawing;

namespace RvB.AoC2018;

class Day20 : AoCDay {
    class Phrase {
        public string Chars;
        public List<Phrase> Options = new List<Phrase>();
        public Phrase NextChars = null;
    }

    Phrase MakePhrases(string expr, ref int idx) {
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
        public List<Point> Walls = new List<Point>();
        public void AddWall(Point p) { if (!Walls.Contains(p)) Walls.Add(p); }
        public List<Point> Rooms = new List<Point>();
        public void AddRoom(Point p) { if (!Rooms.Contains(p)) Rooms.Add(p); }
        public List<Point> Doors = new List<Point>();
        public void AddDoor(Point p) { if (!Doors.Contains(p)) Doors.Add(p); }
    }

    void ParseRegEx(Point p, Phrase phrase, Map map) {
        foreach (char c in phrase.Chars) {
            map.AddRoom(p);
            map.AddWall(new Point(p.X - 1, p.Y - 1));
            map.AddWall(new Point(p.X - 1, p.Y + 1));
            map.AddWall(new Point(p.X + 1, p.Y - 1));
            map.AddWall(new Point(p.X + 1, p.Y + 1));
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

    class PointDist {
        public Point P;
        public int D;
    }

    int BFS(Point p, Map map) {
        var queue = new Queue<PointDist>();
        var visited = new Dictionary<Point, bool>();
        queue.Enqueue(new PointDist() { P = p, D = 0 });
        int maxDist = 0;
        while (queue.Count > 0) {
            var pd = queue.Dequeue();
            if (visited.ContainsKey(pd.P)) {
                continue;
            }
            visited.Add(pd.P, true);
            maxDist = Math.Max(maxDist, pd.D);
            if (map.Doors.Contains(new Point(pd.P.X - 1, pd.P.Y)))
                queue.Enqueue(new PointDist() { P = new Point(pd.P.X - 2, pd.P.Y), D = pd.D + 1 });
            if (map.Doors.Contains(new Point(pd.P.X + 1, pd.P.Y)))
                queue.Enqueue(new PointDist() { P = new Point(pd.P.X + 2, pd.P.Y), D = pd.D + 1 });
            if (map.Doors.Contains(new Point(pd.P.X, pd.P.Y - 1)))
                queue.Enqueue(new PointDist() { P = new Point(pd.P.X, pd.P.Y - 2), D = pd.D + 1 });
            if (map.Doors.Contains(new Point(pd.P.X, pd.P.Y + 1)))
                queue.Enqueue(new PointDist() { P = new Point(pd.P.X, pd.P.Y + 2), D = pd.D + 1 });
        }
        return maxDist;
    }

    public override object Part1(PuzzleInput input) {
        var p = new Point(0, 0);

        int idx = 1;
        var phrase = MakePhrases(input, ref idx);
        var map = new Map();
        ParseRegEx(p, phrase, map);
        int dist = BFS(p, map);
        return dist;
    }

    int BFS2(Point p, Map map) {
        var queue = new Queue<PointDist>();
        var visited = new Dictionary<Point, bool>();
        queue.Enqueue(new PointDist() { P = p, D = 0 });
        int farRooms = 0;
        while (queue.Count > 0) {
            var pd = queue.Dequeue();
            if (visited.ContainsKey(pd.P)) {
                continue;
            }
            visited.Add(pd.P, true);
            if (pd.D >= 1000)
                farRooms++;
            if (map.Doors.Contains(new Point(pd.P.X - 1, pd.P.Y)))
                queue.Enqueue(new PointDist() { P = new Point(pd.P.X - 2, pd.P.Y), D = pd.D + 1 });
            if (map.Doors.Contains(new Point(pd.P.X + 1, pd.P.Y)))
                queue.Enqueue(new PointDist() { P = new Point(pd.P.X + 2, pd.P.Y), D = pd.D + 1 });
            if (map.Doors.Contains(new Point(pd.P.X, pd.P.Y - 1)))
                queue.Enqueue(new PointDist() { P = new Point(pd.P.X, pd.P.Y - 2), D = pd.D + 1 });
            if (map.Doors.Contains(new Point(pd.P.X, pd.P.Y + 1)))
                queue.Enqueue(new PointDist() { P = new Point(pd.P.X, pd.P.Y + 2), D = pd.D + 1 });
        }
        return farRooms;
    }
    public override object Part2(PuzzleInput input) {
        var p = new Point(0, 0);

        int idx = 1;
        var phrase = MakePhrases(input, ref idx);
        var map = new Map();
        ParseRegEx(p, phrase, map);
        int dist = BFS2(p, map);
        return dist;
    }
}
