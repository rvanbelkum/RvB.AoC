using System;

namespace RvB.AoC2024;

public class Day22 : AoCDay {
    private static long CalcNextSecret(long secret) {
        secret ^= secret * 64;
        secret %= 16777216;
        secret ^= secret / 32;
        secret %= 16777216;
        secret ^= secret * 2048;
        secret %= 16777216;
        return secret;
    }

    public override object? Part1(PuzzleInput input) {
        var sum = 0L;
        foreach (var numStr in input.GetLinesAsSpans()) {
            var secret = long.Parse(numStr);
            foreach (var i in Enumerable.Range(0, 2000)) {
                secret = CalcNextSecret(secret);
            }
            sum += secret;
        }
        return sum;
    }

    public override object? Part2(PuzzleInput input) {
        var pricesBySeq = new Dictionary<int, int>();
        foreach (var numStr in input.GetLinesAsSpans()) {
            var secret = long.Parse(numStr);
            var prevPrice = 1;
            var last4Seq = 0;
            var priceBySeq = new HashSet<int>();
            foreach (var i in Enumerable.Range(0, 4)) {
                secret = CalcNextSecret(secret);
                var price = (int)(secret % 10);
                var diff = price - prevPrice;
                prevPrice = price;
                last4Seq = (last4Seq << 5) + (diff + 9);
            }
            foreach (var i in Enumerable.Range(0, 1996)) {
                secret = CalcNextSecret(secret);
                var price = (int)(secret % 10);
                var diff = price - prevPrice;
                prevPrice = price;
                last4Seq = (last4Seq << 5) + (diff + 9);
                last4Seq &= 0xFFFFF;
                if (priceBySeq.Add(last4Seq)) {
                    pricesBySeq.AddOrUpdate(last4Seq, price);
                }
            }
        }
        return pricesBySeq.Max(k => k.Value);
    }
}
