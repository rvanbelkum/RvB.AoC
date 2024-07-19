using System.Collections.Generic;
using System.Diagnostics;
using System.Xml.Linq;

namespace RvB.AoC2022;

public class Day20 : AoCDay {
    static void Round(LinkedListNode<long>[] nodeArray, LinkedList<long> list) {
        for (int i = 0; i < nodeArray.Length; i++) {
            var node = nodeArray[i];
            var n = node.Value;
            if (n == 0)
                continue;
            if (n > 0) {
                node = node.Next ?? list.First;
                list.Remove(nodeArray[i]);
                n %= list.Count;
                while (n > 1) {
                    node = node.Next ?? list.First;
                    n -= 1;
                }
                list.AddAfter(node, nodeArray[i]);
            } else {
                node = node.Previous ?? list.Last;
                list.Remove(nodeArray[i]);
                n %= list.Count;
                while (n < -1) {
                    node = node.Previous ?? list.Last;
                    n += 1;
                }
                list.AddBefore(node, nodeArray[i]);
            }
        }
    }
    public override object Part1(PuzzleInput input) {
        long result = 0;

        var array = input.AsNumberArray;

        LinkedList<long> list = new();
        LinkedListNode<long> zero = null;
        LinkedListNode<long> node = null;

        var numbers = new LinkedListNode<long>[array.Length];
        int i = 0;
        foreach (var n in array) {
            if (i == 0)
                node = list.AddFirst(n);
            else
                node = list.AddAfter(node, n);
            numbers[i] = node;
            if (n == 0)
                zero = node;
            i += 1;
        }

        Round(numbers, list);

        for (int x = 1000; x <= 3000; x += 1000) {
            var f = x % numbers.Length;
            var s = zero;
            for (i = 0; i < f; i++) {
                s = s.Next ?? list.First;
            }
            Debug.WriteLine($"{f}={s.Value}");
            result += s.Value;
        }

        return result;
    }

    public override object Part2(PuzzleInput input) {
        long result = 0;

        long decryptionKey = 811_589_153;

        var array = input.AsNumberArray;

        LinkedList<long> list = new();
        LinkedListNode<long> zero = null;
        LinkedListNode<long> node = null;

        var number = new LinkedListNode<long>[array.Length];
        int i = 0;
        foreach (var n in array) {
            if (i == 0)
                node = list.AddFirst(n * decryptionKey);
            else
                node = list.AddAfter(node, n * decryptionKey);
            number[i] = node;
            if (n == 0)
                zero = node;
            i += 1;
        }

        for (var round = 0; round < 10; round++) {
            Round(number, list);
        }

        for (int x = 1000; x <= 3000; x += 1000) {
            var f = x % number.Length;
            var s = zero;
            for (i = 0; i < f; i++) {
                s = s.Next ?? list.First;
            }
            Debug.WriteLine($"{f}={s.Value}");
            result += s.Value;
        }

        return result;
    }
}
