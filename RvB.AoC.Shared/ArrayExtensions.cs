namespace RvB.AoC.Shared;

public static class ArrayExtensions {
    public static void Deconstruct<T>(this T[] array, out T item1, out T item2) {
        item1 = array[0];
        item2 = array[1];
    }

    public static void Deconstruct<T>(this T[] array, out T item1, out T item2, out T item3) {
        item1 = array[0];
        item2 = array[1];
        item3 = array[2];
    }

    public static void Deconstruct<T>(this T[] array, out T item1, out T item2, out T item3, out T item4) {
        item1 = array[0];
        item2 = array[1];
        item3 = array[2];
        item4 = array[3];
    }
}
