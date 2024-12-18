namespace RvB.AoC2020;

class Day03 : AoCDay {
    public override object Part1(PuzzleInput input) {
        List<List<bool>> map = new List<List<bool>>();
        foreach (var line in input.GetLinesAsSpans()){
            List<bool> row = new List<bool>();
            map.Add(row);
            foreach (var c in line) {
                row.Add(c == '#');
            }
        }
        int dx = 3;
        int dy = 1;
        int x = 0, y = 0;
        int trees = 0;
        while (y < map.Count) {
            if (map[y][x % map[y].Count])
                ++trees;
            x += dx;
            y += dy;
        }
        return trees;
    }

    public override object Part2(PuzzleInput input) {
        List<List<bool>> map = new List<List<bool>>();
        foreach (var line in input.GetLinesAsSpans()) {
            List<bool> row = new List<bool>();
            map.Add(row);
            foreach (var c in line) {
                row.Add(c == '#');
            }
        }
        var slopes = new[] { (1, 1), (3, 1), (5, 1), (7, 1), (1, 2) };
        long prod = 1;
        foreach ((var dx, var dy) in slopes) {
            int x = 0, y = 0;
            int trees = 0;
            while (y < map.Count) {
                if (map[y][x % map[y].Count])
                    ++trees;
                x += dx;
                y += dy;
            }
            //Console.WriteLine($"Trees encountered: {trees}");
            prod *= trees;
        }
        return prod;
    }
}
