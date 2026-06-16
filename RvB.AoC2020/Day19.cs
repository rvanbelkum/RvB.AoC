namespace RvB.AoC2020;

class Day19 : AoCDay {
    private sealed class Sequence {
        private string[] _rules;

        public Sequence(string[] rules) => _rules = rules;

        public bool Match(ReadOnlySpan<char> input, Dictionary<string, Rule> ruleset, out ReadOnlySpan<char> result) {
            foreach (var r in _rules) {
                if (!ruleset[r].Match(input, ruleset, out var result1)) {
                    result = result1;
                    return false;
                }
                input = result1;
            }
            result = input;
            return true;
        }

        public HashSet<string> Matches(ReadOnlySpan<char> input, Dictionary<string, Rule> ruleset) {
            HashSet<string> matches = [input.ToString()];
            foreach (var r in _rules) {
                HashSet<string> newMatches = [];
                foreach (var m in matches) {
                    var ruleMatches = ruleset[r].Matches(m, ruleset);
                    if (ruleMatches.Count > 0)
                        newMatches.UnionWith(ruleMatches);
                }
                matches = newMatches;
            }
            return matches;
        }
    }

    private sealed class Rule {
        private readonly char _literal;
        private readonly Sequence[]? _ors = null;

        public string Name { get; }

        public Rule(string name, char literal) {
            Name = name;
            _literal = literal;
        }

        public Rule(string name, Sequence[] ors) {
            Name = name;
            _ors = ors;
        }

        public bool Match(ReadOnlySpan<char> input, Dictionary<string, Rule> ruleset, out ReadOnlySpan<char> result) {
            if (input.Length == 0) {
                result = input;
                return false;
            }
            if (_ors == null) {
                if (input[0] == _literal) {
                    result = input.Slice(1);
                    return true;
                }
                result = input;
                return false;
            }
            foreach (var seq in _ors) {
                if (seq.Match(input, ruleset, out var result1)) {
                    result = result1;
                    return true;
                }
            }
            result = input;
            return false;
        }

        public HashSet<string> Matches(ReadOnlySpan<char> input, Dictionary<string, Rule> ruleset) {
            if (input.Length == 0)
                return [];
            if (_ors == null) {
                if (input[0] == _literal) {
                    return [input.Slice(1).ToString()];
                }
                return [];
            }
            HashSet<string> matches = [];
            foreach (var seq in _ors) {
                var seqMatches = seq.Matches(input, ruleset);
                if (seqMatches != null) {
                    matches.UnionWith(seqMatches);
                }
            }
            return matches;
        }
    }

    private static Rule MakeRule(StringRange input) {
        var (name, seqPart) = input.Split(": ");
        Rule rule;
        if (seqPart[0] == '"') {
            rule = new Rule(name.ToString(), seqPart[1]);
        } else {
            List<Sequence> seq = new List<Sequence>();
            foreach (var o in seqPart.Split(" | ")) {
                var s = new Sequence(o.Split(' ').Select(s => s.ToString()).ToArray());
                seq.Add(s);
            }
            rule = new Rule(name.ToString(), seq.ToArray());
        }
        return rule;
    }

    public override object Part1(PuzzleInput input) {
        var (section1, section2) = input.AsSections();
        var rules = new Dictionary<string, Rule>();
        foreach (var line in section1.GetLines()) {
            Rule rule = MakeRule(line);
            rules[rule.Name] = rule;
        }
        int matchCount = 0;
        var startRule = rules["0"];
        foreach (var line in section2.GetLines()) {
            if (startRule.Match(line, rules, out var result) && result.Length == 0) {
                matchCount += 1;
            }
        }
        return matchCount;
    }

    public override object Part2(PuzzleInput input) {
        var (section1, section2) = input.AsSections();
        var rules = new Dictionary<string, Rule>();
        foreach (var line in section1.GetLines()) {
            Rule rule = MakeRule(line);
            rules[rule.Name] = rule;
        }

        rules["8"] = MakeRule("8: 42 | 42 8");
        rules["11"] = MakeRule("11: 42 31 | 42 11 31");

        int matchCount = 0;
        var startRule = rules["0"];
        foreach (var line in section2.GetLines()) {
            var matches = startRule.Matches(line, rules);
            if (matches.Contains("")) {
                matchCount += 1;
            }
        }
        return matchCount;
    }
}
