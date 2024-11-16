using System.Data;

namespace RvB.AoC2019;

public class Day14 : AoCDay {
    class MaterialOutputRule {
        public MaterialOutputRule(string name) => Name = name;

        public MaterialOutputRule(string name, int quantity) {
            Name = name;
            Quantity = quantity;
        }

        public string Name { get; set; }

        public int Level { get; set; }

        public int Quantity { get; set; } = 0;

        public List<(MaterialOutputRule Material, int Quantity)> Inputs { get; set; } = [];

        public override string ToString() => $"{string.Join(", ", Inputs.Select(i => $"{i.Quantity} {i.Material.Name}"))} => {Quantity} {Name} (Level: {Level})";
    }

    private long CalculateOreNeeded(MaterialOutputRule start, long startNeeded, MaterialOutputRule end) {
        var level = 0;
        Dictionary<MaterialOutputRule, long> toProcess = new() {
            [start] = startNeeded
        };
        while (toProcess.Count > 0) {
            var levelMaterials = toProcess.Where(m => m.Key.Level == level).Select(m => m).ToArray();
            if (levelMaterials.Any(m => m.Key == end)) {
                break;
            }
            foreach (var (rule, required) in levelMaterials) {
                if (rule == end)
                    return required;
                var (needed, remainder) = Math.DivRem(required, rule.Quantity);
                if (remainder > 0)
                    needed += 1;
                foreach (var (input, req) in rule.Inputs) {
                    if (toProcess.ContainsKey(input)) {
                        toProcess[input] += req * needed;
                    } else {
                        toProcess[input] = req * needed;
                    }
                }
            }
            level += 1;
        }
        return toProcess[end];
    }

    private Dictionary<string, MaterialOutputRule> LoadMaterialRules(PuzzleInput input) {
        //9 VMDT, 5 CZNMG, 3 CPXDX, 1 MVGN, 8 VSMTK, 2 SGRXC, 1 MNBK, 8 LGWM => 7 GXSD
        Dictionary<string, MaterialOutputRule> materials = [];
        foreach (var line in input.GetLinesAsSpans()) {
            var (matInputs, matOutput) = line.SplitSpan(" => ");
            var (outputQuantity, matOutputName) = matOutput.SplitSpan(" ");
            var outputName = matOutputName.ToString();
            if (!materials.TryGetValue(outputName, out var outputMaterial)) {
                outputMaterial = new(outputName, int.Parse(outputQuantity));
                materials[outputName] = outputMaterial;
            } else {
                outputMaterial.Quantity = int.Parse(outputQuantity);
            }
            foreach (var matInput in matInputs.SplitSpan(", ")) {
                var (inputQuantity, matInputName) = matInput.SplitSpan(" ");
                var inputName = matInputName.ToString();
                if (!materials.TryGetValue(inputName, out var inputMaterial)) {
                    inputMaterial = new(inputName);
                    materials[inputName] = inputMaterial;
                }
                outputMaterial.Inputs.Add((inputMaterial, int.Parse(inputQuantity)));
            }
        }
        var start = materials["FUEL"];
        HashSet<MaterialOutputRule> todo = [start];
        start.Level = 0;
        while (todo.Count > 0) {
            var item = todo.First();
            todo.Remove(item);
            foreach (var (matInput, _) in item.Inputs) {
                if (matInput.Level < item.Level + 1) {
                    matInput.Level = item.Level + 1;
                    todo.Add(matInput);
                }
            }
        }
        return materials;
    }

    public override object? Part1(PuzzleInput input) {
        var materials = LoadMaterialRules(input);
        return CalculateOreNeeded(materials["FUEL"], 1, materials["ORE"]);
    }

    public override object? Part2(PuzzleInput input) {
        var materials = LoadMaterialRules(input);
        var start = materials["FUEL"];
        var end = materials["ORE"];

        var fuelNeeded = 1L;
        while (CalculateOreNeeded(start, fuelNeeded, end) <= 1_000_000_000_000) {
            fuelNeeded <<= 1;
        }
        var hi = fuelNeeded;
        var lo = fuelNeeded >> 1;
        while (hi - lo > 1) {
            var mid = (hi + lo) / 2;
            if (CalculateOreNeeded(start, mid, end) <= 1_000_000_000_000) {
                lo = mid;
            } else {
                hi = mid;
            }
        }
        return lo;
    }
}
