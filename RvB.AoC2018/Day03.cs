using System.Drawing;
using System.Text.RegularExpressions;

namespace RvB.AoC2018;

partial class Day03 : AoCDay {
    public override object Part1(PuzzleInput input) {
        var re = ClaimRE();
        var intersections = new Dictionary<string, int>();
        var claims = new Dictionary<int, Rectangle>();
        foreach (var claimString in input.GetLines()) {
            var match = re.Match(claimString.ToString());
            int claimId = int.Parse(match.Groups[1].Value);
            var rect = new Rectangle(
                int.Parse(match.Groups[2].Value),
                int.Parse(match.Groups[3].Value),
                int.Parse(match.Groups[4].Value),
                int.Parse(match.Groups[5].Value));

            foreach (var claim in claims.Values) {
                if (rect.IntersectsWith(claim)) {
                    var intersect = Rectangle.Intersect(rect, claim);
                    for (int y = 0; y < intersect.Height; y++) {
                        for (int x = 0; x < intersect.Width; x++) {
                            string key = $"{intersect.Y + y}#{intersect.X + x}";
                            if (!intersections.ContainsKey(key))
                                intersections.Add(key, 1);
                        }
                    }
                }
            }
            claims.Add(claimId, rect);
        }
        return intersections.Count;
    }

    public override object Part2(PuzzleInput input) {
        var re = ClaimRE();
        var claims = new Dictionary<int, Rectangle>();
        foreach (var claimString in input.GetLines()) {
            var match = re.Match(claimString.ToString());
            int claimId = int.Parse(match.Groups[1].Value);
            var rect = new Rectangle(
                int.Parse(match.Groups[2].Value),
                int.Parse(match.Groups[3].Value),
                int.Parse(match.Groups[4].Value),
                int.Parse(match.Groups[5].Value));
            claims.Add(claimId, rect);
        }
        var result = 0;
        foreach (int claimId in claims.Keys) {
            bool hasIntersections = false;
            foreach (int claimId1 in claims.Keys) {
                if (claimId1 != claimId) {
                    if (claims[claimId].IntersectsWith(claims[claimId1])) {
                        hasIntersections = true;
                        break;
                    }
                }
            }
            if (!hasIntersections) {
                result = claimId;
                break;
                //Console.WriteLine($"claimId: {claimId}");
            }
        }
        return result;
    }

    [GeneratedRegex(@"^#(\d+) @ (\d+),(\d+): (\d+)x(\d+)$")]
    private static partial Regex ClaimRE();
}
