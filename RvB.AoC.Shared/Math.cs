using System.Numerics;

namespace RvB.AoC.Shared;

public static class MathEx {
    public static T Min<T>(params T[] values) where T : INumber<T> {
        if (values == null || values.Length == 0)
            throw new ArgumentNullException(nameof(values));
        var min = values[0];
        for (var i = 1; i < values.Length; i++) {
            min = T.Min(min, values[i]);
        }
        return min;
    }

    public static T Max<T>(params T[] values) where T : INumber<T> {
        if (values == null || values.Length == 0)
            throw new ArgumentNullException(nameof(values));
        var max = values[0];
        for (var i = 1; i < values.Length; i++) {
            max = T.Max(max, values[i]);
        }
        return max;
    }

    public static T Modulo<T>(this T number, T divisor) where T : INumber<T> {
        var m = number % divisor;
        if (m.CompareTo(T.Zero) < 0)
            return m + divisor;
        return m;
    }

    public static T GCD<T>(T a, T b) where T : INumber<T> {
        while (b != T.Zero) {
            (a, b) = (b, a % b);
        }
        return a;
    }

    public static T LCM<T>(T a, T b) where T : INumber<T> {
        return (a * b) / GCD(a, b);
    }

    public static T InverseModulo<T>(T a, T m) where T : INumber<T> {
        T m0 = m, q;
        T x0 = T.Zero, x1 = T.One;

        if (m == T.One)
            return T.Zero;

        // Apply extended Euclid's Algorithm
        while (a > T.One) {
            // q is quotient
            q = a / m;
            (a, m) = (m, a % m);
            (x0, x1) = (x1 - q * x0, x0);
        }
        // Make sure x1 is positive  
        if (x1 < T.Zero)
            x1 += m0;
        return x1;
    }

    /// <summary>
    /// Implementation of the Chinese Remainder Theorem algorithm
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="pairs"></param>
    /// <returns></returns>
    public static T ChineseRemainderTheorem<T>(ReadOnlySpan<(T Divisor, T Remainder)> pairs) where T : INumber<T> {
        // Compute product of all numbers  
        T prod = T.MultiplicativeIdentity;
        for (var i = 0; i < pairs.Length; i++)
            prod *= pairs[i].Divisor;

        // Initialize result  
        T result = T.Zero;

        // Apply above formula  
        for (int i = 0; i < pairs.Length; i++) {
            var pp = prod / pairs[i].Divisor;
            result += pairs[i].Remainder * InverseModulo(pp, pairs[i].Divisor) * pp;
        }
        return result % prod;
    }

    /// <summary>
    /// Get the integer factors of <paramref name="n"/> including <typeparamref name="T"/>.One and n.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="n"></param>
    /// <returns></returns>
    public static IEnumerable<T> GetFactors<T>(T n) where T : IBinaryInteger<T> {
        return GetFactors(n, false);
    }

    /// <summary>
    /// Get the integer factors of <paramref name="n"/> excluding <typeparamref name="T"/>.One and n.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="n"></param>
    /// <returns></returns>
    public static IEnumerable<T> GetProperFactors<T>(T n) where T : IBinaryInteger<T> {
        return GetFactors(n, true);
    }

    /// <summary>
    /// Get the factor count of <paramref name="n"/> including <typeparamref name="T"/>.One and n.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="n"></param>
    /// <returns></returns>
    public static int GetFactorCount<T>(T n) where T : IBinaryInteger<T> {
        return GetFactorCount(n, false);
    }

    /// <summary>
    /// Get the factor count of <paramref name="n"/> excluding <typeparamref name="T"/>.One and n.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="n"></param>
    /// <returns></returns>
    public static int GetProperFactorCount<T>(T n) where T : IBinaryInteger<T> {
        return GetFactorCount(n, true);
    }

    private static IEnumerable<T> GetFactors<T>(T n, bool proper) where T : IBinaryInteger<T> {
        n = T.Abs(n);
        if (n == T.Zero)
            yield break;
        if (n == T.One) {
            yield return T.One;
            yield break;
        }
        if (!proper)
            yield return T.One;
        var factors = new List<T>();
        T i = T.One;
        i++;
        while (i * i <= n) {
            var (d, r) = T.DivRem(n, i);
            if (r == T.Zero) {
                yield return i;
                if (d != i)
                    factors.Add(d);
            }
            i++;
        }
        for (int j = factors.Count - 1; j >= 0; --j)
            yield return factors[j];
        if (!proper)
            yield return n;
    }

    private static int GetFactorCount<T>(T n, bool proper) where T : IBinaryInteger<T> {
        n = T.Abs(n);
        if (n == T.Zero)
            return 0;
        if (n == T.One)
            return 1;
        int factors = 0;
        T i = T.One;
        i++;
        while (i * i <= n) {
            var (d, r) = T.DivRem(n, i);
            if (r == T.Zero) {
                factors += 1;
                if (d != i)
                    factors += 1;
            }
            i++;
        }
        if (!proper)
            factors += 2;
        return factors;
    }
}
