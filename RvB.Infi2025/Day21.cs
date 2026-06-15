namespace RvB.Infi2025;

public class Day21 : AoCDay {
    private static Dictionary<string, List<(string Name, int Count)>> CreateCatalogue(PuzzleInput input) {
        var catalogue = new Dictionary<string, List<(string, int)>>();
        foreach (var line in input.GetLines().Skip(1)) {
            var (toy, parts) = line.Split(": ");
            var list = new List<(string, int)>();
            catalogue.Add(toy.ToString(), list);
            foreach (var part in parts.Split(", ")) {
                var (count, name) = part.Split(' ');
                list.Add((name.ToString(), int.Parse(count)));
            }
        }
        return catalogue;
    }

    private static int CountParts(Dictionary<string, List<(string, int)>> catalogue, string name, HashSet<string>? subParts = null) {
        if (!catalogue.TryGetValue(name, out var parts)) {
            return 1;
        }
        var partCount = 0;
        foreach (var (part, count) in parts) {
            subParts?.Add(part);
            partCount += count * CountParts(catalogue, part);
        }
        return partCount;
    }

    public override object? Part1(PuzzleInput input) {
        var catalogue = CreateCatalogue(input);
        var maxParts = 0;
        foreach (var part in catalogue.Keys) {
            var partCount = CountParts(catalogue, part);
            maxParts = Math.Max(maxParts, partCount);
        }
        return maxParts;
    }

    public override object? Part2(PuzzleInput input) {
        var missing = int.Parse(input.GetLines().First().Split(' ')[0]);
        var catalogue = CreateCatalogue(input);
        var toys = new Dictionary<string, int>();
        var subParts = new HashSet<string>();
        foreach (var (part, parts) in catalogue) {
            var partCount = CountParts(catalogue, part, subParts);
            toys.Add(part, partCount);
        }
        var list = toys.Where(t => !subParts.Contains(t.Key)).ToList();
        var partCounts = list.Select(l => l.Value).ToArray();
        TryGetCombination(missing, 20, partCounts, out var comb);

        var seq = string.Join("", list.Index().Where(i => comb[i.Index] > 0).SelectMany(i => new string(i.Item.Key[0], comb[i.Index])).Order());
        return seq;
    }

    private static bool TryGetCombination(int weightedSum, int countSum, int[] weights, out int[] counts) {
        counts = new int[weights.Length];

        var currentSum = 0;
        var currentCount = 0;
        var index = counts.Length - 1;
        while (currentSum < weightedSum || currentCount < countSum) {
            if (index == counts.Length - 1) {
                var (div, rem) = Math.DivRem(weightedSum, weights[^1]);
                if (rem == 0 && currentCount + div == countSum) {
                    counts[^1] = div;
                    return true;
                }
                index -= 1;
            }
            while (index > 0 && (currentSum + weights[index] > weightedSum || currentCount + 1 > countSum)) {
                currentSum -= weights[index] * counts[index];
                currentCount -= counts[index];
                counts[index] = 0;
                index -= 1;
            }
            if (index < 0)
                return false;
            counts[index] += 1;
            currentSum += weights[index];
            currentCount += 1;
            index = counts.Length - 1;
        }
        return currentSum == weightedSum && currentCount == countSum;
    }
}
