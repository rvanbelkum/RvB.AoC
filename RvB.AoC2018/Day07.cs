namespace RvB.AoC2018;

class Day07 : AoCDay {
    class Node {
        public char Name;
        public List<Node> prev = [];
        public List<Node> next = [];
        public Node(char name) {
            Name = name;
        }
    }

    public override object Part1(PuzzleInput input) {
        var nodes = new Dictionary<char, Node>();
        foreach (string line in input.AsLineArray) {
            //Step F must be finished before step E can begin.
            char stepBefore = line[5];
            char stepAfter = line[36];
            Node nodeBefore, nodeAfter;
            if (!nodes.ContainsKey(stepBefore)) {
                nodeBefore = new Node(stepBefore);
                nodes.Add(stepBefore, nodeBefore);
            } else {
                nodeBefore = nodes[stepBefore];
            }
            if (!nodes.ContainsKey(stepAfter)) {
                nodeAfter = new Node(stepAfter);
                nodes.Add(stepAfter, nodeAfter);
            } else {
                nodeAfter = nodes[stepAfter];
            }
            nodeBefore.next.Add(nodeAfter);
            nodeAfter.prev.Add(nodeBefore);
        }
        string sequence = "";
        while (nodes.Count > 0) {
            char nodeFound = char.MaxValue;
            foreach (char name in nodes.Keys) {
                if (nodes[name].prev.Count == 0 && name < nodeFound) {
                    nodeFound = name;
                }
            }
            sequence += nodeFound;
            nodes.Remove(nodeFound, out var node);
            foreach (char name in nodes.Keys) {
                nodes[name].prev.Remove(node);
            }
        }
        return sequence;
    }

    class Worker {
        public Node Node;
        public int TimeToGo;
        public Worker(Node node) {
            Node = node;
            TimeToGo = 0;
        }
    }
    public override object Part2(PuzzleInput input) {
        var nodes = new Dictionary<char, Node>();
        foreach (string line in input.AsLineArray) {
            //Step F must be finished before step E can begin.
            char stepBefore = line[5];
            char stepAfter = line[36];
            Node nodeBefore, nodeAfter;
            if (!nodes.ContainsKey(stepBefore)) {
                nodeBefore = new Node(stepBefore);
                nodes.Add(stepBefore, nodeBefore);
            } else {
                nodeBefore = nodes[stepBefore];
            }
            if (!nodes.ContainsKey(stepAfter)) {
                nodeAfter = new Node(stepAfter);
                nodes.Add(stepAfter, nodeAfter);
            } else {
                nodeAfter = nodes[stepAfter];
            }
            nodeBefore.next.Add(nodeAfter);
            nodeAfter.prev.Add(nodeBefore);
        }
        int freeCount = 5;
        var busy = new List<Worker>();

        int time = 0;
        while (nodes.Count > 0) {
            do {
                char nodeFound = char.MaxValue;
                foreach (char name in nodes.Keys) {
                    if (nodes[name].prev.Count == 0 && name < nodeFound) {
                        nodeFound = name;
                    }
                }
                if (nodeFound == char.MaxValue)
                    break;
                nodes.Remove(nodeFound, out var node);
                var worker = new Worker(node);
                freeCount--;
                worker.TimeToGo = nodeFound - 'A' + 61;
                busy.Add(worker);
            } while (freeCount > 0);

            bool ready = false;
            while (!ready) {
                time++;
                int w = 0;
                while (w < busy.Count) {
                    busy[w].TimeToGo--;
                    if (busy[w].TimeToGo == 0) {
                        var node = busy[w].Node;
                        busy.RemoveAt(w);
                        freeCount++;
                        foreach (char name in nodes.Keys) {
                            nodes[name].prev.Remove(node);
                        }
                        ready = true;
                    } else {
                        w++;
                    }
                }
            }
        }
        return time;
    }
}
