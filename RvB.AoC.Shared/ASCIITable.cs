global using static RvB.AoC.Shared.Display;

namespace RvB.AoC.Shared;

public class ASCIITable {
    public enum Alignment {
        Left,
        Center,
        Right,
    }
    record class Header(string Title, Alignment Alignment) {
        public Header(string title) : this(title, Alignment.Center) { }
    }

    record class Column(int Width, Alignment Alignment, ConsoleColor Color) {
        public Column(int width) : this(width, Alignment.Left, ConsoleColor.Gray) { }
    }

    private readonly (int Width, Alignment Alignment, ConsoleColor Color)[] _columns;
    private readonly ConsoleColor _borderColor;

    public ASCIITable((int Width, Alignment Alignment, ConsoleColor Color)[] columns, ConsoleColor borderColor) {
        if (!columns.All(c => c.Width > 0)) {
            throw new ArgumentException("All columns must have a width greater than 0", nameof(columns));
        }
        _columns = columns;
        _borderColor = borderColor;
    }

    public void DrawHeader((string, Alignment)[] headers, ConsoleColor headerColor) {
        if (headers.Length != _columns.Length) {
            throw new ArgumentException("Wrong number of headers", nameof(headers));
        }
        DrawHorizontalBorder(['┌', '┬', '┐']);
        Write("│ ", _borderColor);
        for (var c = 0; c < _columns.Length; c += 1) {
            var (width, _, _) = _columns[c];
            var (header, alignment) = headers[c];
            header = Align(header, width, alignment);
            Write(header, headerColor);
            if (c < _columns.Length - 1) {
                Write(" │ ", _borderColor);
            }
        }
        WriteLine(" │", _borderColor);
        DrawHorizontalBorder(['├', '┼', '┤']);
    }

    public void DrawRow(string[] cells) {
        if (cells.Length != _columns.Length) {
            throw new ArgumentException("Wrong number of cells", nameof(cells));
        }
        Write("│ ", _borderColor);
        for (var c = 0; c < _columns.Length; c += 1) {
            var (width, alignment, color) = _columns[c];
            var cell = Align(cells[c], width, alignment);
            Write(cell, color);
            if (c < _columns.Length - 1) {
                Write(" │ ", _borderColor);
            }
        }
        WriteLine(" │", _borderColor);
    }

    public void DrawFooter() {
        DrawHorizontalBorder(['└', '┴', '┘']);
    }

    private static string Align(string text, int width, Alignment alignment) {
        if (text.Length > width) {
            return text[..width];
        }
        if (text.Length < width) {
            return alignment switch {
                Alignment.Left => text.PadRight(width),
                Alignment.Center => text.PadLeft(text.Length + (width - text.Length) / 2).PadRight(width),
                Alignment.Right => text.PadLeft(width),
                _ => throw new NotImplementedException(),
            };
        }
        return text;
    }

    private void DrawHorizontalBorder(char[] chars) {
        Write(chars[0], _borderColor);
        for (var c = 0; c < _columns.Length; c += 1) {
            var (width, _, _) = _columns[c];
            Write(new string('─', width + 2), _borderColor);
            if (c < _columns.Length - 1) {
                Write(chars[1], _borderColor);
            }
        }
        Write(chars[2], _borderColor);
        WriteLine();
    }
}
