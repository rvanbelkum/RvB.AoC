namespace RvB.AoC2024;

public class Day05 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var (section1, section2) = input.AsSections();
        var beforeRules = new Dictionary<int, List<int>>();
        foreach (var rule in section1) {
            rule.SplitSpan('|').TryTake(out int before, out int after);
            beforeRules.AddOrUpdate(before, after);
        }
        var sum = 0;
        foreach (var print in section2) {
            var pages = print.SplitSpan(',').ToNumberArray<int>();
            var ok = true;
            for (var p1 = 0; p1 < pages.Length - 1 && ok; p1++) {
                for (var p2 = p1 + 1; p2 < pages.Length; p2++) {
                    if (beforeRules.TryGetValue(pages[p2], out var before) && before.Contains(pages[p1])) {
                        ok = false;
                        break;
                    }
                }
            }
            if (ok) {
                sum += pages[pages.Length / 2];
            }
        }
        return sum;
    }

    public override object? Part2(PuzzleInput input) {
        var (section1, section2) = input.AsSections();
        var beforeRules = new Dictionary<int, List<int>>();
        foreach (var rule in section1) {
            rule.SplitSpan('|').TryTake(out int before, out int after);
            beforeRules.AddOrUpdate(before, after);
        }
        var sum = 0;
        foreach (var print in section2) {
            var pages = print.SplitSpan(',').ToNumberList<int>();
            var ok = true;
            for (var p1 = 0; p1 < pages.Count - 1 && ok; p1++) {
                for (var p2 = p1 + 1; p2 < pages.Count; p2++) {
                    if (beforeRules.TryGetValue(pages[p2], out var before) && before.Contains(pages[p1])) {
                        ok = false;
                        break;
                    }
                }
            }
            if (!ok) {
                var newPages = new List<int>();
                while (pages.Count > 0) {
                    var nextPage = 0;
                    foreach (var page in pages) {
                        if (!beforeRules.TryGetValue(page, out var after) || after.All(p => !pages.Contains(p))) {
                            nextPage = page;
                        }
                    }
                    newPages.Add(nextPage);
                    pages.Remove(nextPage);
                }
                sum += newPages[newPages.Count / 2];
            }
        }
        return sum;
    }
}
