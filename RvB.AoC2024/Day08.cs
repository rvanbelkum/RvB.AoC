namespace RvB.AoC2024;

public class Day08 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var grid = GridFactory.CreateCharGrid(input.AsStringRange() );
        var frequencies = grid.Where(c => c.Value != '.').Select(c => c.Value).Distinct();
        var antinodes = new HashSet<GridPos>();
        foreach (var frequency in frequencies) {
            var locations = grid.Where(c => c.Value == frequency).Select(c => c.Pos).ToArray();
            for (var i = 0; i < locations.Length; i++) {
                for (var j = i + 1; j < locations.Length; j++) {
                    GridPos diff = (locations[i].Col - locations[j].Col, locations[i].Row - locations[j].Row);
                    GridPos antinode1 = (locations[i].Col + diff.Col, locations[i].Row + diff.Row);
                    if (grid.InBounds(antinode1)) {
                        antinodes.Add(antinode1);
                    }
                    GridPos antinode2 = (locations[j].Col - diff.Col, locations[j].Row - diff.Row);
                    if (grid.InBounds(antinode2)) {
                        antinodes.Add(antinode2);
                    }
                }
            }
        }
        return antinodes.Count;
    }

    public override object? Part2(PuzzleInput input) {
        var grid = GridFactory.CreateCharGrid(input.AsStringRange());
        var frequencies = grid.Where(c => c.Value != '.').Select(c => c.Value).Distinct();
        var antinodes = new HashSet<GridPos>();
        foreach (var frequency in frequencies) {
            var locations = grid.Where(c => c.Value == frequency).Select(c => c.Pos).ToArray();
            if (locations.Length < 2)
                continue;
            for (var i = 0; i < locations.Length; i++) {
                antinodes.Add(locations[i]);
                for (var j = i + 1; j < locations.Length; j++) {
                    GridPos diff = (locations[i].Col - locations[j].Col, locations[i].Row - locations[j].Row);
                    GridPos antinode1 = (locations[i].Col + diff.Col, locations[i].Row + diff.Row);
                    while (grid.InBounds(antinode1)) {
                        antinodes.Add(antinode1);
                        antinode1 = (antinode1.Col + diff.Col, antinode1.Row + diff.Row);
                    }
                    GridPos antinode2 = (locations[j].Col - diff.Col, locations[j].Row - diff.Row);
                    while (grid.InBounds(antinode2)) {
                        antinodes.Add(antinode2);
                        antinode2 = (antinode2.Col - diff.Col, antinode2.Row - diff.Row);
                    }
                }
            }
        }
        return antinodes.Count;
    }
}
