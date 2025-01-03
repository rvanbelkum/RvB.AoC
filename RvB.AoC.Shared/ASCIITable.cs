using System.Collections;
using static RvB.AoC.Shared.Display;

namespace RvB.AoC.Shared;

public enum Alignment {
    Left,
    Center,
    Right,
}

public class ASCIITableColumn {
    internal int? _width;

    public string? Title { get; init; } = null;

    public int? Width { get => _width; init => _width = value; }

    public ConsoleColor? Color { get; init; } = null;

    public Alignment? HeaderAlignment { get; init; } = null;

    public Alignment? Alignment { get; init; } = null;
}

public class ASCIITableOptions : IEnumerable<(ASCIITableColumn Column, int Index)> {
    private readonly ASCIITableColumn[] _columns;

    public ASCIITableOptions(int columnCount) {
        _columns = Enumerable.Range(0, columnCount).Select(_ => new ASCIITableColumn()).ToArray();
    }

    public ASCIITableOptions(ASCIITableColumn[] columns) {
        _columns = columns;
    }

    public int ColumnCount => _columns.Length;

    public int DefaultColumnWidth { get; init; } = 8;

    public ConsoleColor HeaderColor { get; init; } = Console.ForegroundColor;

    public ConsoleColor BorderColor { get; init; } = Console.ForegroundColor;

    public int HorizontalPadding { get; init; } = 1;

    public ConsoleColor DefaultColumnColor { get; init; } = Console.ForegroundColor;

    public Alignment DefaultHeaderAlignment { get; init; } = Alignment.Center;

    public Alignment DefaultColumnAlignment { get; init; } = Alignment.Left;

    public IEnumerator<(ASCIITableColumn Column, int Index)> GetEnumerator() {
        for (var col = 0; col < _columns.Length; col += 1) {
            yield return (_columns[col], col);
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

    public string ColumnTitle(ASCIITableColumn column)
        => column.Title ?? string.Empty;

    public Alignment HeaderAlignment(ASCIITableColumn column)
        => column.HeaderAlignment ?? DefaultHeaderAlignment;

    public Alignment ColumnAlignment(ASCIITableColumn column)
        => column.Alignment ?? DefaultColumnAlignment;

    public int ColumnWidth(ASCIITableColumn column)
        => column.Width ?? DefaultColumnWidth;

    public ConsoleColor ColumnColor(ASCIITableColumn column)
        => column.Color ?? DefaultColumnColor;
}

public class ASCIITable {
    private readonly ASCIITableOptions _options;
    private readonly string _horizontalPadding;
    private bool _drawnHeader = false;

    public ASCIITable(ASCIITableOptions options) {
        _options = options;
        _horizontalPadding = new string(' ', options.HorizontalPadding);
    }

    public void DrawHeader() {
        if (_drawnHeader) {
            throw new Exception("Header already drawn");
        }
        DrawHorizontalBorder(['┌', '┬', '┐']);
        Write("│", _options.BorderColor);
        Write(_horizontalPadding);
        foreach (var (column, columnIndex) in _options) {
            var header = Align(_options.ColumnTitle(column), _options.ColumnWidth(column), _options.HeaderAlignment(column));
            Write(header, _options.HeaderColor);
            if (columnIndex < _options.ColumnCount - 1) {
                Write(_horizontalPadding);
                Write("│", _options.BorderColor);
                Write(_horizontalPadding);
            }
        }
        Write(_horizontalPadding);
        WriteLine("│", _options.BorderColor);
        DrawHorizontalBorder(['├', '┼', '┤']);
        _drawnHeader = true;
    }

    public void DrawRow(string[] cells) {
        if (cells.Length != _options.ColumnCount) {
            throw new ArgumentException("Wrong number of cells", nameof(cells));
        }
        if (!_drawnHeader) {
            DrawHorizontalBorder(['┌', '┬', '┐']);
            _drawnHeader = true;
        }
        Write("│", _options.BorderColor);
        Write(_horizontalPadding);
        foreach (var (column, columnIndex) in _options) {
            var cell = Align(cells[columnIndex], _options.ColumnWidth(column), _options.ColumnAlignment(column));
            Write(cell, _options.ColumnColor(column));
            if (columnIndex < cells.Length - 1) {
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

    public static void DrawTable(ASCIITableOptions options, IEnumerable<string[]> rows) {
        foreach (var (column, columnIndex) in options) {
            if (column._width == null) {
                var width = 1;
                width = Math.Max(width, options.ColumnTitle(column).Length);
                foreach (var row in rows) {
                    if (columnIndex < row.Length) {
                        width = Math.Max(width, row[columnIndex].Length);
                    }
                }
                column._width = width;
            }
        }
        var table = new ASCIITable(options);
        table.DrawHeader();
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
        foreach (var (column, columnIndex) in _options) {
            var width = _options.ColumnWidth(column);
            Write(new string('─', width + 2 * _options.HorizontalPadding), _options.BorderColor);
            if (columnIndex < _options.ColumnCount - 1) {
                Write(chars[1], _options.BorderColor);
            }
        }
        Write(chars[2], _options.BorderColor);
        WriteLine();
    }
}
