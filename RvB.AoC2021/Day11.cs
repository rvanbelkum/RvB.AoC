namespace RvB.AoC2021;

public class Day11 : AoCDay {
    static void PrintGrid(int[][] grid) {
        for (var row = 0; row < grid.Length; ++row) {
            for (var col = 0; col < grid[row].Length; ++col) {
                Console.Write(grid[row][col]);
            }
            Console.WriteLine();
        }
        Console.WriteLine();
    }

    public override object Part1(PuzzleInput input) {
        long result = 0;

        var grid = input.Text.Split(["\r\n", "\n"], StringSplitOptions.None).Select(l => l.ToCharArray().Select(c => c - '0').ToArray()).ToArray();
        for (var step = 0; step < 100; ++step) {
            var toFlash = new Queue<(int, int)>();
            for (var row = 0; row < grid.Length; ++row) {
                for (var col = 0; col < grid[row].Length; ++col) {
                    grid[row][col] += 1;
                    if (grid[row][col] > 9) {
                        toFlash.Enqueue((row, col));
                    }
                }
            }
            var flashed = new List<(int, int)>();
            while (toFlash.Count > 0) {
                (int row, int col) = toFlash.Dequeue();
                if (flashed.Contains((row, col)))
                    continue;
                flashed.Add((row, col));
                for (var dr = -1; dr <= 1; ++dr) {
                    for (var dc = -1; dc <= 1; ++dc) {
                        if (dr != 0 || dc != 0) {
                            if (row + dr >= 0 && row + dr < grid.Length && col + dc >= 0 && col + dc < grid[row + dr].Length) {
                                grid[row + dr][col + dc] += 1;
                                if (grid[row + dr][col + dc] > 9) {
                                    toFlash.Enqueue((row + dr, col + dc));
                                }
                            }
                        }
                    }
                }
            }
            foreach ((int row, int col) in flashed) {
                grid[row][col] = 0;
            }
            //PrintGrid(grid);
            result += flashed.Count;
        }
        return result;
    }

    public override object Part2(PuzzleInput input) {
        long result = 0;

        var grid = input.Text.Split(["\r\n", "\n"], StringSplitOptions.None).Select(l => l.ToCharArray().Select(c => c - '0').ToArray()).ToArray();
        for (var step = 0; ; ++step) {
            var toFlash = new Queue<(int, int)>();
            for (var row = 0; row < grid.Length; ++row) {
                for (var col = 0; col < grid[row].Length; ++col) {
                    grid[row][col] += 1;
                    if (grid[row][col] > 9) {
                        toFlash.Enqueue((row, col));
                    }
                }
            }
            var flashed = new List<(int, int)>();
            while (toFlash.Count > 0) {
                (int row, int col) = toFlash.Dequeue();
                if (flashed.Contains((row, col)))
                    continue;
                flashed.Add((row, col));
                for (var dr = -1; dr <= 1; ++dr) {
                    for (var dc = -1; dc <= 1; ++dc) {
                        if (dr != 0 || dc != 0) {
                            if (row + dr >= 0 && row + dr < grid.Length && col + dc >= 0 && col + dc < grid[row + dr].Length) {
                                grid[row + dr][col + dc] += 1;
                                if (grid[row + dr][col + dc] > 9) {
                                    toFlash.Enqueue((row + dr, col + dc));
                                }
                            }
                        }
                    }
                }
            }
            if (flashed.Count == 100) {
                result = step + 1;
                break;
            }
            foreach ((int row, int col) in flashed) {
                grid[row][col] = 0;
            }
            //PrintGrid(grid);
            result += flashed.Count;
        }
        return result;
    }
}
