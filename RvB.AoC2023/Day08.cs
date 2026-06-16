namespace RvB.AoC2023;

public class Day08 : AoCDay {
    public override object Part1(PuzzleInput input) {
        long result = 0;

        var (section1, section2) = input.AsSections();
        var directions = section1.AsStringRange().ToArray();
        Dictionary<string, (string L, string R)> map = [];
        foreach (var line in section2.GetLines()) {
            var from = line.Slice(0, 3);
            var l = line.Slice(7, 3);
            var r = line.Slice(12, 3);
            map.Add(from.ToString(), (l.ToString(), r.ToString()));
        }

        var node = "AAA";
        var dIndex = 0;
        while (node != "ZZZ") {
            var d = directions[dIndex];
            dIndex = (dIndex + 1) % directions.Length;
            node = d switch {
                'L' => map[node].L,
                _ => map[node].R
            };
            result += 1;
        }

        return result;
    }

    public override object Part2(PuzzleInput input) {
        long result = 0;

        var (section1, section2) = input.AsSections();
        var directions = section1.AsStringRange().ToArray();
        Dictionary<string, (string L, string R)> map = [];
        List<string> nodes = [];
        foreach (var line in section2.GetLines()) {
            var from = line.Slice(0, 3).ToString();
            if (from[^1] == 'A')
                nodes.Add(from);
            var l = line.Slice(7, 3).ToString();
            var r = line.Slice(12, 3).ToString();
            map.Add(from, (l, r));
        }

        var dIndex = 0;
        var cycles = new long[nodes.Count];
        while (nodes.Any(n => n[^1] != 'Z')) {
            var d = directions[dIndex];
            dIndex = (dIndex + 1) % directions.Length;
            List<string> newNodes = [];
            int i = 0;
            result += 1;
            foreach (var node in nodes) {
                var newNode = d switch {
                    'L' => map[node].L,
                    _ => map[node].R
                };
                newNodes.Add(newNode);
                if (newNode[^1] == 'Z' && cycles[i] == 0) {
                    cycles[i] = result;
                }
                i += 1;
            }
            if (cycles.All(c => c > 0)) {
                long lcm = cycles[0];
                for (var j = 1; j < cycles.Length; ++j) {
                    lcm = MathEx.LCM(lcm, cycles[j]);
                }
                result = lcm;
                break;
            }
            nodes = newNodes;
        }

        return result;
    }
}
