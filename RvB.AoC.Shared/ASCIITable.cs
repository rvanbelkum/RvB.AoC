using System.Text;
using static RvB.AoC.Shared.Display;

namespace RvB.AoC.Shared;

public enum Alignment {
    Left,
    Center,
    Right,
}

public class ASCIITableOptions {
    public required int ColumnCount { get; init; }

    public int DefaultColumnWidth { get; init; } = 8;

    public int[]? ColumnWidths { get; internal set; } = null;

    public ConsoleColor HeaderColor { get; init; } = Console.ForegroundColor;

    public ConsoleColor BorderColor { get; init; } = Console.ForegroundColor;

    public int HorizontalPadding { get; init; } = 1;

    public ConsoleColor DefaultColumnColor { get; init; } = Console.ForegroundColor;

    public ConsoleColor[]? ColumnColors { get; init; } = null;

    public Alignment DefaultHeaderAlignment { get; init; } = Alignment.Center;

    public Alignment[]? HeaderAlignments { get; init; } = null;

    public Alignment DefaultColumnAlignment { get; init; } = Alignment.Left;

    public Alignment[]? ColumnAlignments { get; init; } = null;

    public int GetColumnWidth(int columnIndex)
        => ColumnWidths is not null && (uint)columnIndex < (uint)ColumnWidths.Length ? ColumnWidths[columnIndex] : DefaultColumnWidth;

    public ConsoleColor GetColumnColor(int columnIndex)
        => ColumnColors is not null && (uint)columnIndex < (uint)ColumnColors.Length ? ColumnColors[columnIndex] : DefaultColumnColor;

    public Alignment GetColumnAlignment(int columnIndex)
        => ColumnAlignments is not null && (uint)columnIndex < (uint)ColumnAlignments.Length ? ColumnAlignments[columnIndex] : DefaultColumnAlignment;

    public Alignment GetHeaderAlignment(int columnIndex)
        => HeaderAlignments is not null && (uint)columnIndex < (uint)HeaderAlignments.Length ? HeaderAlignments[columnIndex] : DefaultHeaderAlignment;
}

public class ASCIITable {
    private readonly ASCIITableOptions _options;
    private readonly string _horizontalPadding;

    //record class Header(string Title, Alignment Alignment) {
    //    public Header(string title) : this(title, Alignment.Center) { }
    //}

    class Column {
        public Column(string title, Alignment titleAlignment, ConsoleColor titleColor, int width, Alignment alignment, ConsoleColor color) {

        }
    }

    public ASCIITable(ASCIITableOptions options) {
        _options = options;
        _horizontalPadding = new string(' ', options.HorizontalPadding);
    }

    public void DrawHeader(string[] headers, ConsoleColor headerColor) {
        if (headers.Length != _options.ColumnCount) {
            throw new ArgumentException("Wrong number of headers", nameof(headers));
        }
        DrawHorizontalBorder(['┌', '┬', '┐']);
        Write("│", _options.BorderColor);
        Write(_horizontalPadding);
        for (var c = 0; c < headers.Length; c += 1) {
            var header = Align(headers[c], _options.GetColumnWidth(c), _options.GetHeaderAlignment(c));
            Write(header, headerColor);
            if (c < headers.Length - 1) {
                Write(_horizontalPadding);
                Write("│", _options.BorderColor);
                Write(_horizontalPadding);
            }
        }
        Write(_horizontalPadding);
        WriteLine("│", _options.BorderColor);
        DrawHorizontalBorder(['├', '┼', '┤']);
    }

    public void DrawRow(string[] cells) {
        if (cells.Length != _options.ColumnCount) {
            throw new ArgumentException("Wrong number of cells", nameof(cells));
        }
        Write("│", _options.BorderColor);
        Write(_horizontalPadding);
        for (var c = 0; c < cells.Length; c += 1) {
            var cell = Align(cells[c], _options.GetColumnWidth(c), _options.GetColumnAlignment(c));
            Write(cell, _options.GetColumnColor(c));
            if (c < cells.Length - 1) {
                Write(_horizontalPadding);
                Write("│", _options.BorderColor);
                Write(_horizontalPadding);
            }
        }
        Write(_horizontalPadding);
        WriteLine("│", _options.BorderColor);
    }

    public void DrawFooter() {
        DrawHorizontalBorder(['└', '┴', '┘']);
    }

    public static void DrawTable(
        ASCIITableOptions options,
        string[] header,
        IEnumerable<string[]> rows) {

        int[] colWidths = new int[options.ColumnCount];
        for (var col = 0; col < options.ColumnCount; col += 1) {
            if (options.ColumnWidths is null || (uint)col >= (uint)options.ColumnWidths.Length || options.ColumnWidths[col] <= 0) {
                colWidths[col] = Math.Max(colWidths[col], header[col].Length);
                foreach (var row in rows) {
                    colWidths[col] = Math.Max(colWidths[col], row[col].Length);
                }
            } else {
                colWidths[col] = options.ColumnWidths[col];
            }
        }
        options.ColumnWidths = colWidths;
        var table = new ASCIITable(options);
        table.DrawHeader(header, options.HeaderColor);
        foreach (var row in rows) {
            table.DrawRow(row);
        }
        table.DrawFooter();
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
        Write(chars[0], _options.BorderColor);
        for (var c = 0; c < _options.ColumnCount; c += 1) {
            var width = _options.GetColumnWidth(c);
            Write(new string('─', width + 2 * _options.HorizontalPadding), _options.BorderColor);
            if (c < _options.ColumnCount - 1) {
                Write(chars[1], _options.BorderColor);
            }
        }
        Write(chars[2], _options.BorderColor);
        WriteLine();
    }
}
