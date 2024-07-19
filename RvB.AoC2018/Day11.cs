namespace RvB.AoC2018;

class Day11 : AoCDay {
    const int GRIDSERIAL = 3031;

    private static int PowerLevel(int x, int y) {
        int power = ((x + 10) * y + GRIDSERIAL) * (x + 10);
        power %= 1000;
        power /= 100;
        return power - 5;
    }

    public override object Part1(PuzzleInput input) {

        int maxPL = int.MinValue;
        int maxX = int.MinValue, maxY = int.MinValue;
        for (int y = 1; y <= 300 - 3; ++y) {
            for (int x = 1; x <= 300 - 3; ++x) {
                int pl = 0;
                for (int dy = 0; dy < 3; dy++) {
                    for (int dx = 0; dx < 3; dx++) {
                        pl += PowerLevel(x + dx, y + dy);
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

    public override object Part2(PuzzleInput input) {
        int maxPL = int.MinValue;
        int maxX = int.MinValue, maxY = int.MinValue, maxSize = int.MinValue;

        int[,] grid = new int[300, 300];
        for (int y = 1; y <= 300; ++y) {
            for (int x = 1; x <= 300; ++x) {
                grid[x - 1, y - 1] = PowerLevel(x, y);
            }
        }

        for (int size = 1; size <= 300; ++size) {
            //Console.WriteLine($"Evaluating size {size}");
            for (int y = 1; y <= 300 - size; ++y) {
                for (int x = 1; x <= 300 - size; ++x) {
                    int pl = 0;
                    for (int dy = 0; dy < size; dy++) {
                        for (int dx = 0; dx < size; dx++) {
                            pl += grid[x + dx - 1, y + dy - 1]; // PowerLevel(x + dx, y + dy);
                        }
                    }
                    if (pl > maxPL) {
                        maxPL = pl;
                        maxX = x;
                        maxY = y;
                        maxSize = size;
                    }
                }
            }
        }
        return $"{maxX},{maxY},{maxSize}";
    }
}
