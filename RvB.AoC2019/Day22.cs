namespace RvB.AoC2019;

public class Day22 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        /*
         * Given stack size N:
         * New Location of an element i
         *   New stack     => i' = N - i - 1
         *   Cut n (n > 0) => i' = i + N - n if i < n
         *                    i' = i - n     if i >= n
         *   Cut n (n < 0) = Cut N + n
         *   Increment n   => i' = (i * n) % N
         */
        const int CardCount = 10_007;
        var position = 2019;
        foreach (var line in input.GetLinesAsSpans()) {
            if (line.StartsWith("cut")) {
                var cutSize = int.Parse(line[4..]);
                if (cutSize < 0) {
                    cutSize += CardCount;
                }
                if (position < cutSize) {
                    position += CardCount - cutSize;
                } else {
                    position -= cutSize;
                }
            } else if (line.StartsWith("deal with")) {
                var (_, i) = line.Split("increment ");
                var increment = int.Parse(i);
                position = (position * increment) % CardCount;
            } else {
                position = CardCount - position - 1;
            }
        }
        return position;
    }

    //https://en.wikipedia.org/wiki/Extended_Euclidean_algorithm#Computing_multiplicative_inverses_in_modular_structures
    private static long MultiplicativeInverse(long a, long n) {
        Int128 t = 0L;
        Int128 newt = 1L;
        Int128 r = n;
        Int128 newr = a;

        while (newr != 0) {
            Int128 quotient = r / newr;
            (t, newt) = (newt, t - quotient * newt);
            (r, newr) = (newr, r - quotient * newr);
        }
        if (r > 1)
            throw new ArgumentException("a is not invertible");
        if (t < 0)
            t += n;
        return long.CreateChecked(t);
    }

    private static long ModularPow(long @base, long exp, long modulus) {
        if (modulus == 1) {
            return 0;
        }
        Int128 res = 1;
        Int128 b = @base;
        b %= modulus;
        while (exp > 0) {
            if ((exp & 1) == 1) {
                res = (res * b) % modulus;
            }
            exp >>= 1;
            b = (b * b) % modulus;
        }
        return long.CreateChecked(res);
    }

    public override object? Part2(PuzzleInput input) {
        const long CardCount = 119_315_717_514_047;
        const long ShuffleCount = 101_741_582_076_661;

        long position = 2020;

        long mul = 1;
        long add = 0;

        // p(0) = position
        // p(n) = mul * p(n-1) + add
        // Explanation:
        // m = multiplier
        // a = addition
        // f(0) = p + 0
        // f(1) = (p) * m + a = pm + a
        // f(2) = (pm + a) * m + a = pm^2 + am + a
        // f(3) = (pm^2 + am + a) * m + a = pm^3 + am^2 + am + a
        // f(4) = (pm^3 + am^2 + am + a) * m + a = pm^4 + am^3 + am^2 + am + a
        //
        // It can also be rewritten as:
        // f(x) = pm^x + g(x)
        // g(0) = 0
        // g(x) = mg(x - 1) + a
        // Where g is a linear non-homogenous recurrence, which can be rewritten as:
        // g(x) = (am^x - a) / (m - 1)
        //
        // Consequently, calculating all repetitions can be done using:
        // f(x) = pm^x + (am^x - a) / (m - 1)

        foreach (var line in input.AsLineArray.Reverse()) {
            if (line.StartsWith("cut")) {
                var cutSize = long.Parse(line.AsSpan()[4..]);
                CutReverse(cutSize);
            } else if (line.StartsWith("deal with")) {
                var parts = line.Split("increment ");
                var increment = long.Parse(parts[1]);
                IncrementReverse(increment);
            } else {
                NewStackReverse();
            }
        }

        Int128 mx = ModularPow(mul, ShuffleCount, CardCount);
        var pmx = (position * mx) % CardCount;
        var amx = (add * mx) % CardCount;
        Int128 inv = MultiplicativeInverse(mul - 1, CardCount);
        var res = (pmx + (amx - add) * inv) % CardCount;
        if (res < 0) {
            res += CardCount;
        }
        return res;

        void CutReverse(long cutSize) {
            add = (add + ((cutSize < 0) ? CardCount + cutSize : cutSize)) % CardCount;
            if (cutSize < 0) {
                cutSize += CardCount;
            }
        }
        void NewStackReverse() {
            add += 1;
            Int128 x = CardCount - 1;
            mul = (long)(mul * x % CardCount);
            add = (long)(add * x % CardCount);
        }
        void IncrementReverse(long increment) {
            Int128 x = MultiplicativeInverse(increment, CardCount);
            mul = (long)(mul * x % CardCount);
            add = (long)(add * x % CardCount);
        }
    }
}
