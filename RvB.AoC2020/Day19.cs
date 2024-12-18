namespace RvB.AoC2020;

class Day19 : AoCDay {
    class Sequence {
        public string[] rules;

        public Sequence(string[] rules) => this.rules = rules;

        public bool Match(ref string input, Dictionary<string, Rule> ruleset) {
            foreach (var r in rules) {
                if (!ruleset[r].Match(ref input, ruleset))
                    return false;
            }
            return true;
        }
        public string[] Matches(string input, Dictionary<string, Rule> ruleset) {
            List<string> matches = new List<string>();
            matches.Add(input);
            foreach (var r in rules) {
                List<string> newMatches = new List<string>();
                foreach (var m in matches) {
                    var ruleMatches = ruleset[r].Matches(m, ruleset);
                    if (ruleMatches.Length > 0)
                        newMatches.AddRange(ruleMatches);
                }
                matches = newMatches;
            }
            return matches.Distinct().ToArray();
        }
    }

    class Rule {
        public string name;
        public char literal;
        public Sequence[]? ors = null;

        public Rule(string name, char literal) {
            this.name = name;
            this.literal = literal;
        }

        public Rule(string name, Sequence[]? ors) {
            this.name = name;
            this.ors = ors;
        }

        public bool Match(ref string input, Dictionary<string, Rule> ruleset) {
            if (input.Length == 0)
                return false;
            if (ors == null) {
                if (input[0] == literal) {
                    input = input.Substring(1);
                    return true;
                }
                return false;
            }
            foreach (var seq in ors) {
                string test = input;
                if (seq.Match(ref test, ruleset)) {
                    input = test;
                    return true;
                }
            }
            return false;
        }

        public string[] Matches(string input, Dictionary<string, Rule> ruleset) {
            if (input.Length == 0)
                return [];
            if (ors == null) {
                if (input[0] == literal) {
                    return [input.Substring(1)];
                }
                return [];
            }
            List<string> matches = [];
            foreach (var seq in ors) {
                var seqMatches = seq.Matches(input, ruleset);
                if (seqMatches != null) {
                    matches.AddRange(seqMatches);
                }
            }
            return matches.Distinct().ToArray();
        }
    }
    Rule MakeRule(string input) {
        var parts = input.Split(": ");
        var name = parts[0];
        Rule rule;
        if (parts[1][0] == '"') {
            rule = new Rule(name, parts[1][1]);
        } else {
            var ors = parts[1].Split(" | ");
            List<Sequence> seq = new List<Sequence>();
            foreach (var o in ors) {
                var ruleSeq = o.Split(" ");
                var s = new Sequence(ruleSeq);
                seq.Add(s);
            }
            rule = new Rule(name, seq.ToArray());
        }
        return rule;
    }

    public override object Part1(PuzzleInput input) {
        var lines = input.AsLineArray;
        int lineNr = 0;
        var rules = new Dictionary<string, Rule>();
        while (lineNr < lines.Length && lines[lineNr] != "") {
            Rule rule = MakeRule(lines[lineNr]);
            rules[rule.name] = rule;
            lineNr++;
        }
        lineNr++;
        int matchCount = 0;
        var startRule = rules["0"];
        while (lineNr < lines.Length) {
            var line = lines[lineNr];
            if (startRule.Match(ref line, rules) && line.Length == 0) {
                //Console.WriteLine($"Match: {lines[lineNr]}");
                ++matchCount;
            }
            lineNr++;
        }
        return matchCount;
    }

    public override object Part2(PuzzleInput input) {
        var lines = input.AsLineArray;
        int lineNr = 0;
        var rules = new Dictionary<string, Rule>();
        while (lineNr < lines.Length && lines[lineNr] != "") {
            Rule rule = MakeRule(lines[lineNr]);
            rules[rule.name] = rule;
            lineNr++;
        }
        lineNr++;

        rules["8"] = MakeRule("8: 42 | 42 8");
        rules["11"] = MakeRule("11: 42 31 | 42 11 31");

        int matchCount = 0;
        var startRule = rules["0"];
        while (lineNr < lines.Length) {
            var line = lines[lineNr];
            var matches = startRule.Matches(line, rules);
            if (matches.Contains("")) {
                //Console.WriteLine($"Match: {line}");
                ++matchCount;
            }
            lineNr++;
        }
        return matchCount;
    }
}
