namespace RvB.AoC2015;

using Location = (int X, int Y);

public class Day03 : AoCDay {
    private Location Move(Location location, char dir) {
        return dir switch {
            '>' => (location.X + 1, location.Y),
            '<' => (location.X - 1, location.Y),
            '^' => (location.X, location.Y - 1),
            'v' => (location.X, location.Y + 1),
            _ => throw new NotImplementedException(),
        };
    }

    public override object? Part1(PuzzleInput input) {
        Location location = (0, 0);
        HashSet<Location> visited = [location];
        foreach (var dir in input.AsSpan()) {
            location = Move(location, dir);
            visited.Add(location);
        }
        return visited.Count;
    }

    public override object? Part2(PuzzleInput input) {
        Location[] locations = [(0, 0), (0, 0)];
        var locationIndex = 0;
        HashSet<Location> visited = [(0, 0)];
        foreach (var dir in input.AsSpan()) {
            locations[locationIndex] = Move(locations[locationIndex], dir);
            visited.Add(locations[locationIndex]);
            locationIndex = 1 - locationIndex;
        }
        return visited.Count;
    }
}
