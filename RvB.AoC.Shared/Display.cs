namespace RvB.AoC.Shared;

public static class Display {
    public static void Write(char ch) {
        Console.Write(ch);
    }

    public static void Write(string text) {
        Console.Write(text);
    }

    public static void Write(char ch, ConsoleColor foreGroundColor) {
        Console.ForegroundColor = foreGroundColor;
        Console.Write(ch);
        Console.ResetColor();
    }

    public static void Write(string text, ConsoleColor foreGroundColor) {
        Console.ForegroundColor = foreGroundColor;
        Console.Write(text);
        Console.ResetColor();
    }

    public static void WriteLine(char ch) {
        Console.WriteLine(ch);
    }

    public static void WriteLine(string text) {
        Console.WriteLine(text);
    }

    public static void WriteLine(char ch, ConsoleColor foreGroundColor) {
        Console.ForegroundColor = foreGroundColor;
        Console.WriteLine(ch);
        Console.ResetColor();
    }

    public static void WriteLine(string text, ConsoleColor foreGroundColor) {
        Console.ForegroundColor = foreGroundColor;
        Console.WriteLine(text);
        Console.ResetColor();
    }

    public static void WriteLine() {
        Console.WriteLine();
    }
}
