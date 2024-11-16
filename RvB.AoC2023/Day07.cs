namespace RvB.AoC2023;

public class Day07 : AoCDay {
    class Hand : IComparable<Hand> {
        static List<char> s_cardSeq = ['A', 'K', 'Q', 'J', 'T', '9', '8', '7', '6', '5', '4', '3', '2'];
        public enum HandType {
            FiveOfAKind,
            FourOfAKind,
            FullHouse,
            ThreeOfAKind,
            TwoPair,
            OnePair,
            HighCard
        }
        private readonly char[] _hand;
        private readonly int _bid;

        public HandType Type { get; }
        public int Bid => _bid;
        public Hand(char[] hand, int bid) {
            _hand = hand;
            _bid = bid;
            var groups = hand.GroupBy(c => c).Where(g => g.Count() > 1).ToArray();
            if (groups.Length == 0) {
                Type = HandType.HighCard;
            } else if (groups.Length == 1) {
                var c = groups[0].Count();
                Type = c switch {
                    5 => HandType.FiveOfAKind,
                    4 => HandType.FourOfAKind,
                    3 => HandType.ThreeOfAKind,
                    _ => HandType.OnePair,
                };
            } else {
                var c1 = groups[0].Count();
                var c2 = groups[1].Count();
                if (c1 + c2 == 5)
                    Type = HandType.FullHouse;
                else
                    Type = HandType.TwoPair;
            }
        }

        public int CompareTo(Hand? other) {
            if (other == null)
                return 1;
            if (Type != other.Type)
                return other.Type - Type;
            for (int i = 0; i < _hand.Length; i++) {
                if (_hand[i] != other._hand[i])
                    return s_cardSeq.IndexOf(other._hand[i]) - s_cardSeq.IndexOf(_hand[i]);
            }
            return 0;
        }
    }

    public override object Part1(PuzzleInput input) {
        long result = 0;

        List<Hand> hands = [];
        foreach (var line in input.GetLinesAsSpans()) {
            var (hand, bidstr) = line.SplitSpan(" ");
            var bid = int.Parse(bidstr);
            hands.Add(new(hand.ToArray(), bid));
        }
        var ranked = hands.GroupBy(h => h.Type).OrderBy(g => -(int)g.Key);
        int index = 1;
        foreach (var rank in ranked) {
            var rhands = rank.ToArray();
            Array.Sort(rhands);
            foreach (var rhand in rhands) {
                result += index * rhand.Bid;
                index += 1;
            }
        }

        return result;
    }

    class JHand : IComparable<JHand> {
        private const char JOKER = 'J';
        static List<char> s_cardSeq = ['A', 'K', 'Q', 'T', '9', '8', '7', '6', '5', '4', '3', '2', 'J'];
        public enum HandType {
            FiveOfAKind,
            FourOfAKind,
            FullHouse,
            ThreeOfAKind,
            TwoPair,
            OnePair,
            HighCard
        }
        private readonly char[] _hand;
        private readonly int _bid;

        public HandType Type { get; }
        public int Bid => _bid;
        public JHand(char[] hand, int bid) {
            _hand = hand;
            _bid = bid;
            var jCount = hand.Count(c => c == JOKER);
            var groups = hand.GroupBy(c => c).Where(g => g.Count() > 1).ToArray();
            if (groups.Length == 0) {
                if (jCount > 0)
                    Type = HandType.OnePair;
                else
                    Type = HandType.HighCard;
            } else if (groups.Length == 1) {
                var c = groups[0].Count();
                Type = c switch {
                    5 => HandType.FiveOfAKind,
                    4 => jCount > 0 ? HandType.FiveOfAKind : HandType.FourOfAKind,
                    3 => jCount > 0 ? HandType.FourOfAKind : HandType.ThreeOfAKind,
                    _ => jCount > 0 ? HandType.ThreeOfAKind : HandType.OnePair,
                };
            } else {
                var c1 = groups[0].Count();
                var c2 = groups[1].Count();
                if (c1 + c2 == 5)
                    Type = jCount > 0 ? HandType.FiveOfAKind : HandType.FullHouse;
                else
                    Type = jCount == 1 ? HandType.FullHouse : jCount > 0 ? HandType.FourOfAKind : HandType.TwoPair;
            }
        }

        public int CompareTo(JHand? other) {
            if (other == null)
                return 1;
            if (Type != other.Type)
                return other.Type - Type;
            for (int i = 0; i < _hand.Length; i++) {
                if (_hand[i] != other._hand[i])
                    return s_cardSeq.IndexOf(other._hand[i]) - s_cardSeq.IndexOf(_hand[i]);
            }
            return 0;
        }
    }

    public override object Part2(PuzzleInput input) {
        long result = 0;

        List<JHand> hands = new();
        foreach (var line in input.GetLinesAsSpans()) {
            var (hand, bidstr) = line.SplitSpan(" ");
            var bid = int.Parse(bidstr);
            hands.Add(new(hand.ToArray(), bid));
        }
        var ranked = hands.GroupBy(h => h.Type).OrderBy(g => -(int)g.Key);
        int index = 1;
        foreach (var rank in ranked) {
            var rhands = rank.ToArray();
            Array.Sort(rhands);
            foreach (var rhand in rhands) {
                result += index * rhand.Bid;
                index += 1;
            }
        }

        return result;
    }
}
