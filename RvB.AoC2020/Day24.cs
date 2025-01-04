namespace RvB.AoC2020;

class Day24 : AoCDay {
    /*
		        -1,1			1,1			
									
									
    -2,0		   0,0			2,0	
									
									
		        -1,-1			1,-1										
     */
    HashSet<(int, int)> InitState(PuzzleInput input) {
        var moveMap = new Dictionary<string, (int, int)>() {
            { "se", (+1,-1) },
            { "sw", (-1,-1) },
            { "nw", (-1,+1) },
            { "ne", (+1,+1) },
            { "e",  (+2, 0) },
            { "w",  (-2, 0) }
        };
        var moveMaplookup = moveMap.GetAlternateLookup<ReadOnlySpan<char>>();
        var blacks = new HashSet<(int, int)>();
        foreach (var line in input.GetLinesAsSpans()) {
            var (x, y) = (0, 0);
            // e, se, sw, w, nw, and ne
            int idx = 0;
            while (idx < line.Length) {
                if (idx < line.Length - 1 && moveMaplookup.ContainsKey(line.Slice(idx, 2))) {
                    var (dx, dy) = moveMaplookup[line.Slice(idx, 2)];
                    x += dx; y += dy;
                    idx += 2;
                } else {
                    var (dx, dy) = moveMaplookup[line.Slice(idx, 1)];
                    x += dx; y += dy;
                    idx += 1;
                }
            }
            if (blacks.Contains((x, y))) {
                blacks.Remove((x, y));
            } else {
                blacks.Add((x, y));
            }
        }
        return blacks;
    }

    public override object Part1(PuzzleInput input) {
        var blacks = InitState(input);
        return blacks.Count;
    }

    public override object Part2(PuzzleInput input) {
        var neighbors = new List<(int, int)>() {
            (+1,-1),
            (-1,-1),
            (-1,+1),
            (+1,+1),
            (+2, 0),
            (-2, 0)
        };
        var blacks = InitState(input);
        for (int day = 1; day <= 100; ++day) {
            var remove = new List<(int, int)>();
            var whiteNeighbors = new Dictionary<(int, int), int>();
            foreach (var (bx, by) in blacks) {
                int nrOfBlackNeighbors = 0;
                foreach (var (dx, dy) in neighbors) {
                    if (blacks.Contains((bx + dx, by + dy))) {
                        nrOfBlackNeighbors += 1;
                    } else {
                        if (whiteNeighbors.TryGetValue((bx + dx, by + dy), out var value)) {
                            whiteNeighbors[(bx + dx, by + dy)] = value + 1;
                        } else {
                            whiteNeighbors[(bx + dx, by + dy)] = 1;
                        }
                    }
                }
                if (nrOfBlackNeighbors == 0 || nrOfBlackNeighbors > 2) {
                    remove.Add((bx, by));
                }
            }
            foreach (var r in remove)
                blacks.Remove(r);
            foreach (var wn in whiteNeighbors) {
                if (wn.Value == 2)
                    blacks.Add(wn.Key);
            }
            //Console.WriteLine($"Day {day}. Nr. of blacks = {blacks.Count}");
        }
        return blacks.Count;
    }
}
