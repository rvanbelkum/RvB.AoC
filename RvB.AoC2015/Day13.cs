using RvB.Collections;

namespace RvB.AoC2015;

public class Day13 : AoCDay {
    private int MaximizeHappiness(PuzzleInput input, int personCount) {
        Dictionary<string, int> personId = [];
        var happinessMap = new int[personCount, personCount];
        foreach (var item in input.GetLinesAsSpans()) {
            var split = item.Split(' ');
            var (p1, _, lossGain, amount) = split;
            var p2 = split.Last()[..^1];
            var p1id = GetPersonId(p1.ToString());
            var p2id = GetPersonId(p2.ToString());
            var amountNr = int.Parse(amount);
            if (lossGain.SequenceEqual("lose")) {
                amountNr = -amountNr;
            }
            happinessMap[p1id, p2id] = amountNr;
        }
        int maxHappiness = int.MinValue;
        foreach (var subset in SetsV2.SubsetsOrderSensitive(Enumerable.Range(0, personCount), personCount)) {
            var happiness = 0;
            for (int i = 1; i < subset.Length; i += 1) {
                happiness += happinessMap[subset[i - 1], subset[i]];
                happiness += happinessMap[subset[i], subset[i - 1]];
            }
            happiness += happinessMap[subset[^1], subset[0]];
            happiness += happinessMap[subset[0], subset[^1]];
            if (happiness > maxHappiness) {
                maxHappiness = happiness;
            }
        }
        return maxHappiness;

        int GetPersonId(string name) {
            if (!personId.TryGetValue(name, out var d)) {
                d = personId.Count;
                personId.Add(name, d);
            }
            return d;
        }
    }

    public override object? Part1(PuzzleInput input) {
        return MaximizeHappiness(input, 8);
    }

    public override object? Part2(PuzzleInput input) {
        return MaximizeHappiness(input, 9);
    }
}
