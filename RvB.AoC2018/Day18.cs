using System.Text;

namespace RvB.AoC2018;

class Day18 : AoCDay {
    public override object Part1(PuzzleInput input) {
        var grid = GridFactory.CreateCharGrid(input.AsStringRange());
        for (int s = 0; s < 10; ++s) {
            var newGrid = grid.Clone();
            foreach (var (value, pos) in grid) {
                int openGround = 0, lumberyards = 0, trees = 0;
                foreach (var neighbor in grid.GetAllNeighbors(pos)) {
                    switch (grid[neighbor]) {
                        case '.': { openGround++; break; }
                        case '#': { lumberyards++; break; }
                        case '|': { trees++; break; }
                    }
                }
                switch (value) {
                    case '.':
                        if (trees >= 3) {
                            newGrid[pos] = '|';
                        }
                        break;
                    case '|':
                        if (lumberyards >= 3) {
                            newGrid[pos] = '#';
                        }
                        break;
                    case '#':
                        if (lumberyards == 0 || trees == 0) {
                            newGrid[pos] = '.';
                        }
                        break;
                }
            }
            grid = newGrid;
        }
        int newLumberyards = 0;
        int newTrees = 0;
        foreach (var (value, pos) in grid) {
            if (grid[pos] == '#') {
                newLumberyards += 1;
            } else if (grid[pos] == '|') {
                newTrees += 1;
            }
        }
        return newTrees * newLumberyards;
    }

    public override object Part2(PuzzleInput input) {
        var grid = GridFactory.CreateCharGrid(input.AsStringRange());

        Dictionary<string, (int Step, int Result)> cache = [];
        int result = 0;
        for (int s = 0; s < 1_000_000_000; ++s) {
            StringBuilder idBuilder = new();
            var newGrid = grid.Clone();
            int openGroundTotal = 0, lumberyardsTotal = 0, treesTotal = 0;
            foreach (var (value, pos) in grid) {
                int openGround = 0, lumberyards = 0, trees = 0;
                foreach (var neighbor in grid.GetAllNeighbors(pos)) {
                    switch (grid[neighbor]) {
                        case '.': { openGround++; break; }
                        case '#': { lumberyards++; break; }
                        case '|': { trees++; break; }
                    }
                }
                switch (grid[pos]) {
                    case '.': {
                        if (trees >= 3) {
                            newGrid[pos] = '|';
                            treesTotal++;
                        } else
                            openGroundTotal++;
                        break;
                    }
                    case '|': {
                        if (lumberyards >= 3) {
                            newGrid[pos] = '#';
                            lumberyardsTotal++;
                        } else
                            treesTotal++;
                        break;
                    }
                    case '#': {
                        if (lumberyards == 0 || trees == 0) {
                            newGrid[pos] = '.';
                            openGroundTotal++;
                        } else
                            lumberyardsTotal++;
                        break;
                    }
                }
                idBuilder.Append(grid[pos]);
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
