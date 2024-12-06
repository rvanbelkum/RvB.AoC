using System.Text;

namespace RvB.AoC2024;

using Pos = (int Col, int Row);

public partial class Day04 : AoCDay {
    private record struct Xmas(Pos X, Pos M, Pos A, Pos S);

    private static IEnumerable<Xmas> FindXmas(Grid<char> grid, Pos pos, Pos dir) {
        var next = pos;
        StringBuilder b = new();
        do {
            b.Append(grid[next]);
            next = (next.Col + dir.Col, next.Row + dir.Row);
        } while (next.Col >= 0 && next.Col < grid.Width && next.Row >= 0 && next.Row < grid.Height);
        var text = b.ToString();
        var startAt = 0;
        while (startAt <= text.Length - 4) {
            var index = text.IndexOf("XMAS", startAt);
            if (index == -1) {
                break;
            }
            Pos findPos = (pos.Col + dir.Col * index, pos.Row + dir.Row * index);
            Pos x = findPos;
            Pos m = (findPos.Col + dir.Col, findPos.Row + dir.Row);
            Pos a = (findPos.Col + 2 * dir.Col, findPos.Row + 2 * dir.Row);
            Pos s = (findPos.Col + 3 * dir.Col, findPos.Row + 3 * dir.Row);
            yield return new(x, m, a, s);
            startAt = index + 1;
        }
    }

    public override object? Part1(PuzzleInput input) {
        var grid = GridFactory.CreateCharGrid(input.AsSpan());
        var words = new HashSet<Xmas>();
        foreach (var item in grid.Where(c => c.Value == 'X')) {
            foreach (var dir in Neighbors.AllNeighbors) {
                foreach (var xmas in FindXmas(grid, item.Pos, dir)) {
                    words.Add(xmas);
                }
            }
        }
        return words.Count;
    }

    private static IEnumerable<Pos> FindXMas(Grid<char> grid, Pos pos, Pos dir) {
        var next = pos;
        StringBuilder b = new();
        do {
            b.Append(grid[next]);
            next = (next.Col + dir.Col, next.Row + dir.Row);
        } while (next.Col >= 0 && next.Col < grid.Width && next.Row >= 0 && next.Row < grid.Height);
        var text = b.ToString();
        var startAt = 0;
        while (startAt <= text.Length - 3) {
            var index = text.IndexOf("MAS", startAt);
            if (index == -1) {
                break;
            }
            Pos findPos = (pos.Col + dir.Col * index, pos.Row + dir.Row * index);
            Pos a = (findPos.Col + dir.Col, findPos.Row + dir.Row);
            Pos crossPos1 = (a.Col + dir.Col, a.Row - dir.Row);
            Pos crossPos2 = (a.Col - dir.Col, a.Row + dir.Row);
            if ((grid[crossPos1] == 'M' && grid[crossPos2] == 'S') || (grid[crossPos2] == 'M' && grid[crossPos1] == 'S')) {
                yield return a;
            }
            startAt = index + 1;
        }
    }

    public override object? Part2(PuzzleInput input) {
        var grid = GridFactory.CreateCharGrid(input.AsSpan());
        var words = new HashSet<Pos>();
        foreach (var item in grid.Where(c => c.Value == 'M')) {
            foreach (var dir in Neighbors.DiagonalNeighbors) {
                foreach (var xmas in FindXMas(grid, item.Pos, dir)) {
                    words.Add(xmas);
                }
            }
        }
        return words.Count;
    }
}
