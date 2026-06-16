namespace RvB.AoC2018;

class Day11 : AoCDay {
    private static int PowerLevel(int x, int y, int gridSerial) {
        int power = ((x + 10) * y + gridSerial) * (x + 10);
        power = (power / 100) % 10 - 5;
        return power;
    }

    public override object Part1(PuzzleInput input) {
        var gridSerial = int.Parse(input.AsStringRange());
        int maxPL = int.MinValue;
        int maxX = int.MinValue, maxY = int.MinValue;
        for (int y = 1; y <= 300 - 3; ++y) {
            for (int x = 1; x <= 300 - 3; ++x) {
                int pl = 0;
                for (int dy = 0; dy < 3; dy++) {
                    for (int dx = 0; dx < 3; dx++) {
                        pl += PowerLevel(x + dx, y + dy, gridSerial);
                    }
                }
                if (pl > maxPL) {
                    maxPL = pl;
                    maxX = x;
                    maxY = y;
                }
            }
        }
        return $"{maxX},{maxY}";
    }

    static int[,] CreateSumGrid(int[,] grid) {
        int[,] sumGrid = new int[grid.GetLength(0), grid.GetLength(1)];

        for (int y = 0; y < grid.GetLength(1); y++)
            sumGrid[0, y] = grid[0, y];

        // Column wise sum 
        for (int x = 1; x < grid.GetLength(0); x++)
            for (int y = 0; y < grid.GetLength(1); y++)
                sumGrid[x, y] = grid[x, y] + sumGrid[x - 1, y];

        // Do row wise sum 
        for (int x = 0; x < grid.GetLength(0); x++)
            for (int y = 1; y < grid.GetLength(1); y++)
                sumGrid[x, y] += sumGrid[x, y - 1];

        return sumGrid;
    }

    public override object Part2(PuzzleInput input) {
        var gridSerial = int.Parse(input.AsStringRange());
        int maxPowerLevel = int.MinValue;
        int maxX = int.MinValue, maxY = int.MinValue, maxSize = int.MinValue;

        int[,] grid = new int[300, 300];
        for (int y = 0; y < 300; ++y) {
            for (int x = 0; x < 300; ++x) {
                var powerLevel = PowerLevel(x + 1, y + 1, gridSerial);
                grid[x, y] = powerLevel;
                maxPowerLevel = Math.Max(maxPowerLevel, grid[x, y]);
                if (powerLevel > maxPowerLevel) {
                    maxPowerLevel = powerLevel;
                    maxX = x;
                    maxY = y;
                    maxSize = 1;
                }
            }
        }

        // Use https://en.wikipedia.org/wiki/Summed-area_table
        var sumGrid = CreateSumGrid(grid);

        for (int size = 2; size <= 300; ++size) {
            for (int y = 0; y < 300 - size; ++y) {
                for (int x = 0; x < 300 - size; ++x) {

                    var powerLevel = sumGrid[x + size - 1, y + size - 1];
                    if (y > 0)
                        powerLevel -= sumGrid[x + size - 1, y - 1];
                    if (x > 0)
                        powerLevel -= sumGrid[x - 1, y + size - 1];
                    if (x > 0 && y > 0)
                        powerLevel += sumGrid[x - 1, y - 1];

                    if (powerLevel > maxPowerLevel) {
                        maxPowerLevel = powerLevel;
                        maxX = x + 1;
                        maxY = y + 1;
                        maxSize = size;
                    }
                }
            }
        }
        return $"{maxX},{maxY},{maxSize}";
    }
}
