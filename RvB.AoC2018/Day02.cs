namespace RvB.AoC2018;

class Day02 : AoCDay {
    public override object Part1(PuzzleInput input) {
        int count2 = 0;
        int count3 = 0;
        foreach (var line in input.GetLinesAsSpans()) {
            var chars = line.ToArray();
            Array.Sort(chars);
            bool found2 = false;
            bool found3 = false;
            char prev = '\0';
            int dup = 0;
            for (int i = 0; i < chars.Length; i++) {
                if (chars[i] != prev) {
                    if (dup == 3) { found3 = true; } else if (dup == 2) { found2 = true; }
                    prev = chars[i];
                    dup = 1;
                } else {
                    dup++;
                }
            }
            if (dup == 3) { found3 = true; } else if (dup == 2) { found2 = true; }
            if (found2)
                count2++;
            if (found3)
                count3++;
        }
        return count2 * count3;
    }

    public override object Part2(PuzzleInput input) {
        string[] ids = input.GetLinesAsSpans().ToArray();
        int minDist = int.MaxValue;
        string minRemainder = "";
        for (int i = 0; i < ids.Length; ++i) {
            for (int j = i + 1; j < ids.Length; ++j) {
                int diff = 0;
                string remainder = "";
                for (int c = 0; c < ids[i].Length; ++c) {
                    if (ids[i][c] != ids[j][c]) {
                        diff += 1;
                    } else {
                        remainder += ids[i][c];
                    }
                }
                if (diff < minDist) {
                    minDist = diff;
                    minRemainder = remainder;
                }
            }
        }
        return minRemainder;
    }
}
