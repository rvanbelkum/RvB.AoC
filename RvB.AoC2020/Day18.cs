namespace RvB.AoC2020;

class Day18 : AoCDay {
    enum Operation {
        None,
        Add,
        Multiply
    }

    class ParseExpr {
        private string _expr;
        private int _idx = 0;

        public ParseExpr(string expr) { _expr = expr; }

        public long Parse() {
            long result = 0;
            Operation op = Operation.None;
            while (_idx < _expr.Length) {
                long val = 0;
                if (_expr[_idx] == '(') {
                    _idx++;
                    val = Parse();
                } else {
                    while (_idx < _expr.Length && _expr[_idx] >= '0' && _expr[_idx] <= '9') {
                        val = 10 * val + (int)(_expr[_idx] - '0');
                        _idx++;
                    }
                }
                if (op == Operation.None)
                    result = val;
                else if (op == Operation.Add)
                    result += val;
                else
                    result *= val;
                if (_idx < _expr.Length) {
                    switch (_expr[_idx]) {
                        case ')': _idx++; return result;
                        case '+': op = Operation.Add; _idx++; break;
                        case '*': op = Operation.Multiply; _idx++; break;
                        default: Debugger.Break(); break;
                    }
                }
            }
            return result;
        }
    }

    public override object Part1(PuzzleInput input) {
        long sum = 0;
        foreach (var line in input.AsLineArray) {
            var trimmedLine = line.Replace(" ", "");
            ParseExpr p = new ParseExpr(trimmedLine);
            sum += p.Parse();
        }
        return sum;
    }

    class ParseAdvExpr {
        private string _expr;
        private int _idx = 0;

        /*
         GRAMMAR for expression in which + is stronger than *:
            Expr1  -> Term1 Expr2
            Expr2  -> * Term1 Expr2 | epsilon
            Term1  -> Factor Term2
            Term2  -> + Factor Term2 | epsilon
            Factor -> (Expr1) | int
        */
        public ParseAdvExpr(string expr) { _expr = expr; }

        public long Parse() {
            return ParseExpr1();
        }
        private long ParseExpr1() {
            long result = ParseTerm1();
            if (_idx < _expr.Length && _expr[_idx] == '*')
                result *= ParseExpr2();
            return result;
        }
        private long ParseExpr2() {
            _idx++;
            long result = ParseTerm1();
            if (_idx < _expr.Length && _expr[_idx] == '*')
                result *= ParseExpr2();
            return result;
        }
        private long ParseTerm1() {
            long result = ParseFactor();
            if (_idx < _expr.Length && _expr[_idx] == '+')
                result += ParseTerm2();
            return result;
        }
        private long ParseTerm2() {
            _idx++;
            long result = ParseFactor();
            if (_idx < _expr.Length && _expr[_idx] == '+')
                result += ParseTerm2();
            return result;
        }
        private long ParseFactor() {
            long result = 0;
            if (_idx < _expr.Length && _expr[_idx] == '(') {
                ++_idx;
                result = ParseExpr1();
                ++_idx;
            } else {
                while (_idx < _expr.Length && _expr[_idx] >= '0' && _expr[_idx] <= '9') {
                    result = 10 * result + (int)(_expr[_idx] - '0');
                    _idx++;
                }
            }
            return result;
        }
    }

    public override object Part2(PuzzleInput input) {
        long sum = 0;
        foreach (var line in input.AsLineArray) {
            var trimmedLine = line.Replace(" ", "");
            var p = new ParseAdvExpr(trimmedLine);
            var r = p.Parse();
            sum += r;
        }
        return sum;
    }
}
