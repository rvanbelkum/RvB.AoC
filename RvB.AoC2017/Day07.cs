namespace RvB.AoC2017;

public class Day07 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        Dictionary<string, HashSet<string>> supportedBy = [];
        HashSet<string> supporting = [];
        foreach (var line in input.GetLinesAsSpans()) {
            var (first, rest) = line.Split(" -> ");
            var (firstName, _) = line.Split(" ");
            var strFirstName = firstName.ToString();
            supporting.Add(strFirstName);
            foreach (var p in rest.Split(", ")) {
                var pStr = p.ToString();
                if (!supportedBy.TryGetValue(pStr, out var programs)) {
                    programs = [strFirstName];
                    supportedBy.Add(pStr, programs);
                } else {
                    programs.Add(strFirstName);
                }
            }
        }
        return supporting.Where(s => !supportedBy.ContainsKey(s)).FirstOrDefault();
    }

    bool Balance(Dictionary<string, (int, HashSet<string>)> supporting, string program, out int totalWeight) {
        var (weight, programs) = supporting[program];
        if (programs.Count == 0) {
            totalWeight = weight;
            return true;
        }
        Dictionary<int, List<string>> subWeights = [];
        foreach (var sp in programs) {
            if (!Balance(supporting, sp, out var subWeight)) {
                totalWeight = subWeight;
                return false;
            }
            if (!subWeights.TryGetValue(subWeight, out var subPrograms)) {
                subWeights.Add(subWeight, [sp]);
            } else {
                subWeights[subWeight].Add(sp);
            }
            weight += subWeight;
        }
        if (subWeights.Count == 2) {
            var wrongProgram = subWeights.Where(kv => kv.Value.Count ==1).First();
            var currentWeight = supporting[wrongProgram.Value[0]].Item1;
            var wrongWeight = wrongProgram.Key;
            var rightWeight = subWeights.Where(kv => kv.Value.Count > 1).Select(kv => kv.Key).First();
            totalWeight = rightWeight - wrongWeight + currentWeight;
            return false;
        }
        totalWeight = weight;
        return true;
    }

    public override object? Part2(PuzzleInput input) {
        Dictionary<string, (int, HashSet<string>)> supporting = [];
        HashSet<string> supported = [];
        foreach (var line in input.GetLinesAsSpans()) {
            var (first, rest) = line.Split(" -> ");
            var (firstName, weight) = line.Split(" ");
            var strFirstName = firstName.ToString();
            var iWeight = int.Parse(weight[1..^1]);
            HashSet<string> programs = [];
            foreach (var p in rest.Split(", ")) {
                var pStr = p.ToString();
                programs.Add(pStr);
                supported.Add(pStr);
            }
            supporting.Add(strFirstName, (iWeight, programs));
        }
        var bottom = supporting.Keys.Where(p => !supported.Contains(p)).First();
        Balance(supporting, bottom, out var newWeight);
        return newWeight;
    }
}
