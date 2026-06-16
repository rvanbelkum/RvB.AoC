using System.Collections;

namespace RvB.AoC2020;

class Day23 : AoCDay {
    class CircularListItem<T> where T : notnull {
        public T Item { get; set; }
        public CircularListItem<T>? Next { get; set; }
        public CircularListItem<T>? Prev { get; set; }

        public CircularListItem(T item) {
            Item = item;
        }

        public CircularListItem(T item, CircularListItem<T> prev, CircularListItem<T> next) {
            Item = item;
            Prev = prev;
            Next = next;
        }

        public override string ToString() => Item.ToString()!;
    }

    class CircularList<T> : IEnumerable<CircularListItem<T>> where T : notnull {
        public CircularListItem<T>? Head { get; set; }

        public int Count { get; private set; }

        public CircularList() { }

        public CircularList(T item) {
            AddTail(item);
        }

        public void MoveHead(int count) {
            ArgumentNullException.ThrowIfNull(Head);
            while (count > 0) {
                Head = Head!.Next;
                count -= 1;
            }
            while (count < 0) {
                Head = Head!.Prev;
                count += 1;
            }
        }

        public void AddTail(T item) {
            if (Head is null) {
                Head = new(item);
                Head.Next = Head;
                Head.Prev = Head;
            } else {
                var listItem = new CircularListItem<T>(item, Head.Prev!, Head);
                Head.Prev!.Next = listItem;
                Head.Prev = listItem;
            }
            Count += 1;
        }

        public CircularListItem<T> Extract(CircularListItem<T> first, int count) {
            ArgumentNullException.ThrowIfNull(first);
            if (count <= 0 || count > Count) {
                throw new ArgumentOutOfRangeException(nameof(count));
            }
            bool headIncluded = first == Head;
            var last = first;
            var n = count;
            while (n > 1) {
                last = last!.Next;
                headIncluded |= last == Head;
                n -= 1;
            }
            if (headIncluded) {
                Head = last!.Next;
            }
            first.Prev!.Next = last!.Next;
            last.Next!.Prev = first.Prev;
            last.Next = first;
            first.Prev = last;
            Count -= count;
            return first;
        }

        public void InsertAfter(CircularListItem<T> after, CircularListItem<T> first) {
            var last = first;
            int count = 1;
            while (last != null && last.Next != first) {
                last = last.Next;
                count += 1;
            }
            first.Prev = after;
            last!.Next = after.Next;
            (after.Next, after.Next!.Prev) = (first, last);
            Count += count;
        }

        public IEnumerator<CircularListItem<T>> GetEnumerator() {
            if (Head is null)
                yield break;
            var item = Head;
            do {
                yield return item!;
                item = item!.Next;
            } while (item != null & item != Head);
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    static int DistMod(int p, int q, int m) {
        if (p >= q)
            return p - q;
        return p - q + m;
    }

    public override object Part1(PuzzleInput input) {
        var testInput = "389125467".AsSpan();
        testInput = input.AsStringRange();

        CircularList<int> list = [];
        foreach (var card in testInput) {
            list.AddTail(card - '0');
        }

        var current = list.Head;
        for (var step = 0; step < 100; step += 1) {
            var extract = list.Extract(current!.Next!, 3);
            var value = (current.Item + 7) % 9 + 1;
            CircularListItem<int>? candidate = null;
            int candidateDist = int.MaxValue;
            foreach (var item in list) {
                if (item.Item == value) {
                    candidate = item;
                    break;
                }
                var dist = DistMod(value, item.Item, 9);
                if (dist < candidateDist) {
                    candidate = item;
                    candidateDist = dist;
                }
            }
            Debug.Assert(candidate != null);
            list.InsertAfter(candidate, extract);
            current = current.Next;
            //Console.WriteLine(string.Join(' ', list));
        }
        var one = list.First(i => i.Item == 1);
        var result = string.Empty;
        var curr = one;
        while (curr.Next != one) {
            curr = curr.Next;
            result += curr!.ToString();
        }
        return result;
    }

    void Print(int[] list, int start, int max = int.MaxValue) {
        var item = start;
        do {
            Console.Write($"{item + 1} ");
            item = list[item];
        } while (item != start && --max > 0);
        Console.WriteLine();
    }

    public override object Part2(PuzzleInput input) {
        const int NR_OF_CUPS = 1_000_000;
        const int NR_OF_MOVES = 10_000_000;

        var testInput = "389125467".AsSpan();
        testInput = input.AsStringRange();

        // Zero based vector container the successors
        // n => next[n] => next[next[n]] ...
        int[] next = new int[NR_OF_CUPS];

        for (var card = 0; card < testInput.Length - 1; card += 1) {
            next[testInput[card] - '1'] = testInput[card + 1] - '1';
        }
        next[testInput[^1] - '1'] = 9;
        for (var card = 9; card < NR_OF_CUPS; card += 1) {
            next[card] = card + 1;
        }
        next[^1] = testInput[0] - '1';

        var currentCup = testInput[0] - '1';
        for (var step = 0; step < NR_OF_MOVES; step += 1) {
            var target = MathEx.Modulo(currentCup - 1, NR_OF_CUPS);
            var range = new int[] { next[currentCup], next[next[currentCup]], next[next[next[currentCup]]] };
            while (range.Contains(target)) {
                target = MathEx.Modulo(target - 1, NR_OF_CUPS);
            }
            (next[target], next[range[2]], next[currentCup]) = (range[0], next[target], next[range[2]]);
            currentCup = next[currentCup];
        }

        long m1 = next[0];
        long m2 = next[m1];
        var result = (m1 + 1) * (m2 + 1);
        return result;
    }
}
