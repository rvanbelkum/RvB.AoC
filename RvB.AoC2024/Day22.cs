namespace RvB.AoC2024;

public class Day22 : AoCDay {
    private static int CalcNextSecret(int secret) {
        secret ^= (secret & 0b111111111111111111) << 6;
        secret ^= secret >> 5;
        secret ^= (secret & 0b1111111111111) << 11;
        return secret;
    }

    public override object? Part1(PuzzleInput input) {
        var sum = 0L;
        foreach (var numStr in input.GetLinesAsSpans()) {
            var secret = int.Parse(numStr);
            foreach (var i in Enumerable.Range(0, 2000)) {
                secret = CalcNextSecret(secret);
            }
            sum += secret;
        }
        return sum;
    }

    public override object? Part2(PuzzleInput input) {
        var pricesBySeq = new Dictionary<int, int>();
        var priceBySeq = new HashSet<int>(2000);
        foreach (var numStr in input.GetLinesAsSpans()) {
            priceBySeq.Clear();
            var secret = int.Parse(numStr);
            var prevPrice = 1;
            var last4Seq = 0;
            for (var i = 0; i < 4; i += 1) {
                secret = CalcNextSecret(secret);
                var price = secret % 10;
                var diff = price - prevPrice;
                prevPrice = price;
                last4Seq = (last4Seq << 5) + (diff + 9);
            }
            for (var i = 0; i < 1996; i += 1) {
                secret = CalcNextSecret(secret);
                var price = secret % 10;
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
