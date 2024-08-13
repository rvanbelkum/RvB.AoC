using System.Collections.Generic;
using System.Xml.Linq;

namespace RvB.AoC2017;

public class Day17 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var stepCount = int.Parse(input.Text);
        var list = new LinkedList<int>();
        var node = list.AddFirst(0);
        var n = 1;
        while (n <= 2017) {
            for (var i = 0; i < stepCount; ++i) {
                node = node.Next;
                if (node is null)
                    node = list.First!;
            }
            node = list.AddAfter(node, n);
            n += 1;
        }
        return node.Next!.Value;
    }

    public override object? Part2(PuzzleInput input) {
        var stepCount = int.Parse(input.Text);
        var n = 1;
        var index = 0;
        var result = 0;
        while (n <= 50_000_000) {
            index = (index + stepCount) + 1;
            if (index >= n) {
                index -= n;
                if (index == 1)
                    result = n;
            }
            n += 1;
        }
        return result;
    }
}
