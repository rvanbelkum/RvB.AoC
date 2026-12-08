namespace RvB.AoC2026;

public class Day02 : AoCDay {
    private const string Waypoints = "roygbv";
    private const string Waypoints2 = Waypoints + Waypoints;

    public override object? Part1(PuzzleInput input) {
        var waypoints = Waypoints2.AsSpan();

        var index = 0;
        var dist = 0;
        foreach (var n in input.AsStringRange()) {
            var index1 = index + 1 + waypoints.Slice(index + 1).IndexOf(n);
            dist += index1 - index;
            index = index1 % (waypoints.Length / 2);
        }
        return dist;
    }

    public override object? Part2(PuzzleInput input) {
        var ordered = input.AsStringRange().GroupBy(c => c).OrderBy(g => "rvbgyo".IndexOf(g.Key)).Select(g => (g.Key, g.Count())).ToArray();

        var curr = 'r';
        var dist = 0;
        for (var idx = 0; idx < ordered.Length; idx += 1) {
            var next = ordered[idx].Key;
            var d1 = Waypoints.IndexOf(curr);
            var d2 = 1 + Waypoints2.AsSpan(d1 + 1).IndexOf(next);
            dist += d2 + (ordered[idx].Item2 - 1) * 6;
            curr = next;
        }
        return dist;
    }
}
