using System.Xml.Linq;

namespace RvB.AoC2018;

class Day09 : AoCDay {
    public override object Part1(PuzzleInput input) {
        var e = input.AsStringRange().Split(' ');
        _ = e.TryTake(out int nrOfPlayers);
        _ = e.Reverse().Skip(1).TryTake(out int lastMarble);

        var placedMarbles = new List<int> {
            0
        };
        int curPos = 0;

        int[] scores = new int[nrOfPlayers];
        int player = 0;
        for (int m = 1; m <= lastMarble; ++m) {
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
            player = (player + 1) % nrOfPlayers;
            //Console.WriteLine($"{string.Join(" ", placedMarbles)}");
        }
        Array.Sort(scores);
        return scores[^1];
    }

    private class Marbles {
        readonly int[] _next;
        readonly int[] _prev;

        public Marbles(int count) {
            _next = new int[count];
            _prev = new int[count];
        }

        public int AddAfter(int node, int newNode) {
            _prev[_next[node]] = newNode;
            _next[newNode] = _next[node];
            _next[node] = newNode;
            _prev[newNode] = node;
            return newNode;
        }

        public void Remove(int node) {
            _prev[_next[node]] = _prev[node];
            _next[_prev[node]] = _next[node];
            _prev[node] = _next[node] = 0;
        }

        public int Next(int node)
            => _next[node];

        public int Previous(int node)
            => _prev[node];
    }

    public override object Part2(PuzzleInput input) {
        var e = input.AsStringRange().Split(' ');
        _ = e.TryTake(out int nrOfPlayers);
        _ = e.Reverse().Skip(1).TryTake(out int lastMarble);
        lastMarble *= 100;

        var marbles = new Marbles(lastMarble + 1);
        var curr = 0;
        var scores = new long[nrOfPlayers];

        int player = 0;
        for (int m = 1; m <= lastMarble; ++m) {
            if (m % 23 == 0) {
                scores[player] += m;
                for (int i = 0; i < 7; ++i) {
                    curr = marbles.Previous(curr);
                }
                scores[player] += curr;
                var toDelete = curr;
                curr = marbles.Next(curr);
                marbles.Remove(toDelete);
            } else {
                curr = marbles.Next(curr);
                curr = marbles.AddAfter(curr, m);
            }
            player = (player + 1) % nrOfPlayers;
        }
        return scores.Max();
    }
}
