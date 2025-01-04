namespace RvB.AoC2020;

class Day18 : AoCDay {
    enum Operation {
        None,
        Add,
        Multiply
    }

    static class ParseExpr {
        public static long Parse(ReadOnlySpan<char> _expr) {
            int idx = 0;
            return Parse(_expr, ref idx);
        }

        public static long Parse(ReadOnlySpan<char> expr, ref int idx) {
            long result = 0;
            Operation op = Operation.None;
            while (idx < expr.Length) {
                long val = 0;
                while (idx < expr.Length && expr[idx] == ' ') {
                    idx += 1;
                }
                if (expr[idx] == '(') {
                    idx++;
                    val = Parse(expr, ref idx);
                } else {
                    while (idx < expr.Length && expr[idx] >= '0' && expr[idx] <= '9') {
                        val = 10 * val + (expr[idx] - '0');
                        idx++;
                    }
                }
                if (op == Operation.None)
                    result = val;
                else if (op == Operation.Add)
                    result += val;
                else
                    result *= val;
                while (idx < expr.Length && expr[idx] == ' ') {
                    idx += 1;
                }
                if (idx < expr.Length) {
                    switch (expr[idx]) {
                        case ')':
                            idx++;
                            return result;
                        case '+':
                            op = Operation.Add;
                            idx++;
                            break;
                        case '*':
                            op = Operation.Multiply;
                            idx++;
                            break;
                        default:
                            Debugger.Break();
                            break;
                    }
                }
            }
            return result;
        }
    }

    public override object Part1(PuzzleInput input) {
        long sum = 0;
        foreach (var line in input.GetLinesAsSpans()) {
            sum += ParseExpr.Parse(line);
        }
        return sum;
    }

    static class ParseAdvExpr {
        /*
         GRAMMAR for expression in which + is stronger than *:
            Expr1  -> Term1 Expr2
            Expr2  -> * Term1 Expr2 | epsilon
            Term1  -> Factor Term2
            Term2  -> + Factor Term2 | epsilon
            Factor -> (Expr1) | int
        */
        public static long Parse(ReadOnlySpan<char> _expr) {
            int idx = 0;
            return Parse(_expr, ref idx);
        }
        private static long Parse(ReadOnlySpan<char> _expr, ref int _idx) {
            return ParseExpr1(_expr, ref _idx);
        }
        private static long ParseExpr1(ReadOnlySpan<char> _expr, ref int _idx) {
            long result = ParseTerm1(_expr, ref _idx);
            SkipSpaces(_expr, ref _idx);
            if (_idx < _expr.Length && _expr[_idx] == '*')
                result *= ParseExpr2(_expr, ref _idx);
            SkipSpaces(_expr, ref _idx);
            return result;
        }
        private static long ParseExpr2(ReadOnlySpan<char> _expr, ref int _idx) {
            _idx++;
            long result = ParseTerm1(_expr, ref _idx);
            SkipSpaces(_expr, ref _idx);
            if (_idx < _expr.Length && _expr[_idx] == '*')
                result *= ParseExpr2(_expr, ref _idx);
            SkipSpaces(_expr, ref _idx);
            return result;
        }
        private static long ParseTerm1(ReadOnlySpan<char> _expr, ref int _idx) {
            long result = ParseFactor(_expr, ref _idx);
            SkipSpaces(_expr, ref _idx);
            if (_idx < _expr.Length && _expr[_idx] == '+')
                result += ParseTerm2(_expr, ref _idx);
            SkipSpaces(_expr, ref _idx);
            return result;
        }
        private static long ParseTerm2(ReadOnlySpan<char> _expr, ref int _idx) {
            _idx++;
            long result = ParseFactor(_expr, ref _idx);
            SkipSpaces(_expr, ref _idx);
            if (_idx < _expr.Length && _expr[_idx] == '+')
                result += ParseTerm2(_expr, ref _idx);
            SkipSpaces(_expr, ref _idx);
            return result;
        }
        private static long ParseFactor(ReadOnlySpan<char> _expr, ref int _idx) {
            long result = 0;
            SkipSpaces(_expr, ref _idx);
            if (_idx < _expr.Length && _expr[_idx] == '(') {
                ++_idx;
                result = ParseExpr1(_expr, ref _idx);
                ++_idx;
            } else {
                while (_idx < _expr.Length && _expr[_idx] >= '0' && _expr[_idx] <= '9') {
                    result = 10 * result + (_expr[_idx] - '0');
                    _idx++;
                }
            }
            SkipSpaces(_expr, ref _idx);
            return result;
        }

        private static void SkipSpaces(ReadOnlySpan<char> _expr, ref int _idx) {
            while (_idx < _expr.Length && _expr[_idx] == ' ') {
                _idx++;
            }
        }
    }

    public override object Part2(PuzzleInput input) {
        long sum = 0;
        foreach (var line in input.GetLinesAsSpans()) {
            var r = ParseAdvExpr.Parse(line);
            sum += r;
        }
        return sum;
    }
}
