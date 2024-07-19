namespace RvB.AoC2018;

class Day09 : AoCDay {
    const int NROFPLAYERS = 439;

    public override object Part1(PuzzleInput input) {
        const int LASTMARBLE = 71_307;

        var placedMarbles = new List<int> {
            0
        };
        int curPos = 0;

        int[] scores = new int[NROFPLAYERS];
        int player = 0;
        for (int m = 1; m <= LASTMARBLE; ++m) {
            if (m % 23 == 0) {
                scores[player] += m;
                curPos = (curPos - 7 + placedMarbles.Count) % placedMarbles.Count;
                scores[player] += placedMarbles[curPos];
                placedMarbles.RemoveAt(curPos);
                if (curPos == placedMarbles.Count) {
                    curPos = 0;
                }
            } else {
                curPos = (curPos + 2) % placedMarbles.Count;
                if (curPos == 0) {
                    curPos = placedMarbles.Count;
                }
                if (curPos == placedMarbles.Count) {
                    placedMarbles.Add(m);
                } else {
                    placedMarbles.Insert(curPos, m);
                }
            }
            player = (player + 1) % NROFPLAYERS;
            //Console.WriteLine($"{string.Join(" ", placedMarbles)}");
        }
        Array.Sort(scores);
        return scores[^1];
    }

    public override object Part2(PuzzleInput input) {
        const int LASTMARBLE = 7_130_700;

        var placedMarbles = new LinkedList<int>();
        var curPos = placedMarbles.AddFirst(0);

        long[] scores = new long[NROFPLAYERS];
        int player = 0;
        for (int m = 1; m <= LASTMARBLE; ++m) {
            if (m % 23 == 0) {
                scores[player] += m;
                for (int i = 0; i < 7; ++i) {
                    if (curPos.Previous != null) {
                        curPos = curPos.Previous;
                    } else {
                        curPos = placedMarbles.Last;
                    }
                }
                scores[player] += curPos.Value;
                var toDelete = curPos;
                curPos = curPos.Next;
                if (curPos == null)
                    curPos = placedMarbles.First;
                placedMarbles.Remove(toDelete);
            } else {
                curPos = curPos.Next;
                if (curPos == null)
                    curPos = placedMarbles.First;
                curPos = placedMarbles.AddAfter(curPos, m);
            }
            player = (player + 1) % NROFPLAYERS;
            //Console.WriteLine($"{string.Join(" ", placedMarbles)}");
        }
        Array.Sort(scores);
        return scores[^1];
    }
}
