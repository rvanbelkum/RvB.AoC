namespace RvB.AoC2020;

class Day05 : AoCDay {
    public override object Part1(PuzzleInput input) {
        int maxId = 0;
        foreach (var line in input.GetLinesAsSpans()) {
            int minRow = 0;
            int maxRow = 127;
            for (var i=0; i < 7; ++i) {
                if (line[i] == 'F')
                    maxRow = minRow + (maxRow - minRow - 1) / 2;
                else
                    minRow = minRow + (maxRow - minRow + 1) / 2;
                //Console.WriteLine($"Row: {minRow}, {maxRow}");
            }
            int minCol = 0;
            int maxCol = 7;
            for (var i = 7; i < 10; ++i) {
                if (line[i] == 'L')
                    maxCol = minCol + (maxCol - minCol - 1) / 2;
                else
                    minCol = minCol + (maxCol - minCol + 1) / 2;
            }
            int id = minRow*8 + minCol;
            maxId = Math.Max(maxId, id);
        }
        return maxId;
    }

    public override object Part2(PuzzleInput input) {
        int maxId = 0;
        List<int> Ids = new List<int>();
        foreach (var line in input.GetLinesAsSpans()) {
            int minRow = 0;
            int maxRow = 127;
            for (var i = 0; i < 7; ++i) {
                if (line[i] == 'F')
                    maxRow = minRow + (maxRow - minRow - 1) / 2;
                else
                    minRow = minRow + (maxRow - minRow + 1) / 2;
            }
            int minCol = 0;
            int maxCol = 7;
            for (var i = 7; i < 10; ++i) {
                if (line[i] == 'L')
                    maxCol = minCol + (maxCol - minCol - 1) / 2;
                else
                    minCol = minCol + (maxCol - minCol + 1) / 2;
            }
            int id = minRow * 8 + minCol;
            Ids.Add(id);
            maxId = Math.Max(maxId, id);
        }
        Ids.Sort();
        int result = 0;
        for (var i = 0; i <= maxId; ++i) {
            if (!Ids.Contains(i)) {
                result = i;
            }
        }
        return result;
    }
}
