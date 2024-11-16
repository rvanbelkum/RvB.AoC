namespace RvB.AoC2017;

public class Day06 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var banks = input.Text.AsSpan().SplitSpan("\t").ToNumberArray<int>();
        var cycle = 0;
        HashSet<string> visited = [];
        var id = string.Join(",", banks);
        while (visited.Add(id)) {
            var index = banks.Select((b,i) => new { b,i }).OrderByDescending(b => b.b).ThenBy(b => b.i).Select(b => b.i).First();
            var blocks = banks[index];
            banks[index] = 0;
            while (blocks > 0) {
                index = (index + 1) % banks.Length;
                banks[index] += 1;
                blocks -= 1;
            }
            id = string.Join(",", banks);
            cycle += 1;
        }
        return cycle;
    }

    public override object? Part2(PuzzleInput input) {
        var banks = input.Text.AsSpan().SplitSpan("\t").ToNumberArray<int>();
        var cycle = 0;
        Dictionary<string, int> visited = [];
        var id = string.Join(",", banks);
        while (!visited.ContainsKey(id)) {
            visited[id] = cycle;
            var index = banks.Select((b, i) => new { b, i }).OrderByDescending(b => b.b).ThenBy(b => b.i).Select(b => b.i).First();
            var blocks = banks[index];
            banks[index] = 0;
            while (blocks > 0) {
                index = (index + 1) % banks.Length;
                banks[index] += 1;
                blocks -= 1;
            }
            id = string.Join(",", banks);
            cycle += 1;
        }
        return cycle - visited[id];
    }
}
