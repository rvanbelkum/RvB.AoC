using System.Text;

namespace RvB.AoC2018;

class Day18 : AoCDay {
    void DisplayGrid(char[,] grid, int width, int height) {
        int openGround = 0, lumberyards = 0, trees = 0;
        for (int y = 0; y < height; ++y) {
            for (int x = 0; x < width; ++x) {
                switch (grid[x, y]) {
                    case '.': { openGround++; break; }
                    case '#': { lumberyards++; break; }
                    case '|': { trees++; break; }
                }
                Console.Write(grid[x, y]);
            }
            Console.WriteLine();
        }
        Console.WriteLine($"Score: {trees * lumberyards}");
    }

    public override object Part1(PuzzleInput input) {
        string[] items = input.AsLineArray;
        int width = items[0].Length;
        int height = items.Length;
        char[,] grid = new char[width, height];
        for (int y = 0; y < height; ++y) {
            for (int x = 0; x < width; ++x) {
                grid[x, y] = items[y][x];
            }
        }
        for (int s = 0; s < 10; ++s) {
            char[,] newGrid = (char[,])grid.Clone();
            for (int y = 0; y < height; ++y) {
                for (int x = 0; x < width; ++x) {
                    int openGround = 0, lumberyards = 0, trees = 0;
                    for (int dy = -1; dy <= 1; dy++) {
                        for (int dx = -1; dx <= 1; dx++) {
                            if ((dy != 0 || dx != 0) && y + dy >= 0 && y + dy < height && x + dx >= 0 && x + dx < width) {
                                switch (grid[x + dx, y + dy]) {
                                    case '.': { openGround++; break; }
                                    case '#': { lumberyards++; break; }
                                    case '|': { trees++; break; }
                                }
                            }
                        }
                    }
                    switch (grid[x, y]) {
                        case '.':
                            if (trees >= 3) {
                                newGrid[x, y] = '|';
                            }
                            break;
                        case '|':
                            if (lumberyards >= 3) {
                                newGrid[x, y] = '#';
                            }
                            break;
                        case '#':
                            if (lumberyards == 0 || trees == 0) {
                                newGrid[x, y] = '.';
                            }
                            break;
                    }
                }
            }
            grid = newGrid;
            //DisplayGrid(grid, width, height); Console.WriteLine();
        }
        int result = 0;
        {
            int newLumberyards = 0;
            int newTrees = 0;
            for (int y = 0; y < height; ++y) {
                for (int x = 0; x < width; ++x) {
                    if (grid[x, y] == '#') {
                        newLumberyards += 1;
                    } else if (grid[x, y] == '|') {
                        newTrees += 1;
                    }
                }
            }
            result = newTrees * newLumberyards;
        }
        return result;
    }

    public override object Part2(PuzzleInput input) {
        string[] items = input.AsLineArray;
        int width = items[0].Length;
        int height = items.Length;
        char[,] grid = new char[width, height];
        for (int y = 0; y < height; ++y) {
            for (int x = 0; x < width; ++x) {
                grid[x, y] = items[y][x];
            }
        }
        
        Dictionary<string, (int Step, int Result)> cache = [];
        int result = 0;
        for (int s = 0; s < 1_000_000_000; ++s) {
            StringBuilder idBuilder = new();
            char[,] newGrid = (char[,])grid.Clone();
            int openGroundTotal = 0, lumberyardsTotal = 0, treesTotal = 0;
            for (int y = 0; y < height; ++y) {
                for (int x = 0; x < width; ++x) {
                    int openGround = 0, lumberyards = 0, trees = 0;
                    for (int dy = -1; dy <= 1; dy++) {
                        for (int dx = -1; dx <= 1; dx++) {
                            if ((dy != 0 || dx != 0) && y + dy >= 0 && y + dy < height && x + dx >= 0 && x + dx < width) {
                                switch (grid[x + dx, y + dy]) {
                                    case '.': { openGround++; break; }
                                    case '#': { lumberyards++; break; }
                                    case '|': { trees++; break; }
                                }
                            }
                        }
                    }
                    switch (grid[x, y]) {
                        case '.': {
                            if (trees >= 3) {
                                newGrid[x, y] = '|';
                                treesTotal++;
                            } else
                                openGroundTotal++;
                            break;
                        }
                        case '|': {
                            if (lumberyards >= 3) {
                                newGrid[x, y] = '#';
                                lumberyardsTotal++;
                            } else
                                treesTotal++;
                            break;
                        }
                        case '#': {
                            if (lumberyards == 0 || trees == 0) {
                                newGrid[x, y] = '.';
                                openGroundTotal++;
                            } else
                                lumberyardsTotal++;
                            break;
                        }
                    }
                    idBuilder.Append(grid[x, y]);
                }
            }
            grid = newGrid;
            var id = idBuilder.ToString();
            if (cache.TryGetValue(id, out var prev)) {
                // A pattern will emerge. In my case, with a cyclicity of 28
                var (prevStep, _) = prev;
                var cycleLength = s - prevStep;
                var answerStep = prevStep + (1_000_000_000 - prevStep) % 28 - 1;
                result = cache.Values.Where(v => v.Step == answerStep).Select(v => v.Result).First();
                break;

            } else {
                cache[id] = (s, treesTotal * lumberyardsTotal);
            }
        }
        return result;
    }
}
