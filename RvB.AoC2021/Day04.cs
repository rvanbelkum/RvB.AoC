namespace RvB.AoC2021;

public class Day04 : AoCDay {
    private class Board {
        private int[][] _board;
        private int[] _rows;
        private int[] _cols;

        public Board(PuzzleSection board) {
            var p = board.GetLines().ToArray();
            _board = new int[p.Length][];
            _rows = Enumerable.Repeat(5, p.Length).ToArray();
            _cols = Enumerable.Repeat(5, p.Length).ToArray();
            int i = 0;
            foreach (var row in p) {
                _board[i] = new int[(1 + row.Length) / 3];
                for (int j = 0; 3 * j < row.Length; j += 1)
                    _board[i][j] = int.Parse(row.Slice(3 * j, 2));
                ++i;
            }
        }

        public bool Bingo(int n) {
            for (int i = 0; i < _board.Length; ++i) {
                for (int j = 0; j < _board[i].Length; ++j)
                    if (_board[i][j] == n) {
                        _board[i][j] = -1;
                        if (--_rows[i] <= 0)
                            return true;
                        if (--_cols[j] <= 0)
                            return true;
                    }
            }
            return false;
        }

        public int Sum() {
            int sum = 0;
            for (int i = 0; i < _board.Length; ++i) {
                for (int j = 0; j < _board[i].Length; ++j)
                    if (_board[i][j] != -1) {
                        sum += _board[i][j];
                    }
            }
            return sum;
        }
    }

    public override object Part1(PuzzleInput input) {
        long result = 0;

        var sections = input.AsSections();
        sections.TryTake(out var section1);
        var draw = section1.AsStringRange().Split(",").Select(n => int.Parse(n));
        var boards = new List<Board>();
        while (sections.TryTake(out var section)) {
            boards.Add(new Board(section));
        }
        foreach (var d in draw) {
            foreach (var b in boards) {
                if (b.Bingo(d)) {
                    return d * b.Sum();
                }
            }
        }
        return result;
    }
    public override object Part2(PuzzleInput input) {
        long result = 0;

        var sections = input.AsSections();
        sections.TryTake(out var section1);
        var draw = section1.AsStringRange().Split(",").Select(n => int.Parse(n));
        var boards = new List<Board>();
        while (sections.TryTake(out var section)) {
            boards.Add(new Board(section));
        }
        foreach (var d in draw) {
            foreach (var b in boards.ToArray()) {
                if (b.Bingo(d)) {
                    boards.Remove(b);
                    if (boards.Count == 0) {
                        return d * b.Sum();
                    }
                }
            }
        }
        return result;
    }
}
