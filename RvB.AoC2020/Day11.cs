namespace RvB.AoC2020;

class Day11 : AoCDay {
    enum State {
        Free,
        Occupied,
        Floor
    }

    public override object Part1(PuzzleInput input) {
        var map = GridFactory.CreateEnumGrid(input.AsStringRange(), c => c == 'L' ? State.Free : State.Floor);

        bool changed = true;
        int occupied = 0;
        var newmap = new Grid<State>(map.Width, map.Height);
        while (changed) {
            changed = false;
            foreach (var (value, pos) in map) {
                if (value == State.Floor) {
                    newmap[pos] = value;
                    continue;
                }
                int occupiedNeighbors = 0;
                foreach (var neighbor in map.GetAllNeighbors(pos)) {
                    if (map[neighbor] == State.Occupied) {
                        occupiedNeighbors++;
                    }
                }
                if (value == State.Free && occupiedNeighbors == 0) {
                    newmap[pos] = State.Occupied;
                    changed = true;
                    occupied += 1;
                } else if (value == State.Occupied && occupiedNeighbors >= 4) {
                    newmap[pos] = State.Free;
                    changed = true;
                    occupied -= 1;
                } else {
                    newmap[pos] = value;
                }
            }
            (map, newmap) = (newmap, map);
        }
        return occupied;
    }

    private static bool SeesOccupied(Grid<State> map, (int Col, int Row) pos, (int dc, int dr) dir) {
        var next = pos.Move(dir);
        while (map.TryGetValue(next, out var value)) {
            if (value != State.Floor)
                return value == State.Occupied;
            next = next.Move(dir);
        }
        return false;
    }

    public override object Part2(PuzzleInput input) {
        var map = GridFactory.CreateEnumGrid(input.AsStringRange(), c => c == 'L' ? State.Free : State.Floor);

        bool changed = true;
        int occupied = 0;
        var newmap = new Grid<State>(map.Width, map.Height);
        while (changed) {
            changed = false;
            foreach (var (value, pos) in map) {
                if (value == State.Floor) {
                    newmap[pos] = value;
                    continue;
                }
                int occupiedNeighbors = 0;
                foreach (var direction in Neighbors.AllNeighbors) {
                    occupiedNeighbors += SeesOccupied(map, pos, direction) ? 1 : 0;
                }
                if (value == State.Free && occupiedNeighbors == 0) {
                    newmap[pos] = State.Occupied;
                    changed = true;
                    occupied += 1;
                } else if (value == State.Occupied && occupiedNeighbors >= 5) {
                    newmap[pos] = State.Free;
                    changed = true;
                    occupied -= 1;
                } else {
                    newmap[pos] = value;
                }
            }
            (map, newmap) = (newmap, map);
        }
        return occupied;
    }
}
