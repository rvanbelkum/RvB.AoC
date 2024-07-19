using System.Drawing;

namespace RvB.AoC2018;

class Day13 : AoCDay {

    class Cart {
        public Point Position;
        public char Direction;
        public int NextIntersection = 0;
        public Cart(Point position, char direction) {
            Position = position;
            Direction = direction;
        }
    }
    class Map {
        public List<Cart> Carts = [];
        public List<string> Grid = [];
        char[] intersections = { 'L', 'S', 'R' };
        Dictionary<string, Cart> CartPos = [];

        public void Init() {
            CartPos.Clear();
            foreach (var c in Carts) {
                CartPos.Add($"{c.Position.X},{c.Position.Y}", c);
            }
        }

        public void SortCarts() {
            Carts.Sort(delegate (Cart c, Cart d) { if (c.Position.Y < d.Position.Y) return -1; if (c.Position.Y == d.Position.Y && c.Position.X < d.Position.X) return -1; return 1; });
        }

        public bool MoveCarts() {
            bool crash = false;
            SortCarts();
            Init();
            foreach (var c in Carts) {
                string key = $"{c.Position.X},{c.Position.Y}";
                CartPos.Remove(key);
                switch (c.Direction) {
                    case '^': {
                        c.Position.Y--;
                        if (Grid[c.Position.Y][c.Position.X] == '/')
                            c.Direction = '>';
                        else if (Grid[c.Position.Y][c.Position.X] == '\\')
                            c.Direction = '<';
                        else if (Grid[c.Position.Y][c.Position.X] == '+') {
                            switch (intersections[c.NextIntersection]) {
                                case 'L': { c.Direction = '<'; break; }
                                case 'R': { c.Direction = '>'; break; }
                            }
                            c.NextIntersection = (c.NextIntersection + 1) % intersections.Length;
                        }
                        break;
                    }
                    case 'v': {
                        c.Position.Y++;
                        if (Grid[c.Position.Y][c.Position.X] == '/')
                            c.Direction = '<';
                        else if (Grid[c.Position.Y][c.Position.X] == '\\')
                            c.Direction = '>';
                        else if (Grid[c.Position.Y][c.Position.X] == '+') {
                            switch (intersections[c.NextIntersection]) {
                                case 'L': { c.Direction = '>'; break; }
                                case 'R': { c.Direction = '<'; break; }
                            }
                            c.NextIntersection = (c.NextIntersection + 1) % intersections.Length;
                        }
                        break;
                    }
                    case '<': {
                        c.Position.X--;
                        if (Grid[c.Position.Y][c.Position.X] == '/')
                            c.Direction = 'v';
                        else if (Grid[c.Position.Y][c.Position.X] == '\\')
                            c.Direction = '^';
                        else if (Grid[c.Position.Y][c.Position.X] == '+') {
                            switch (intersections[c.NextIntersection]) {
                                case 'L': { c.Direction = 'v'; break; }
                                case 'R': { c.Direction = '^'; break; }
                            }
                            c.NextIntersection = (c.NextIntersection + 1) % intersections.Length;
                        }
                        break;
                    }
                    case '>': {
                        c.Position.X++;
                        if (Grid[c.Position.Y][c.Position.X] == '/')
                            c.Direction = '^';
                        else if (Grid[c.Position.Y][c.Position.X] == '\\')
                            c.Direction = 'v';
                        else if (Grid[c.Position.Y][c.Position.X] == '+') {
                            switch (intersections[c.NextIntersection]) {
                                case 'L': { c.Direction = '^'; break; }
                                case 'R': { c.Direction = 'v'; break; }
                            }
                            c.NextIntersection = (c.NextIntersection + 1) % intersections.Length;
                        }
                        break;
                    }
                }
                key = $"{c.Position.X},{c.Position.Y}";
                if (CartPos.ContainsKey(key)) {
                    crash = true;
                } else {
                    CartPos.Add(key, c);
                }
            }
            SortCarts();
            return !crash;
        }
        public bool MoveCarts2() {
            bool crash = false;
            SortCarts();
            Init();

            int cartNr = 0;
            while (cartNr < Carts.Count) {
                var c = Carts[cartNr];
                string key = $"{c.Position.X},{c.Position.Y}";
                CartPos.Remove(key);
                switch (c.Direction) {
                    case '^': {
                        c.Position.Y--;
                        if (Grid[c.Position.Y][c.Position.X] == '/')
                            c.Direction = '>';
                        else if (Grid[c.Position.Y][c.Position.X] == '\\')
                            c.Direction = '<';
                        else if (Grid[c.Position.Y][c.Position.X] == '+') {
                            switch (intersections[c.NextIntersection]) {
                                case 'L': { c.Direction = '<'; break; }
                                case 'R': { c.Direction = '>'; break; }
                            }
                            c.NextIntersection = (c.NextIntersection + 1) % intersections.Length;
                        }
                        break;
                    }
                    case 'v': {
                        c.Position.Y++;
                        if (Grid[c.Position.Y][c.Position.X] == '/')
                            c.Direction = '<';
                        else if (Grid[c.Position.Y][c.Position.X] == '\\')
                            c.Direction = '>';
                        else if (Grid[c.Position.Y][c.Position.X] == '+') {
                            switch (intersections[c.NextIntersection]) {
                                case 'L': { c.Direction = '>'; break; }
                                case 'R': { c.Direction = '<'; break; }
                            }
                            c.NextIntersection = (c.NextIntersection + 1) % intersections.Length;
                        }
                        break;
                    }
                    case '<': {
                        c.Position.X--;
                        if (Grid[c.Position.Y][c.Position.X] == '/')
                            c.Direction = 'v';
                        else if (Grid[c.Position.Y][c.Position.X] == '\\')
                            c.Direction = '^';
                        else if (Grid[c.Position.Y][c.Position.X] == '+') {
                            switch (intersections[c.NextIntersection]) {
                                case 'L': { c.Direction = 'v'; break; }
                                case 'R': { c.Direction = '^'; break; }
                            }
                            c.NextIntersection = (c.NextIntersection + 1) % intersections.Length;
                        }
                        break;
                    }
                    case '>': {
                        c.Position.X++;
                        if (Grid[c.Position.Y][c.Position.X] == '/')
                            c.Direction = '^';
                        else if (Grid[c.Position.Y][c.Position.X] == '\\')
                            c.Direction = 'v';
                        else if (Grid[c.Position.Y][c.Position.X] == '+') {
                            switch (intersections[c.NextIntersection]) {
                                case 'L': { c.Direction = '^'; break; }
                                case 'R': { c.Direction = 'v'; break; }
                            }
                            c.NextIntersection = (c.NextIntersection + 1) % intersections.Length;
                        }
                        break;
                    }
                }
                key = $"{c.Position.X},{c.Position.Y}";
                if (CartPos.ContainsKey(key)) {
                    Carts.Remove(c);
                    c = CartPos[key];
                    CartPos.Remove(key);
                    if (Carts.IndexOf(c) < cartNr) {
                        cartNr--;
                    }
                    Carts.Remove(c);
                    crash = true;
                } else {
                    CartPos.Add(key, c);
                    cartNr++;
                }
            }
            SortCarts();
            return !crash;
        }
    }

    public override object Part1(PuzzleInput input) {
        string[] lines = input.AsLineArray;
        var map = new Map();
        for (int y = 0; y < lines.Length; ++y) {
            string line = lines[y];
            string l = "";
            for (int x = 0; x < line.Length; ++x) {
                if ("<>".Contains(line[x])) {
                    l += '-';
                    map.Carts.Add(new Cart(new Point(x, y), line[x]));
                } else if ("^v".Contains(line[x])) {
                    l += '|';
                    map.Carts.Add(new Cart(new Point(x, y), line[x]));
                } else {
                    l += line[x];
                }
            }
            map.Grid.Add(l);
        }

        while (map.MoveCarts()) { }
        foreach (var cart in map.Carts) {
            Console.WriteLine($"({cart.Position.X},{cart.Position.Y}):{cart.Direction}");
        }
        var result = string.Empty;
        for (int c = 1; c < map.Carts.Count; c++) {
            if (map.Carts[c].Position.X == map.Carts[c - 1].Position.X && map.Carts[c].Position.Y == map.Carts[c - 1].Position.Y) {
                result = $"Clash at ({map.Carts[c].Position.X},{map.Carts[c].Position.Y})";
                break;
            }
        }
        return result;
    }

    public override object Part2(PuzzleInput input) {
        string[] lines = input.AsLineArray;
        var map = new Map();
        for (int y = 0; y < lines.Length; ++y) {
            string line = lines[y];
            string l = "";
            for (int x = 0; x < line.Length; ++x) {
                if ("<>".Contains(line[x])) {
                    l += '-';
                    map.Carts.Add(new Cart(new Point(x, y), line[x]));
                } else if ("^v".Contains(line[x])) {
                    l += '|';
                    map.Carts.Add(new Cart(new Point(x, y), line[x]));
                } else {
                    l += line[x];
                }
            }
            map.Grid.Add(l);
        }
        var result = string.Empty;
        while (true) {
            while (map.MoveCarts2()) { };
            /*map.SortCarts();
            int c = map.Carts.Count - 1;
            while (c > 0) { 
                if (map.Carts[c].Position.X == map.Carts[c - 1].Position.X && map.Carts[c].Position.Y == map.Carts[c - 1].Position.Y) {
                    map.Carts.RemoveAt(c);
                    map.Carts.RemoveAt(c - 1);
                    c -= 2;
                } else {
                    c--;
                }
            }*/
            if (map.Carts.Count == 0) {
                result = "No last cart";
                break;
            } else if (map.Carts.Count == 1) {
                result = $"Last cart at ({map.Carts[0].Position.X},{map.Carts[0].Position.Y})";
                break;
            }
        }
        return result;
    }
}
