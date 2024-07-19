namespace RvB.AoC.Shared;

public static class Utils {
    public static void Display(string text, ConsoleColor foreGroundColor) {
        Console.ForegroundColor = foreGroundColor;
        Console.WriteLine(text);
        Console.ResetColor();
    }

    public static void Display(string text) {
        Console.WriteLine(text);
    }
}
