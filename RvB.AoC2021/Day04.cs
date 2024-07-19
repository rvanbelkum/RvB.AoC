namespace RvB.AoC2021;

public class Day04 : AoCDay {
    class Board {
        int[][] _board;
        int[] _rows;
        int[] _cols;
        public Board(string board) {
            var p = board.Split("\n").ToArray();
            _board = new int[p.Length][];
            _rows = Enumerable.Repeat(5, p.Length).ToArray();
            _cols = Enumerable.Repeat(5, p.Length).ToArray();
            int i = 0;
            foreach (var row in p) {
                _board[i] = new int[(1 + row.Length) / 3];
                for (int j = 0; 3 * j < row.Length; j += 1)
                    _board[i][j] = int.Parse(row.Substring(3 * j, 2));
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

        var parts = input.Text.Split(new string[] { "\r\n\r\n", "\n\n" }, StringSplitOptions.None);
        var draw = parts[0].Split(",").Select(n => int.Parse(n));
        var boards = new List<Board>();
        for (int b = 1; b < parts.Length; ++b) {
            boards.Add(new Board(parts[b]));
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

        var parts = input.Text.Split(new string[] { "\r\n\r\n", "\n\n" }, StringSplitOptions.None);
        var draw = parts[0].Split(",").Select(n => int.Parse(n));
        var boards = new List<Board>();
        for (int b = 1; b < parts.Length; ++b) {
            boards.Add(new Board(parts[b]));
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
