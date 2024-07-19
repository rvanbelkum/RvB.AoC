using System.Numerics;

namespace RvB.AoC.Shared;

public static class DictionaryExtension {
    public static void AddOrUpdate<T, U>(this Dictionary<T, U> dict, T key, U value) where U : INumber<U> where T : notnull {
        if (!dict.ContainsKey(key)) {
            dict[key] = value;
        } else {
            dict[key] += value;
        }
    }
}
