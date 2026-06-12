namespace RvB.Infi2025;

public class Day25 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        return ShineALight(input, 256);
    }

    public override object? Part2(PuzzleInput input) {
        return ShineALight(input, 256, [
            [HexagonRectGrid.Direction.SouthEast, HexagonRectGrid.Direction.SouthWest],
            [HexagonRectGrid.Direction.NorthWest, HexagonRectGrid.Direction.SouthWest],
            [HexagonRectGrid.Direction.NorthWest, HexagonRectGrid.Direction.NorthEast],
            [HexagonRectGrid.Direction.NorthEast, HexagonRectGrid.Direction.SouthEast]
        ]);
    }

    private static int ShineALight(PuzzleInput input, int count, HexagonRectGrid.Direction[][]? casts = null) {
        var lines = input.GetLines();
        var width = (lines.First().Length - 1) / 3;
        var height = lines.Count() - 2;

        var hexagon = new HexagonRectGrid<int>(width, height, -1) { };
        var row = 0;
        foreach (var line in input.GetLines().Skip(1).SkipLast(1)) {
            foreach (var (x, size) in line.Index().Where(p => char.IsDigit(p.Item))) {
                hexagon[new((x - 1) / 3, row)] = size - '0';
            }
            row += 1;
        }

        var cut = 0;
        var newHexagon = hexagon.Clone();

        var growers = new HashSet<HexagonRectGrid.Id>();
        Action<HexagonRectGrid.Direction[]>[] lightings = [LightFromNorth, LightFromEast, LightFromSouth, LightFromWest];
        for (var i = 0; i < count; i += 1) {
            lightings[i % 4](casts?[i % 4] ?? []);

            cut += UpdateGrowers();
            growers.Clear();
        }
        return cut;

        void LightFromNorth(HexagonRectGrid.Direction[] casts)
            => hexagon.TraverseByColumn().ForEach(col => CollectGrowers(col, casts));

        void LightFromEast(HexagonRectGrid.Direction[] casts)
            => hexagon.TraverseByRow().ForEach(row => CollectGrowers(row.Reverse(), casts));

        void LightFromSouth(HexagonRectGrid.Direction[] casts)
            => hexagon.TraverseByColumn().ForEach(col => CollectGrowers(col.Reverse(), casts));

        void LightFromWest(HexagonRectGrid.Direction[] casts)
            => hexagon.TraverseByRow().ForEach(row => CollectGrowers(row, casts));

        void CollectGrowers(IEnumerable<Cell<int>> cells, HexagonRectGrid.Direction[] directions, int maxSize = 4) {
            var minSize = 0;
            foreach (var cell in cells) {
                if (cell.Value == -1) {
                    if (minSize == 0 && cell.GetNeighbors().Count(n => n.Value >= 2) >= 2) {
                        growers.Add(cell.Id);
                    }
                } else if (minSize == 0 || cell.Value > minSize) {
                    if (cell.Value > 0) {
                        foreach (var direction in directions) {
                            CollectGrowers(cell.WalkNeighbors(direction), [], cell.Value);
                        }
                    }
                    growers.Add(cell.Id);
                    minSize = cell.Value;
                    if (minSize >= maxSize)
                        break;
                }
            }
        }

        int UpdateGrowers() {
            var cut = 0;
            foreach (var grower in growers) {
                ref var size = ref hexagon[grower];
                if (size == 4) {
                    size = -1;
                    cut += 1;
                } else {
                    size += 1;
                }
            }
            return cut;
        }
    }
}
