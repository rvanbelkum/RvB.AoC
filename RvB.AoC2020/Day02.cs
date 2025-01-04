using System.Text.RegularExpressions;

namespace RvB.AoC2020;

class Day02 : AoCDay {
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

    public override object Part1(PuzzleInput input) {
        List<Item1> pwds = [];
        foreach (var line in input.GetLinesAsSpans()) {
            Match m = Regex.Match(line.ToString(), @"(\d+)-(\d+) (.): (.+)");
            pwds.Add(new Item1(
                int.Parse(m.Groups[1].Value),
                int.Parse(m.Groups[2].Value),
                m.Groups[3].Value[0],
                m.Groups[4].Value));
        }

        int valid = 0;
        foreach (var item in pwds) {
            int occ = item.pwd.Length - item.pwd.Replace(item.ch.ToString(), "").Length;
            if (occ >= item.min && occ <= item.max)
                ++valid;
        }
        return valid;
    }

    public override object Part2(PuzzleInput input) {
        List<Item2> pwds = [];
        foreach (var line in input.GetLinesAsSpans()) {
            Match m = Regex.Match(line.ToString(), @"(\d+)-(\d+) (.): (.+)");
            pwds.Add(new Item2(
                int.Parse(m.Groups[1].Value),
                int.Parse(m.Groups[2].Value),
                m.Groups[3].Value[0],
                m.Groups[4].Value));
        }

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
