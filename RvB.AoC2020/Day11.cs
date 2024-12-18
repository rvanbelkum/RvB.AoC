namespace RvB.AoC2020;

class Day11 : AoCDay {
    enum State {
        Free,
        Occupied,
        Floor
    }

    void DrawMap(State[,] map) {
        for (var row = 0; row < map.GetLength(0); ++row) {
            for (var col = 0; col < map.GetLength(1); ++col) {
                switch (map[row, col]) {
                    case State.Floor: Console.Write('.'); break;
                    case State.Free: Console.Write('L'); break;
                    case State.Occupied: Console.Write('#'); break;
                }
            }
            Console.WriteLine();
        }
        Console.WriteLine("------");
    }
    
    public override object Part1(PuzzleInput input) {
        string[] lines = input.AsLineArray;
        State[,] map = new State[lines.Length, lines[0].Length];

        int row = 0;
        foreach (var line in lines) {
            int col = 0;
            foreach (var ch in line.ToCharArray()) {
                if (ch == 'L')
                    map[row, col] = State.Free;
                else if (ch == '.')
                    map[row, col] = State.Floor;
                else
                    Debugger.Break();
                ++col;
            }
            ++row;
        }

        bool changed = true;
        while (changed) {
            State[,] newmap = (State[,])map.Clone();
            //DrawMap(map);
            changed = false;
            for (row = 0; row < map.GetLength(0); ++row) {
                for (var col = 0; col < map.GetLength(1); ++col) {
                    if (map[row, col] != State.Floor) {
                        State newState = map[row, col];
                        int occupiedNeighbors = 0;
                        for (int dr = -1; dr <= 1; dr++) {
                            for (var dc = -1; dc <= 1; ++dc) {
                                if (dr == 0 && dc == 0)
                                    continue;
                                if (row + dr >= 0 && row + dr < map.GetLength(0) && col + dc >= 0 && col + dc < map.GetLength(1)) {
                                    if (map[row + dr, col + dc] == State.Occupied)
                                        occupiedNeighbors++;
                                }
                            }
                        }
                        if (map[row, col] == State.Free && occupiedNeighbors == 0) {
                            newmap[row, col] = State.Occupied;
                            changed = true;
                        } else if (map[row, col] == State.Occupied && occupiedNeighbors >= 4) {
                            newmap[row, col] = State.Free;
                            changed = true;
                        }
                    }
                }
            }
            map = newmap;
        }
        int nrOfOccupied = 0;
        for (row = 0; row < map.GetLength(0); ++row) {
            for (var col = 0; col < map.GetLength(1); ++col) {
                if (map[row, col] == State.Occupied)
                    ++nrOfOccupied;
            }
        }
        return nrOfOccupied;
    }

    private bool SeesOccupied(State[,] map, int row, int col, int dr, int dc) {
        while (row + dr >= 0 && row + dr < map.GetLength(0) && col + dc >= 0 && col + dc < map.GetLength(1)) {
            row += dr;
            col += dc;
            if (map[row, col] != State.Floor)
                return map[row, col] == State.Occupied;
        }
        return false;
    }

    public override object Part2(PuzzleInput input) {
        string[] lines = input.AsLineArray;
        State[,] map = new State[lines.Length, lines[0].Length];

        int row = 0;
        foreach (var line in lines) {
            int col = 0;
            foreach (var ch in line.ToCharArray()) {
                if (ch == 'L')
                    map[row, col] = State.Free;
                else if (ch == '.')
                    map[row, col] = State.Floor;
                else
                    Debugger.Break();
                ++col;
            }
            ++row;
        }

        bool changed = true;
        while (changed) {
            State[,] newmap = (State[,])map.Clone();
            //DrawMap(map);
            changed = false;
            for (row = 0; row < map.GetLength(0); ++row) {
                for (var col = 0; col < map.GetLength(1); ++col) {
                    if (map[row, col] != State.Floor) {
                        State newState = map[row, col];
                        int occupiedNeighbors = 0;
                        occupiedNeighbors += (SeesOccupied(map, row, col, -1, 0)) ? 1 : 0;
                        occupiedNeighbors += (SeesOccupied(map, row, col, 1, 0)) ? 1 : 0;
                        occupiedNeighbors += (SeesOccupied(map, row, col, 0, -1)) ? 1 : 0;
                        occupiedNeighbors += (SeesOccupied(map, row, col, 0, 1)) ? 1 : 0;
                        occupiedNeighbors += (SeesOccupied(map, row, col, -1, -1)) ? 1 : 0;
                        occupiedNeighbors += (SeesOccupied(map, row, col, -1, 1)) ? 1 : 0;
                        occupiedNeighbors += (SeesOccupied(map, row, col, 1, -1)) ? 1 : 0;
                        occupiedNeighbors += (SeesOccupied(map, row, col, 1, 1)) ? 1 : 0;

                        if (map[row, col] == State.Free && occupiedNeighbors == 0) {
                            newmap[row, col] = State.Occupied;
                            changed = true;
                        } else if (map[row, col] == State.Occupied && occupiedNeighbors >= 5) {
                            newmap[row, col] = State.Free;
                            changed = true;
                        }
                    }
                }
            }
            map = newmap;
        }
        int nrOfOccupied = 0;
        for (row = 0; row < map.GetLength(0); ++row) {
            for (var col = 0; col < map.GetLength(1); ++col) {
                if (map[row, col] == State.Occupied)
                    ++nrOfOccupied;
            }
        }
        return nrOfOccupied;
    }
}
