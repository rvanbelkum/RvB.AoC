namespace RvB.AoC2015;

public class Day24 : AoCDay {
    private static IEnumerable<List<int>> EnumerateSubsets(bool[,] dp, int[] set, int i, int sum, List<int> p) {
        if (i == 0 && sum == set[i]) {
            p.Add(set[i]);
            yield return p;
            p.Remove(set[i]);
        } else if (i == 0 && sum == 0) {
            yield return p;
        } else {
            // If given sum can be achieved after ignoring current element.
            if (dp[i - 1, sum]) {
                foreach (var ss in EnumerateSubsets(dp, set, i - 1, sum, p)) {
                    yield return ss;
                }
            }
            // If given sum can be achieved after considering current element.
            if (sum >= set[i] && dp[i - 1, sum - set[i]]) {
                p.Add(set[i]);
                foreach (var ss in EnumerateSubsets(dp, set, i - 1, sum - set[i], p)) {
                    yield return ss;
                }
                p.Remove(set[i]);
            }
        }
    }

    static IEnumerable<List<int>> EnumerateSubsets(int[] set, int sum) {
        var n = set.Length;
        if (n == 0 || sum < 0)
            yield break;

        // The state dp[i][j] == there exists a subset of elements from set[0 ... i] with sum == sum. 
        // Sum 0 can always be achieved with 0 elements
        var dp = new bool[n, sum + 1];
        for (int i = 0; i < n; ++i) {
            dp[i, 0] = true;
        }

        // Sum arr[0] can be achieved with single element
        if (set[0] <= sum)
            dp[0, set[0]] = true;

        // Fill rest of the entries in dp[][]
        for (int i = 1; i < n; ++i) {
            for (int j = 0; j < sum + 1; ++j) {
                dp[i, j] = (set[i] <= j) ? (dp[i - 1, j] || dp[i - 1, j - set[i]]) : dp[i - 1, j];
            }
        }
        if (!dp[n - 1, sum]) {
            throw new Exception($"There are no subsets with sum {sum}.");
        }

        // Now recursively traverse dp[][] to find all paths from dp[n-1][sum]
        foreach (var ss in EnumerateSubsets(dp, set, n - 1, sum, [])) {
            yield return ss;
        }
    }

    public override object? Part1(PuzzleInput input) {
        var packages = input.GetLines().Reverse().Select(l => int.Parse(l)).ToArray();
        var groupSize = packages.Sum() / 3;

        var minSize = int.MaxValue;
        var minQE = 0L;
        foreach (var ss in EnumerateSubsets(packages, groupSize)) {
            if (ss.Count <= minSize) {
                long prod = 1;
                ss.ForEach(s => prod *= s);
                if (ss.Count < minSize || prod < minQE) {
                    minQE = prod;
                    minSize = ss.Count;
                }
            }
        }
        return minQE;
    }

    public override object? Part2(PuzzleInput input) {
        var packages = input.GetLines().Reverse().Select(l => int.Parse(l)).ToArray();
        var groupSize = packages.Sum() / 4;

        var minSize = int.MaxValue;
        var minQE = 0L;
        foreach (var ss in EnumerateSubsets(packages, groupSize)) {
            if (ss.Count <= minSize) {
                long prod = 1;
                ss.ForEach(s => prod *= s);
                if (ss.Count < minSize || prod < minQE) {
                    minQE = prod;
                    minSize = ss.Count;
                }
            }
        }
        return minQE;
    }
}
