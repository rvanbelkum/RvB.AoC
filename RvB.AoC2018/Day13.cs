namespace RvB.AoC2018;

class Day13 : AoCDay {
    class Cart {
        private static readonly Dictionary<char, (int X, int Y)> s_moves = new() {
            { '^', ( 0, -1) },
            { 'v', ( 0,  1) },
            { '<', (-1,  0) },
            { '>', ( 1,  0) },
        };
        private static readonly Dictionary<(char, char), char> s_directionChanges = new() {
            { ('^', '/'), '>' },
            { ('^', '\\'), '<' },
            { ('v', '/'), '<' },
            { ('v', '\\'), '>' },
            { ('<', '/'), 'v' },
            { ('<', '\\'), '^' },
            { ('>', '/'), '^' },
            { ('>', '\\'), 'v' },
        };
        private static readonly Dictionary<char, char[]> s_intersectionChanges = new() {
            { '^', ['<', '^', '>'] },
            { 'v', ['>', 'v', '<'] },
            { '<', ['v', '<', '^'] },
            { '>', ['^', '>', 'v'] },
        };

        private char _direction;
        private int _nextIntersection = 0;

        public char Direction => _direction;
        public (int X, int Y) Position;

        public Cart((int X, int Y) position, char direction) {
            Position = position;
            _direction = direction;
        }

        public void Move(List<string> grid) {
            var (x, y) = s_moves[_direction];
            Position = (Position.X + x, Position.Y + y);
            if (s_directionChanges.TryGetValue((_direction, grid[Position.Y][Position.X]), out var newDirection)) {
                _direction = newDirection;
            } else if (grid[Position.Y][Position.X] == '+') {
                _direction = s_intersectionChanges[_direction][_nextIntersection];
                _nextIntersection = (_nextIntersection + 1) % 3;
            }
        }
    }

    class Map {
        public List<Cart> Carts = [];
        public List<string> Grid = [];
        public (int X, int Y) LastCrashLocation = (-1, -1);

        public void SortCarts() {
            Carts.Sort((cart1, cart2) => {
                if (cart1.Position.Y < cart2.Position.Y)
                    return -1;
                if (cart1.Position.Y == cart2.Position.Y && cart1.Position.X < cart2.Position.X)
                    return -1;
                return 1;
            });
        }

        public bool NextTick(bool removeCrashed) {
            bool crash = false;
            SortCarts();

            Dictionary<(int X, int Y), Cart> cartPositions = [];
            Carts.ForEach(c => cartPositions.Add(c.Position, c));

            int cartNr = 0;
            while (cartNr < Carts.Count) {
                var cart = Carts[cartNr];
                cartPositions.Remove((cart.Position.X, cart.Position.Y));

                cart.Move(Grid);

                if (cartPositions.TryGetValue(cart.Position, out var cart2)) {
                    LastCrashLocation = cart.Position;
                    if (removeCrashed) {
                        Carts.Remove(cart);
                        cartPositions.Remove(cart2.Position);
                        if (Carts.IndexOf(cart2) < cartNr) {
                            cartNr -= 1;
                        }
                        Carts.Remove(cart2);
                    } else {
                        return false;
                    }
                    crash = true;
                } else {
                    cartPositions.Add(cart.Position, cart);
                    cartNr += 1;
                }
            }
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
                    map.Carts.Add(new Cart((x, y), line[x]));
                } else if ("^v".Contains(line[x])) {
                    l += '|';
                    map.Carts.Add(new Cart((x, y), line[x]));
                } else {
                    l += line[x];
                }
            }
            map.Grid.Add(l);
        }

        while (map.NextTick(false)) {
            ;
        }
        var result = map.LastCrashLocation;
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
                    map.Carts.Add(new Cart((x, y), line[x]));
                } else if ("^v".Contains(line[x])) {
                    l += '|';
                    map.Carts.Add(new Cart((x, y), line[x]));
                } else {
                    l += line[x];
                }
            }
            map.Grid.Add(l);
        }
        var result = (0, 0);
        while (map.Carts.Count > 1) {
            map.NextTick(true);
        }
        if (map.Carts.Count == 1) {
            result = (map.Carts[0].Position.X, map.Carts[0].Position.Y);
        }
        return result;
    }
}
