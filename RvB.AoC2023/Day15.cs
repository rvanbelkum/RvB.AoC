namespace RvB.AoC2023;

public class Day15 : AoCDay {
    static int Hash(ReadOnlySpan<char> text) {
        int hash = 0;
        foreach (var c in text) {
            hash += c;
            hash *= 17;
            hash %= 256;
        }
        return hash;
    }

    public override object Part1(PuzzleInput input) {
        long result = 0;

        var instructions = input.AsStringRange();
        foreach (var instruction in instructions.Split(",")) {
            result += Hash(instruction);
        }
        return result;
    }

    class Lens {
        public bool Boxed { get; set; }
        public int FocalLength { get; set; }
    }

    public override object Part2(PuzzleInput input) {
        long result = 0;

        Dictionary<string, Lens> lenses = [];
        var boxes = new LinkedList<Lens>[256];
        for (int i = 0; i < 256; ++i) {
            boxes[i] = new();
        }

        var instructions = input.AsStringRange();
        foreach (var instruction in instructions.Split(",")) {
            var (lbl, value) = instruction.SplitAny(["=", "-"]);
            var label = lbl.ToString();
            var box = Hash(label);
            if (value.Length == 0) {
                // Remove
                if (lenses.TryGetValue(label, out var lens)) {
                    boxes[box].Remove(lens);
                    lens.Boxed = false;
                }
            } else {
                // Add
                var focalLength = int.Parse(value);
                if (!lenses.TryGetValue(label, out var lens)) {
                    lens = new() { FocalLength = focalLength, Boxed = false };
                    lenses[label] = lens;
                } else {
                    lens.FocalLength = focalLength;
                }
                if (!lens.Boxed) {
                    boxes[box].AddLast(lens);
                    lens.Boxed = true;
                }
            }
        }

        for (int i = 0; i < 256; ++i) {
            int j = 1;
            foreach (var lens in boxes[i]) {
                result += (i + 1) * j++ * lens.FocalLength;
            }
        }

        return result;
    }
}
