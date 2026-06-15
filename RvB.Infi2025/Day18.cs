namespace RvB.Infi2025;

using Pos = (int x, int y);

public class Day18 : AoCDay {
    public static readonly (int, int) Left = (-1, 0);
    public static readonly (int, int) Right = (1, 0);
    public static readonly (int, int) Up = (0, -1);
    public static readonly (int, int) Down = (0, 1);

    private static readonly Dictionary<char, List<(int dx, int dy)>> s_movesByChar = new() {
        ['║'] = [Up, Down],
        ['╔'] = [Right, Down],
        ['╗'] = [Left, Down],
        ['╠'] = [Right, Up, Down],
        ['╦'] = [Left, Right, Down],
        ['╚'] = [Right, Up],
        ['╝'] = [Left, Up],
        ['╬'] = [Left, Right, Up, Down],
        ['╩'] = [Left, Right, Up],
        ['═'] = [Left, Right],
        ['╣'] = [Left, Up, Down]
    };
    private static readonly Dictionary<(int dx, int dy), List<char>> s_charsByMove = [];

    static Day18() {
        foreach (var (ch, moves) in s_movesByChar) {
            foreach (var move in moves) {
                if (!s_charsByMove.TryGetValue(move, out var chars)) {
                    s_charsByMove[move] = [ch];
                } else {
                    chars.Add(ch);
                }
            }
        }
    }

    public override object? Part1(PuzzleInput input) {
        var grid = GridFactory.CreateCharGrid(input.AsStringRange());
        Pos pos = (0, 0);
        Pos endPos = (grid.Width - 1, grid.Height - 1);

        var dist = Dijkstra.CalcMinimalDistance(pos, endPos, GetNextMoves, 0);
        return dist;

        IEnumerable<(Pos pos, int dist)> GetNextMoves(Pos pos) {
            var ch = grid[pos];
            foreach (var (dx, dy) in s_movesByChar[ch]) {
                Pos n = (pos.x + dx, pos.y + dy);
                if ((uint)n.x < (uint)grid.Width && (uint)n.y < (uint)grid.Height && s_charsByMove[(-dx, -dy)].Contains(grid[n])) {
                    yield return (n, 1);
                }
            }
        }
    }

    private class GridPermutation {
        private Grid<char> _grid;
        private int _shiftIndex;
        private bool _shiftRow;

        public GridPermutation(Grid<char> grid) {
            _grid = grid;
            _shiftIndex = -1;
            _shiftRow = false;
        }

        public Grid<char> Grid => _grid;

        public void CreateNextPermutation() {
            _grid = _grid.Clone();
            _shiftIndex = (_shiftIndex + 1) % _grid.Width;
            _shiftRow = !_shiftRow;
            if (_shiftRow) {
                var ch = _grid[_grid.Width - 1, _shiftIndex];
                for (var i = _grid.Width - 1; i >= 1; i -= 1) {
                    _grid[i, _shiftIndex] = _grid[i - 1, _shiftIndex];
                }
                _grid[0, _shiftIndex] = ch;
            } else {
                var ch = _grid[_shiftIndex, _grid.Height - 1];
                for (var i = _grid.Height - 1; i >= 1; i -= 1) {
                    _grid[_shiftIndex, i] = _grid[_shiftIndex, i - 1];
                }
                _grid[_shiftIndex, 0] = ch;
            }
        }

        public Pos GetLocalPos(Pos pos) {
            if (_shiftRow) {
                if (pos.y == _shiftIndex)
                    return new((pos.x + 1) % _grid.Width, pos.y);
            } else {
                if (pos.x == _shiftIndex)
                    return new(pos.x, (pos.y + 1) % _grid.Height);
            }
            return pos;
        }
    }

    public override object? Part2(PuzzleInput input) {
        var grid = GridFactory.CreateCharGrid(input.AsStringRange());

        var gridPermutation = new GridPermutation(grid);
        Pos pos = (0, 0);
        Pos endPos = (grid.Width - 1, grid.Height - 1);

        var dist = CalcMinimalDistance(pos, endPos);
        return dist;

        int CalcMinimalDistance(Pos source, Pos end) {
            HashSet<(Pos, int)> visited = [];
            PriorityQueue<Pos, int> toDo = new();

            var pathDistance = 0;
            toDo.Enqueue(source, 0);
            var lastDistance = 0;
            while (toDo.TryDequeue(out var item, out var distance)) {
                if (!visited.Add((item, distance)))
                    continue;
                if (distance != lastDistance) {
                    lastDistance = distance;
                    gridPermutation.CreateNextPermutation();
                }
                item = gridPermutation.GetLocalPos(item);
                if (end == item) {
                    pathDistance = distance;
                    break;
                }
                foreach (var (successor, delta) in GetNextMoves(item, distance)) {
                    toDo.Enqueue(successor, distance + delta);
                }
            }
            return pathDistance;
        }

        IEnumerable<(Pos pos, int dist)> GetNextMoves(Pos pos, int dist) {
            var grid = gridPermutation.Grid;
            var ch = grid[pos];
            foreach (var (dx, dy) in s_movesByChar[ch]) {
                Pos n = (pos.x + dx, pos.y + dy);
                if ((uint)n.x < (uint)grid.Width && (uint)n.y < (uint)grid.Height && s_charsByMove[(-dx, -dy)].Contains(grid[n])) {
                    yield return (n, 1);
                }
            }
        }
    }
}
