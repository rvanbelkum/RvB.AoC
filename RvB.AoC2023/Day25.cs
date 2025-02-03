namespace RvB.AoC2023;

public class Day25 : AoCDay {
    class Node {
        public List<Node> Children = [];
        public bool Used = false;
        public bool Visited = false;
    }

    private static List<Node> CreateNodeList(PuzzleInput input) {
        var nodeList = new List<Node>();
        var nodesByName = new Dictionary<string, Node>();
        foreach (var line in input.GetLines()) {
            var (c1, part1) = line.SplitSpan(": ");
            var c1Name = c1.ToString();
            if (!nodesByName.TryGetValue(c1Name, out var parentNode)) {
                parentNode = new Node();
                nodesByName.Add(c1Name, parentNode);
                nodeList.Add(parentNode);
            }
            foreach (var other in part1.SplitSpan(' ')) {
                var otherName = other.ToString();
                if (!nodesByName.TryGetValue(otherName, out var childNode)) {
                    childNode = new Node();
                    nodesByName.Add(otherName, childNode);
                    nodeList.Add(childNode);
                }
                childNode.Children.Add(parentNode);
                parentNode.Children.Add(childNode);
            }
        }
        return nodeList;
    }

    private static void UpdateUsed(List<Node> path) {
        foreach (var node in path) {
            node.Used = true;
        }
    }

    private static void ResetUsed(List<Node> nodeList) {
        foreach (var node in nodeList) {
            node.Used = false;
        }
    }

    private static void ResetVisited(List<Node> nodeList) {
        foreach (var node in nodeList) {
            node.Visited = false;
        }
    }

    private static bool IsPartOfSameGroup(List<Node> nodeList, Node source, Node target) {
        ResetUsed(nodeList);
        source.Used = true;

        var connections = 0;
        foreach (var child in source.Children) {
            if (connections > 3) {
                break;
            }
            if (child == target) {
                connections += 1;
                continue;
            }
            var path = GetConnectedNodes(nodeList, target, child);
            if (path != null) {
                connections += 1;
                UpdateUsed(path);
            }
        }
        if (connections > 3) {
            return true;
        } else {
            return false;
        }
    }

    private static List<Node>? GetConnectedNodes(List<Node> nodeList, Node target, Node root) {
        ResetVisited(nodeList);
        root.Visited = true;

        var paths = new Queue<List<Node>>();
        paths.Enqueue([root]);

        while (paths.TryDequeue(out var path)) {
            var lastInPath = path[^1];
            foreach (var child in lastInPath.Children) {
                if (target == child) {
                    return path;
                }
                if (child.Visited || child.Used) {
                    continue;
                }
                child.Visited = true;

                List<Node> newPath = new(path) {
                    child
                };
                paths.Enqueue(newPath);
            }
        }
        return null;
    }

    public override object Part1(PuzzleInput input) {
        var nodeList = CreateNodeList(input);
        var master = nodeList[0];
        nodeList.Remove(master);

        int countGroupA = 1;
        int countGroupB = 0;
        foreach (var node in nodeList) {
            if (IsPartOfSameGroup(nodeList, master, node)) {
                countGroupA += 1;
            } else {
                countGroupB += 1;
            }
        }
        var result = countGroupA * countGroupB;
        return result;
    }

    public override object Part2(PuzzleInput input) {
        long result = 0;

        return result;
    }
}
