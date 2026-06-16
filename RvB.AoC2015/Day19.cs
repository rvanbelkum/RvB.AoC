using System.Text.RegularExpressions;

namespace RvB.AoC2015;

public class Day19 : AoCDay {
    private static string Reverse(ReadOnlySpan<char> span) {
        return string.Create(span.Length, span, (buffer, self) => {
            var d = buffer.Length - 1;
            for (int i = 0; i < self.Length; i++) {
                buffer[d--] = self[i];
            }
        });
    }

    public override object? Part1(PuzzleInput input) {
        var (rules, m) = input.AsSections();
        var mol = m.AsStringRange();

        HashSet<string> mutations = [];
        foreach (var rule in rules.GetLines()) {
            var (l, r) = rule.Split(" => ");
            var i = mol.IndexOf(l);
            while (i != -1 && i < mol.Length) {
                var j = mol.Slice(i).IndexOf(l);
                if (j == -1) {
                    break;
                }
                i += j;
                var mutation = $"{mol[..i]}{r}{mol[(i + l.Length)..]}";
                mutations.Add(mutation);
                i += 1;
            }
        }
        return mutations.Count;
    }

    public override object? Part2(PuzzleInput input) {
        var (rules, m) = input.AsSections();
        var mol = m.AsStringRange();
        var molecule = Reverse(mol);

        Dictionary<string, string> reps = [];
        foreach (var rule in rules.GetLines()) {
            var (l, r) = rule.Split(" => ");
            reps.Add(Reverse(r), Reverse(l));
        }

        int count = 0;
        var reExpr = string.Join('|', reps.Keys);
        var re = new Regex(reExpr, RegexOptions.Compiled);
        while (molecule != "e") {
            molecule = re.Replace(molecule, Replacement, 1);
            count += 1;
        }
        return count;

        string Replacement(Match match) {
            return reps[match.Value];
        }
    }
}
