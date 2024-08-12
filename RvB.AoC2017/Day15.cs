namespace RvB.AoC2017;

public class Day15 : AoCDay {
    const int GenAFactor = 16807;
    const int GenBFactor = 48271;

    public override object? Part1(PuzzleInput input) {
        var (genA, genB) = input.GetLinesAsSpans();
        var genAValue = long.Parse(genA.Split(' ').Last());
        var genBValue = long.Parse(genB.Split(' ').Last());

        int count = 0;
        for (int i = 0; i < 40_000_000; i += 1) {
            genAValue = (genAValue * GenAFactor) % 0x7FFFFFFF;
            genBValue = (genBValue * GenBFactor) % 0x7FFFFFFF;
            if ((genAValue & 0xFFFF) == (genBValue & 0xFFFF)) {
                count += 1;
            }
        }
        return count;
    }

    public override object? Part2(PuzzleInput input) {
        const int PairsToCompare = 5_000_000;

        var (genA, genB) = input.GetLinesAsSpans();
        var genAValue = long.Parse(genA.Split(' ').Last());
        var genBValue = long.Parse(genB.Split(' ').Last());

        Queue<long> qA = [];
        Queue<long> qB = [];
        var pairs = 0;
        int count = 0;
        while (pairs < PairsToCompare) {
            if (pairs + qA.Count < PairsToCompare) {
                genAValue = (genAValue * GenAFactor) % 0x7FFFFFFF;
                if ((genAValue & 3) == 0) {
                    if (qB.TryDequeue(out var bValue)) {
                        if ((genAValue & 0xFFFF) == (bValue & 0xFFFF)) {
                            count += 1;
                        }
                        pairs += 1;
                    } else {
                        qA.Enqueue(genAValue);
                    }
                }
            }
            if (pairs + qB.Count < PairsToCompare) {
                genBValue = (genBValue * GenBFactor) % 0x7FFFFFFF;
                if ((genBValue & 7) == 0) {
                    if (qA.TryDequeue(out var aValue)) {
                        if ((genBValue & 0xFFFF) == (aValue & 0xFFFF)) {
                            count += 1;
                        }
                        pairs += 1;
                    } else {
                        qB.Enqueue(genBValue);
                    }
                }
            }
        }
        return count;
    }
}
