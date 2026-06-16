namespace RvB.AoC2020;

class Day21 : AoCDay {
    public override object Part1(PuzzleInput input) {
        var foods = new List<List<string>>();
        var allergen = new Dictionary<string, List<List<string>>>();
        foreach (var line in input.GetLines()) {
            var (part1, part2) = line.Split(" (contains ");
            var ingredients = part1.Split(' ').Select(l => l.ToString()).ToList();
            foods.Add(ingredients);
            var allergens = part2[..^1].Split(", ");
            foreach (var a in allergens) {
                var name = a.ToString();
                if (!allergen.ContainsKey(name))
                    allergen[name] = [];
                allergen[name].Add(ingredients);
            }
        }
        while (true) {
            var resolved = new Dictionary<string, string>();
            foreach (var a in allergen) {
                var candidates = a.Value[0].ToArray();
                for (int i = 1; i < a.Value.Count; ++i) {
                    candidates = candidates.Intersect(a.Value[i]).ToArray();
                }
                if (candidates.Length == 1) {
                    //Console.WriteLine($"{candidates[0]} => {a.Key}");
                    resolved[a.Key] = candidates[0];
                }
            }
            if (resolved.Count == 0)
                break;
            foreach (var r in resolved)
                foreach (var food in foods) {
                    food.Remove(r.Value);
                }
            foreach (var r in resolved) {
                allergen.Remove(r.Key);
            }
        }
        return foods.Select(f => f.Count).Sum();
    }

    public override object Part2(PuzzleInput input) {
        var foods = new List<List<string>>();
        var allergen = new Dictionary<string, List<List<string>>>();
        foreach (var line in input.GetLines()) {
            var (part1, part2) = line.Split(" (contains ");
            var ingredients = part1.Split(' ').Select(l => l.ToString()).ToList();
            foods.Add(ingredients);
            var allergens = part2[..^1].Split(", ");
            foreach (var a in allergens) {
                var name = a.ToString();
                if (!allergen.ContainsKey(name))
                    allergen[name] = [];
                allergen[name].Add(ingredients);
            }
        }
        var allResolved = new Dictionary<string, string>();
        while (true) {
            var resolved = new Dictionary<string, string>();
            foreach (var a in allergen) {
                var candidates = a.Value[0].ToArray();
                for (int i = 1; i < a.Value.Count; ++i) {
                    candidates = candidates.Intersect(a.Value[i]).ToArray();
                }
                if (candidates.Length == 1) {
                    //Console.WriteLine($"{candidates[0]} => {a.Key}");
                    resolved[a.Key] = candidates[0];
                    allResolved[a.Key] = candidates[0];
                }
            }
            if (resolved.Count == 0)
                break;
            foreach (var r in resolved)
                foreach (var food in foods) {
                    food.Remove(r.Value);
                }
            foreach (var r in resolved) {
                allergen.Remove(r.Key);
            }
        }
        var canonical = string.Join(",", allResolved.OrderBy(k => k.Key).Select(k => k.Value));
        return canonical;
    }
}
