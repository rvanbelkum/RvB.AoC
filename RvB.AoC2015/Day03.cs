namespace RvB.AoC2015;

using Location = (int X, int Y);

public class Day03 : AoCDay {
    private static readonly Dictionary<char, (int, int)> s_moves = new() {
        ['>'] = (1, 0),
        ['<'] = (-1, 0),
        ['^'] = (0, -1),
        ['v'] = (0, 1),
    };

    public override object? Part1(PuzzleInput input) {
        Location location = (0, 0);
        HashSet<Location> visited = [location];
        foreach (var dir in input) {
            location = location.Move(s_moves[dir]);
            visited.Add(location);
        }
        return visited.Count;
    }

    public override object? Part2(PuzzleInput input) {
        Location[] locations = [(0, 0), (0, 0)];
        var locationIndex = 0;
        HashSet<Location> visited = [(0, 0)];
        foreach (var dir in input) {
            locations[locationIndex] = locations[locationIndex].Move(s_moves[dir]);
            visited.Add(locations[locationIndex]);
            locationIndex = 1 - locationIndex;
        }
        return visited.Count;
    }
}
