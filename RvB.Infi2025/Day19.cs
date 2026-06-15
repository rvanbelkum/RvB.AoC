using System.Text.Json;
using System.Text.Json.Serialization;

namespace RvB.Infi2025;

using Pos = (int x, int y);

public class Day19 : AoCDay {
    public class Route {
#pragma warning disable IDE1006 // Naming Styles
        private class _tmpRoute {
            [JsonPropertyName("flats")]
            public required int[][] Flats { get; set; }
            [JsonPropertyName("sprongen")]
            public required int[][] Jumps { get; set; }
        }
#pragma warning restore IDE1006 // Naming Styles

        private const int X = 0;
        private const int Y = 1;
        
        public required int[] Flats { get; init; }
        public required (int Dx, int Dy)[] Jumps { get; init; }

        public static Route FromPuzzleInput(PuzzleInput input, out int firstX) {
            var tmpRoute = JsonSerializer.Deserialize<_tmpRoute>(input.AsStringRange().ToString())!;
            var max = tmpRoute.Flats.Max(f => f[X]);
            var flats = new int[max + 1];
            firstX = tmpRoute.Flats[0][X];
            foreach (var flat in tmpRoute.Flats) {
                flats[flat[X]] = flat[Y];
            }
            var jumps = tmpRoute.Jumps.Select(j => (j[X], j[Y])).ToArray();
            return new Route() { Flats = flats, Jumps = jumps };
        }
    }

    public override object? Part1(PuzzleInput input) {
        var route = Route.FromPuzzleInput(input, out var x);
        var y = route.Flats[x];
        var nextJump = 1;
        foreach (var jump in route.Jumps) {
            x += jump.Dx + 1;
            y += jump.Dy;
            var flatY = route.Flats[x];
            if (flatY == 0 || y < flatY)
                break;
            y = flatY;
            nextJump += 1;
        }
        return nextJump;
    }

    public override object? Part2(PuzzleInput input) {
        var route = Route.FromPuzzleInput(input, out var x);
        var y = route.Flats[x];
        var endX = route.Flats.Length - 1;

        var dist = Dijkstra.CalcMinimalDistance((x, y), p => p.x == endX, GetNextMoves, 0);
        return dist;

        IEnumerable<(Pos, int dist)> GetNextMoves(Pos pos) {
            for (var dx = 0; dx <= 4; dx += 1) {
                for (var dy = 0; dx + dy <= 4; dy += 1) {
                    var x = pos.x + 1 + dx;
                    var y = pos.y + dy;
                    if (x < route.Flats.Length && route.Flats[x] != 0 && y >= route.Flats[x]) {
                        yield return ((x, route.Flats[x]), dx + dy);
                    }
                }
            }
        }
    }
}
