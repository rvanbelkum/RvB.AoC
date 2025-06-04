using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

namespace RvB.AoC.Shared;

public static class DictionaryExtension {
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void AddOrUpdate<TKey, TValue>(this Dictionary<TKey, TValue> dict, TKey key, TValue value)
        where TKey : notnull
        where TValue : notnull, INumber<TValue> {

        ref var existingValue = ref CollectionsMarshal.GetValueRefOrAddDefault(dict, key, out var exists);
        if (exists) {
            existingValue = existingValue! + value;
        } else {
            existingValue = value;
        }
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static TValue GetOrAdd<TKey, TValue>(this Dictionary<TKey, TValue> dict, TKey key, Func<TValue> create)
        where TKey : notnull
        where TValue : notnull {

        ref var existingValue = ref CollectionsMarshal.GetValueRefOrAddDefault(dict, key, out var exists);
        if (!exists) {
            var currentValue = create();
            existingValue = currentValue;
        }
        return existingValue!;
    }

    //[MethodImpl(MethodImplOptions.AggressiveInlining)]
    //public static void AddOrUpdate<TKey>(this Dictionary<TKey, int> dict, TKey key, int value)
    //    where TKey : notnull {

    //    if (!dict.TryGetValue(key, out var currentValue)) {
    //        dict[key] = value;
    //    } else {
    //        dict[key] = currentValue + value;
    //    }
    //}

    //[MethodImpl(MethodImplOptions.AggressiveInlining)]
    //public static void AddOrUpdate<TKey>(this Dictionary<TKey, long> dict, TKey key, long value)
    //    where TKey : notnull {
        
    //    if (!dict.TryGetValue(key, out var currentValue)) {
    //        dict[key] = value;
    //    } else {
    //        dict[key] = currentValue + value;
    //    }
    //}

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public static void AddOrUpdate<TKey, TValue, TCollection>(this Dictionary<TKey, TCollection> dict, TKey key, TValue value)
        where TKey : notnull
        where TCollection : ICollection<TValue>, new() {

        ref var existingValue = ref CollectionsMarshal.GetValueRefOrAddDefault(dict, key, out var exists);
        if (exists) {
            existingValue!.Add(value);
        } else {
            existingValue = [value];
        }
    }
}
