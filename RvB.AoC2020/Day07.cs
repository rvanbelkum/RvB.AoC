using System.Text.RegularExpressions;

namespace RvB.AoC2020;

class Bag {
    public string name;
    public List<Bag> parents = [];
    public Dictionary<Bag, int> children = [];

    public Bag(string name) => this.name = name;
}

class Day07 : AoCDay {
    public override object Part1(PuzzleInput input) {
        Dictionary<string, Bag> bags = new Dictionary<string, Bag>();
        Regex re = new Regex(@"(\d+) (\w+ \w+) bags{0,1}");
        foreach (var line in input.GetLinesAsSpans()) {
            MatchCollection mc = re.Matches(line.ToString());
            var (name1, name2) = line.SplitSpan(' ');
            string bagName = $"{name1} {name2}";
            Bag bag;
            if (bags.ContainsKey(bagName)) {
                bag = bags[bagName];
            } else {
                bag = new Bag(bagName);
                bags[bagName] = bag;
            }
            foreach (Match m in mc) {
                int count = int.Parse(m.Groups[1].Value);
                string childName = m.Groups[2].Value;
                Bag childBag;
                if (bags.ContainsKey(childName))
                    childBag = bags[childName];
                else {
                    childBag = new Bag(childName);
                    bags.Add(childName, childBag);
                }
                bag.children.Add(childBag, count);
                childBag.parents.Add(bag);
            }
        }
        Bag theBag = bags["shiny gold"];
        Queue<Bag> queue = new Queue<Bag>();
        List<Bag> visited = new List<Bag>();
        queue.Enqueue(theBag);
        while (queue.Count > 0) {
            Bag bag = queue.Dequeue();
            if (!visited.Contains(bag)) {
                visited.Add(bag);
                foreach (var b in bag.parents)
                    queue.Enqueue(b);
            }
        }
        return visited.Count-1;
    }

    public override object Part2(PuzzleInput input) {
        Dictionary<string, Bag> bags = new Dictionary<string, Bag>();
        Regex re = new Regex(@"(\d+) (\w+ \w+) bags{0,1}");
        foreach (var line in input.GetLinesAsSpans()) {
            MatchCollection mc = re.Matches(line.ToString());
            var (name1, name2) = line.SplitSpan(' ');
            string bagName = $"{name1} {name2}";
            Bag bag;
            if (bags.ContainsKey(bagName)) {
                bag = bags[bagName];
            } else {
                bag = new Bag(bagName);
                bags[bagName] = bag;
            }
            foreach (Match m in mc) {
                int count = int.Parse(m.Groups[1].Value);
                string childName = m.Groups[2].Value;
                Bag childBag;
                if (bags.ContainsKey(childName))
                    childBag = bags[childName];
                else {
                    childBag = new Bag(childName);
                    bags.Add(childName, childBag);
                }
                bag.children.Add(childBag, count);
                childBag.parents.Add(bag);
            }
        }
        Bag theBag = bags["shiny gold"];
        Queue<Bag> queue = new Queue<Bag>();
        queue.Enqueue(theBag);
        int totalCount = 0;
        while (queue.Count > 0) {
            Bag bag = queue.Dequeue();
            foreach (var b in bag.children) {
                for (var i = 0; i < b.Value; ++i) {
                    queue.Enqueue(b.Key);
                    totalCount++;
                }
            }
        }
        return totalCount;
    }
}
