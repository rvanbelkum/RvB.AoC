namespace RvB.AoC2020;

class Day09 : AoCDay {
    public override object Part1(PuzzleInput input) {
        const int preamble = 25;

        List<long> numbers = [];
        foreach (var number in input.GetLinesAsSpans()) {
            numbers.Add(long.Parse(number));
        }
        long result = 0;
        for (int i = preamble; i < numbers.Count; ++i) {
            bool valid = false;
            long number = numbers[i];
            for (int j = i - preamble; j < i; ++j) {
                for (int k = j + 1; k < i; ++k) {
                    if (numbers[j] + numbers[k] == number) {
                        valid = true;
                        break;
                    }
                }
                if (valid)
                    break;
            }
            if (!valid) {
                result = number;
                break;
            }
        }
        return result;
    }

    public override object Part2(PuzzleInput input) {
        long invalidNr = 2089807806; // From Part 1

        List<long> numbers = [];
        foreach (var number in input.GetLinesAsSpans()) {
            numbers.Add(long.Parse(number));
        }
        List<long> range = [];
        long result = 0;
        long sum = 0;
        for (int i = 0; i < numbers.Count; ++i) {
            sum += numbers[i];
            range.Add(numbers[i]);
            while (sum > invalidNr && range.Count > 0) {
                sum -= range[0];
                range.RemoveAt(0);
            }
            if (sum == invalidNr && range.Count > 1) {
                // Done
                range.Sort();
                result = range[0] + range[^1];
                break;
            }
        }
        return result;
    }
}
