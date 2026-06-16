namespace RvB.AoC2017;

public class Day22 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var grid = GridFactory.CreateSparseGrid(input.AsStringRange(), c => c == '#');
        GridPos pos = (grid.Width / 2, grid.Height / 2);
        GridPos dir = (0, -1);

        var infected = 0;
        for (int i = 0; i < 10_000; i += 1) {
            if (grid[pos]) {
                dir = dir.TurnRight();
                grid[pos] = false;
            } else {
                dir = dir.TurnLeft();
                grid[pos] = true;
                infected += 1;
            }
            pos = pos.Move(dir);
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
        var grid = GridFactory.CreateSparseGrid(input.AsStringRange(), c => c == '#' ? State.Infected : State.Clean);
        GridPos pos = (grid.Width / 2, grid.Height / 2);
        GridPos dir = (0, -1);

        var infected = 0;
        for (int i = 0; i < 10_000_000; i += 1) {
            switch (grid[pos]) {
                case State.Clean:
                    dir = dir.TurnLeft();
                    grid[pos] = State.Weakened;
                    break;
                case State.Weakened:
                    grid[pos] = State.Infected;
                    infected += 1;
                    break;
                case State.Infected:
                    dir = dir.TurnRight();
                    grid[pos] = State.Flagged;
                    break;
                case State.Flagged:
                    dir = dir.TurnBack();
                    grid[pos] = State.Clean;
                    break;
            }
            pos = pos.Move(dir);
        }
        return infected;
    }
}
