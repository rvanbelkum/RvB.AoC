namespace RvB.AoC2021;

public class Day18 : AoCDay {
    class SnailfishNumber {
        private SnailfishNumber _parent = null;
        private SnailfishNumber _left = null;
        private SnailfishNumber _right = null;
        private int _number;

        private SnailfishNumber(SnailfishNumber parent) {
            _parent = parent;
        }

        private SnailfishNumber Clone(SnailfishNumber parent) {
            var clone = new SnailfishNumber(parent) {
                _parent = parent,
                _number = _number
            };
            clone._left = _left?.Clone(clone);
            clone._right = _right?.Clone(clone);
            return clone;
        }

        public static SnailfishNumber Parse(ReadOnlySpan<char> chars, ref int index, SnailfishNumber parent = null) {
            if (chars[index] != '[') {
                throw new ArgumentException();
            }
            index += 1;
            var sfn = new SnailfishNumber(parent);
            SnailfishNumber left, right;
            if (chars[index] == '[') {
                left = Parse(chars, ref index, sfn);
            } else {
                left = new SnailfishNumber(sfn) { _number = chars[index] - '0' };
                index += 1;
            }
            if (chars[index] != ',')
                throw new ArgumentException();
            index += 1;
            if (chars[index] == '[') {
                right = Parse(chars, ref index, sfn);
            } else {
                right = new SnailfishNumber(sfn) { _number = chars[index] - '0' };
                index += 1;
            }
            if (chars[index] != ']')
                throw new ArgumentException();
            index += 1;
            sfn._left = left;
            sfn._right = right;
            return sfn;
        }

        public SnailfishNumber Add(SnailfishNumber snailfishNumber) {
            var sfn = new SnailfishNumber(null);
            sfn._left = Clone(sfn);
            sfn._right = snailfishNumber.Clone(sfn);
            return sfn;
        }

        private SnailfishNumber FindExplodeCandidate(int depth) {
            if (_left == null)
                return null;
            if (depth == 0) {
                return this;
            }
            var candidate = _left.FindExplodeCandidate(depth - 1) ?? _right.FindExplodeCandidate(depth - 1);
            return candidate;
        }

        private SnailfishNumber FindSplitCandidate() {
            if (_left == null) {
                if (_number >= 10)
                    return this;
                return null;
            }
            var candidate = _left.FindSplitCandidate() ?? _right.FindSplitCandidate();
            return candidate;
        }

        private SnailfishNumber FindRightMostNumber() {
            if (_left is null)
                return this;
            var n = _right.FindRightMostNumber();
            if (n == null) {
                n = _left.FindRightMostNumber();
            }
            return n;
        }

        private SnailfishNumber FindLeftMostNumber() {
            if (_left is null)
                return this;
            var n = _left.FindLeftMostNumber();
            if (n == null) {
                n = _right.FindLeftMostNumber();
            }
            return n;
        }

        private SnailfishNumber FindFirstLeftChild(SnailfishNumber child) {
            if (_right == child)
                return _left;
            if (_parent != null)
                return _parent.FindFirstLeftChild(this);
            return null;
        }

        private SnailfishNumber FindFirstRightChild(SnailfishNumber child) {
            if (_left == child)
                return _right;
            if (_parent != null)
                return _parent.FindFirstRightChild(this);
            return null;
        }

        private bool ExplodeOnce() {
            var explode = FindExplodeCandidate(4);
            if (explode != null) {
                var left = explode._parent.FindFirstLeftChild(explode);
                if (left != null) {
                    var rmn = left.FindRightMostNumber();
                    if (rmn != null) {
                        rmn._number += explode._left._number;
                    }
                }
                var right = explode._parent.FindFirstRightChild(explode);
                if (right != null) {
                    var lmn = right.FindLeftMostNumber();
                    if (lmn != null) {
                        lmn._number += explode._right._number;
                    }
                }
                explode._left = null;
                explode._right = null;
                explode._number = 0;
                return true;
            }
            return false;
        }

        private bool SplitOnce() {
            var split = FindSplitCandidate();
            if (split is null) {
                return false;
            }
            var left = split._number / 2;
            var right = split._number / 2;
            if (split._number % 2 != 0)
                right += 1;
            split._number = 0;
            split._left = new(split) { _number = left };
            split._right = new(split) { _number = right };
            return true;
        }

        public void Reduce() {
            bool reduced;
            do {
                reduced = false;
                while (ExplodeOnce()) {
                    reduced = true;
                }
                if (SplitOnce()) {
                    reduced = true;
                }
            }
            while (reduced);
        }

        public int Magnitude() {
            if (_left is null)
                return _number;
            var mag = 0;
            mag += 3 * _left.Magnitude();
            mag += 2 * _right.Magnitude();
            return mag;
        }

        public override string ToString() {
            if (_left == null) {
                return _number.ToString();
            }
            return $"[{_left},{_right}]";
        }
    }

    public override object Part1(PuzzleInput input) {
        long result = 0;

        SnailfishNumber sum = null;
        foreach (var line in input.GetLinesAsSpans()) {
            int index = 0;
            var sfn = SnailfishNumber.Parse(line, ref index);
            if (sum is null) {
                sum = sfn;
            } else {
                sum = sum.Add(sfn);
                sum.Reduce();
            }
        }
        result = sum.Magnitude();
        return result;
    }

    public override object Part2(PuzzleInput input) {
        long result = 0;

        List<SnailfishNumber> numbers = [];
        foreach (var line in input.GetLinesAsSpans()) {
            int index = 0;
            var sfn = SnailfishNumber.Parse(line, ref index);
            numbers.Add(sfn);
        }

        for (int i = 0; i < numbers.Count; i++) {
            for (int j = i + 1; j < numbers.Count; j++) {
                var sum = numbers[i].Add(numbers[j]);
                sum.Reduce();
                result = Math.Max(result, sum.Magnitude());
            }
        }

        return result;
    }
}
