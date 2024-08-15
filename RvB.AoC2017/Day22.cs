namespace RvB.AoC2017;

using Pos = (int X, int Y);

public class Day22 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var grid = GridFactory.CreateSparseGrid(input.Text, c => c == '#');
        Pos pos = (grid.Width / 2, grid.Height / 2);
        Pos dir = (0, -1);

        var infected = 0;
        for (int i = 0; i < 10_000; i += 1) {
            if (grid[pos]) {
                dir = (-dir.Y, dir.X);
                grid[pos] = false;
            } else {
                dir = (dir.Y, -dir.X);
                grid[pos] = true;
                infected += 1;
            }
            pos = (pos.X + dir.X, pos.Y + dir.Y);
        }
        return infected;
    }

    enum State {
        Clean,
        Weakened,
        Infected,
        Flagged
    }

    public override object? Part2(PuzzleInput input) {
        var grid = GridFactory.CreateSparseGrid(input.Text, c => c == '#' ? State.Infected : State.Clean);
        var (x, y) = (grid.Width / 2, grid.Height / 2);
        Pos dir = (0, -1);

        var infected = 0;
        for (int i = 0; i < 10_000_000; i += 1) {
            switch (grid[x, y]) {
                case State.Clean:
                    dir = (dir.Y, -dir.X);
                    grid[x, y] = State.Weakened;
                    break;
                case State.Weakened:
                    grid[x, y] = State.Infected;
                    infected += 1;
                    break;
                case State.Infected:
                    dir = (-dir.Y, dir.X);
                    grid[x, y] = State.Flagged;
                    break;
                case State.Flagged:
                    dir = (-dir.X, -dir.Y);
                    grid[x, y] = State.Clean;
                    break;
            }
            x += dir.X;
            y += dir.Y;
        }
        return infected;
    }
}
