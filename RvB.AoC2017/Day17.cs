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
        const int Rounds = 50_000_000;

        var stepCount = int.Parse(input.Text);
        var n = 1;
        var index = 0;
        var result = 0;
        while (n <= 4 * stepCount) {
            index = (index + stepCount) % n + 1;
            if (index == 1)
                result = n;
            n += 1;
        }
        while (n <= 50_000_000) {
            var dn = (n - index) / (stepCount + 1);
            index += (stepCount + 1) * dn;
            n += dn;
            index = (index + stepCount) % n + 1;
            if (index == 1) {
                if (n <= 50_000_000) {
                    result = n;
                }
            }
            n += 1;
        }
        return result;
    }
}
