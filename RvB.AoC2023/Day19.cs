namespace RvB.AoC2023;

public class Day19 : AoCDay {
    enum Cat {
        x,
        m,
        a,
        s
    }
    readonly struct Range {
        public readonly int Min;
        public readonly int Max;

        public Range() {
            Min = 1;
            Max = 4000;
        }
        public Range(int min, int max) {
            Min = min;
            Max = max;
        }
        public int Size => Max - Min + 1;
    }
    readonly struct RangeValues {
        public readonly Range[] Ranges;
        public RangeValues() {
            Ranges = new Range[4];
            for (var i = 0; i < Ranges.Length; ++i)
                Ranges[i] = new();
        }
        private RangeValues(Range[] ranges) {
            Ranges = ranges;
        }
        public RangeValues Replace(int idx, Range range) {
            var ranges = new Range[4];
            for (int i = 0; i < ranges.Length; ++i) {
                if (i == idx)
                    ranges[i] = range;
                else
                    ranges[i] = Ranges[i];
            }
            return new(ranges);
        }
    }

    class Condition {
        private Func<int, bool> _comparison;
        private char _comparer;

        public Cat Category { get; }

        public int Value { get; init; }

        public string Next { get; set; }

        public Condition(Cat category, char @operator, int value, string next) {
            Category = category;
            _comparer = @operator;
            if (_comparer == '>')
                _comparison = (i) => i > Value;
            else
                _comparison = (i) => i < Value;
            Value = value;
            Next = next;
        }

        public bool Matches(int[] values) {
            return _comparison(values[(int)Category]);
        }

        public RangeValues[] Split(RangeValues rangeValues) {
            int idx = (int)Category;
            var range = rangeValues.Ranges[idx];
            if (_comparer == '<') {
                if (Value > range.Min && Value <= range.Max) {
                    var range1 = new Range(range.Min, Value - 1);
                    var rangeValues1 = rangeValues.Replace(idx, range1);
                    var range2 = new Range(Value, range.Max);
                    var rangeValues2 = rangeValues.Replace(idx, range2);
                    return [
                        rangeValues1,
                        rangeValues2
                    ];
                } else if (Value > range.Max) {
                    return [rangeValues];
                } else {
                    return [];
                }
            } else {
                if (Value >= range.Min && Value < range.Max) {
                    var range1 = new Range(Value + 1, range.Max);
                    var rangeValues1 = rangeValues.Replace(idx, range1);
                    var range2 = new Range(range.Min, Value);
                    var rangeValues2 = rangeValues.Replace(idx, range2);
                    return [
                        rangeValues1,
                        rangeValues2
                    ];
                } else if (Value < range.Min) {
                    return [rangeValues];
                } else {
                    return [];
                }
            }
        }
    }

    class Rule {
        public string Name { get; init; }
        public Condition[] Conditions { get; init; }
        public string Default { get; init; }

        public Rule(string name, Condition[] conditions, string @default) {
            Name = name;
            Conditions = conditions;
            Default = @default;
        }

        public string Process(int[] values) {
            foreach (var c in Conditions) {
                if (c.Matches(values))
                    return c.Next;
            }
            return Default;
        }

        public IEnumerable<(RangeValues, string)> Split(RangeValues rangeValues) {
            foreach (var c in Conditions) {
                var r = c.Split(rangeValues);
                if (r.Length == 2) {
                    yield return (r[0], c.Next);
                    rangeValues = r[1];
                }
            }
            yield return (rangeValues, Default);
        }
    }

    static Dictionary<string, Rule> ParseRules(SpanSplitEnumerable9 lines) {
        //Example: px{a<2006:qkq,m>2090:A,rfg}
        var rules = new Dictionary<string, Rule>();
        foreach (var ruleString in lines) {
            //var matches = regex.Matches(rule);
            var (name, ruleDef) = ruleString.SplitSpan("{");
            var ruleParts = ruleDef[..^1].SplitSpan(",");
            var conditions = new List<Condition>();
            foreach (var rulePart in ruleParts.SkipLast(1)) {
                var (p0, p1) = rulePart.SplitSpan(":");
                char op = p0.Contains('<') ? '<' : '>';
                var (q0, q1) = p0.SplitAnySpan(["<", ">"]);
                var condition = new Condition(
                    Enum.Parse<Cat>(q0),
                    op,
                    int.Parse(q1),
                    p1.ToString());
                conditions.Add(condition);
            }
            var nameStr = name.ToString();
            var rule = new Rule(
                nameStr,
                conditions.ToArray(),
                ruleParts.Last().ToString());
            rules.Add(nameStr, rule);
        }
        return rules;
    }

    public override object Part1(PuzzleInput input) {
        long result = 0;

        var (part0, part1) = input.GetSectionsAsSpans();
        var rules = ParseRules(part0.SplitSpan("\r\n"));
        var startRule = rules["in"];

        foreach (var ruleString in part1.SplitSpan("\r\n")) {
            //{x=787,m=2655,a=1222,s=2876}
            int[] vals = new int[4];
            int i = 0;
            foreach (var v in ruleString[1..^1].SplitSpan(",")) {
                //.Select(r => r.Split('='))
                var (_, v1) = v.SplitSpan("=");
                vals[i++] = int.Parse(v1);
            }
            var rule = startRule;
            while (true) {
                var nextRuleName = rule.Process(vals);
                if (nextRuleName == "A") {
                    result += vals.Sum();
                    break;
                } else if (nextRuleName == "R") {
                    break;
                }
                rule = rules[nextRuleName];
            }
        }

        return result;
    }

    static long Split(Dictionary<string, Rule> rules, string ruleName, RangeValues rangeValues) {
        long result = 0;
        var rule = rules[ruleName];
        foreach (var (nextRangeValue, nextRuleName) in rule.Split(rangeValues)) {
            if (nextRuleName == "A") {
                long prod = 1;
                foreach (var range in nextRangeValue.Ranges) {
                    prod *= range.Size;
                }
                result += prod;
            } else if (nextRuleName != "R") {
                result += Split(rules, nextRuleName, nextRangeValue);
            }
        }
        return result;
    }

    public override object Part2(PuzzleInput input) {

        var (part0, part1) = input.GetSectionsAsSpans();
        var rules = ParseRules(part0.SplitSpan("\r\n"));

        var rangeValues = new RangeValues();

        long result = Split(rules, "in", rangeValues);

        return result;
    }
}
