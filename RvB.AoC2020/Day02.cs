using System.Text.RegularExpressions;

namespace RvB.AoC2020;

class Item1 {
    public int min;
    public int max;
    public char ch;
    public string pwd;

    public Item1(int min, int max, char ch, string pwd) {
        this.min = min;
        this.max = max;
        this.ch = ch;
        this.pwd = pwd;
    }
}

class Item2 {
    public int pos1;
    public int pos2;
    public char ch;
    public string pwd;

    public Item2(int pos1, int pos2, char ch, string pwd) {
        this.pos1 = pos1;
        this.pos2 = pos2;
        this.ch = ch;
        this.pwd = pwd;
    }
}

class Day02 : AoCDay {
    public override object Part1(PuzzleInput input) {
        Item1[] pwds = input.AsLineArray.Select(e => {
            Match m = Regex.Match(e, @"(\d+)-(\d+) (.): (.+)");
            return new Item1(
                int.Parse(m.Groups[1].Value),
                int.Parse(m.Groups[2].Value),
                m.Groups[3].Value[0],
                m.Groups[4].Value);
        }).ToArray();

        int valid = 0;
        foreach (var item in pwds) {
            int occ = item.pwd.Length - item.pwd.Replace(item.ch.ToString(), "").Length;
            if (occ >= item.min && occ <= item.max)
                ++valid;
        }
        return valid;
    }

    public override object Part2(PuzzleInput input) {
        Item2[] pwds = input.AsLineArray.Select(e => {
            Match m = Regex.Match(e, @"(\d+)-(\d+) (.): (.+)");
            return new Item2(
                int.Parse(m.Groups[1].Value),
                int.Parse(m.Groups[2].Value),
                m.Groups[3].Value[0],
                m.Groups[4].Value);
        }).ToArray();

        int valid = 0;
        foreach (var item in pwds) {
            if (item.pwd[item.pos1 - 1] == item.ch && item.pwd[item.pos2 - 1] != item.ch) {
                valid++;
            } else if (item.pwd[item.pos1 - 1] != item.ch && item.pwd[item.pos2 - 1] == item.ch) {
                valid++;
            }
        }
        return valid;
    }
}
