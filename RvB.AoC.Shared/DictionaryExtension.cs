using System.Numerics;
using System.Runtime.CompilerServices;

namespace RvB.AoC.Shared;

public static class DictionaryExtension {
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void AddOrUpdate<T, U>(this Dictionary<T, U> dict, T key, U value) where U : INumber<U> where T : notnull {
        if (!dict.TryGetValue(key, out var currentValue)) {
            dict[key] = value;
        } else {
            dict[key] = currentValue + value;
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static U GetOrAdd<T, U>(this Dictionary<T, U> dict, T key, Func<U> create) where T : notnull {
        if (!dict.TryGetValue(key, out var currentValue)) {
            currentValue = create();
            dict[key] = currentValue;
        }
        return currentValue;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void AddOrUpdate<T>(this Dictionary<T, int> dict, T key, int value) where T : notnull {
        if (!dict.TryGetValue(key, out var currentValue)) {
            dict[key] = value;
        } else {
            dict[key] = currentValue + value;
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void AddOrUpdate<T>(this Dictionary<T, long> dict, T key, long value) where T : notnull {
        if (!dict.TryGetValue(key, out var currentValue)) {
            dict[key] = value;
        } else {
            dict[key] = currentValue + value;
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void AddOrUpdate<TKey, TValue, TCollection>(this Dictionary<TKey, TCollection> dict, TKey key, TValue value) where TKey : notnull where TCollection : ICollection<TValue>, new() {
        if (dict.TryGetValue(key, out var set)) {
            set.Add(value);
        } else {
            dict[key] = [value];
        }
    }
}
