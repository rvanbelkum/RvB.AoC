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

    public static void AddOrUpdate<TKey, TValue, TCollection>(this Dictionary<TKey, TCollection> dict, TKey key, TValue value) where TKey : notnull where TCollection : ICollection<TValue>, new() {
        if (dict.TryGetValue(key, out var set)) {
            set.Add(value);
        } else {
            dict[key] = [value];
        }
    }
}
