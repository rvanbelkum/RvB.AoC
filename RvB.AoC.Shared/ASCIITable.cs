using System.Collections;
using static RvB.AoC.Shared.Display;

namespace RvB.AoC.Shared;

public enum Alignment {
    Left,
    Center,
    Right,
}

public enum BorderStyle {
    Single,
    Double,
    DoubleOutside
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

    public BorderStyle BorderStyle { get; init; } = BorderStyle.Single;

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

    public static string ColumnTitle(ASCIITableColumn column)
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
    private Borders _borders;

    private struct Border {
        public char Left;
        public char Inner;
        public char Right;
        public char Horz;

        public Border(char left, char inner, char right, char horz) {
            Left = left;
            Inner = inner;
            Right = right;
            Horz = horz;
        }
    }

    private struct Borders {
        public Border TopBorder;
        public Border InnerBorder;
        public Border BottomBorder;
        public Border DataBorder;
    }

    private static readonly Dictionary<BorderStyle, Borders> s_borders = new() {
        [BorderStyle.Single] = new() {
            TopBorder = new('┌', '┬', '┐', '─'),
            InnerBorder = new('├', '┼', '┤', '─'),
            BottomBorder = new('└', '┴', '┘', '─'),
            DataBorder = new('│', '│', '│', ' ')
        },
        [BorderStyle.Double] = new() {
            TopBorder = new('╔', '╦', '╗', '═'),
            InnerBorder = new('╠', '╬', '╣', '═'),
            BottomBorder = new('╚', '╩', '╝', '═'),
            DataBorder = new('║', '║', '║', ' ')
        },
        [BorderStyle.DoubleOutside] = new() {
            TopBorder = new('╔', '╤', '╗', '═'),
            InnerBorder = new('╟', '┼', '╢', '─'),
            BottomBorder = new('╚', '╧', '╝', '═'),
            DataBorder = new('║', '│', '║', ' ')
        }
    };

    public ASCIITable(ASCIITableOptions options) {
        _options = options;
        _borders = s_borders[_options.BorderStyle];
        _horizontalPadding = new string(' ', options.HorizontalPadding);
    }

    public void DrawHeader() {
        if (_drawnHeader) {
            throw new Exception("Header already drawn");
        }
        DrawHorizontalBorder(_borders.TopBorder);
        Write(_borders.DataBorder.Left, _options.BorderColor);
        Write(_horizontalPadding);
        foreach (var (column, columnIndex) in _options) {
            var header = Align(ASCIITableOptions.ColumnTitle(column), _options.ColumnWidth(column), _options.HeaderAlignment(column));
            Write(header, _options.HeaderColor);
            if (columnIndex < _options.ColumnCount - 1) {
                Write(_horizontalPadding);
                Write(_borders.DataBorder.Inner, _options.BorderColor);
                Write(_horizontalPadding);
            }
        }
        Write(_horizontalPadding);
        WriteLine(_borders.DataBorder.Right, _options.BorderColor);
        DrawHorizontalBorder(_borders.InnerBorder);
        _drawnHeader = true;
    }

    public void DrawRow(string[] cells) {
        if (cells.Length != _options.ColumnCount) {
            throw new ArgumentException("Wrong number of cells", nameof(cells));
        }
        if (!_drawnHeader) {
            DrawHorizontalBorder(_borders.TopBorder);
            _drawnHeader = true;
        }
        Write(_borders.DataBorder.Left, _options.BorderColor);
        Write(_horizontalPadding);
        foreach (var (column, columnIndex) in _options) {
            var cell = Align(cells[columnIndex], _options.ColumnWidth(column), _options.ColumnAlignment(column));
            Write(cell, _options.ColumnColor(column));
            if (columnIndex < cells.Length - 1) {
                Write(_horizontalPadding);
                Write(_borders.DataBorder.Inner, _options.BorderColor);
                Write(_horizontalPadding);
            }
        }
        Write(_horizontalPadding);
        WriteLine(_borders.DataBorder.Right, _options.BorderColor);
    }

    public void DrawFooter() {
        DrawHorizontalBorder(_borders.BottomBorder);
    }

    public static void DrawTable(ASCIITableOptions options, IEnumerable<string[]> rows) {
        foreach (var (column, columnIndex) in options) {
            if (column._width == null) {
                var width = 1;
                width = Math.Max(width, ASCIITableOptions.ColumnTitle(column).Length);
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

    private string Align(string text, int width, Alignment alignment) {
        if (text.Length > width) {
            return text[..width];
        }
        if (text.Length < width) {
            return alignment switch {
                Alignment.Left => text.PadRight(width, _borders.DataBorder.Horz),
                Alignment.Center => text.PadLeft(text.Length + (width - text.Length) / 2, _borders.DataBorder.Horz).PadRight(width, _borders.DataBorder.Horz),
                Alignment.Right => text.PadLeft(width, _borders.DataBorder.Horz),
                _ => throw new NotImplementedException(),
            };
        }
        return text;
    }

    private void DrawHorizontalBorder(Border border) {
        Write(border.Left, _options.BorderColor);
        foreach (var (column, columnIndex) in _options) {
            var width = _options.ColumnWidth(column);
            Write(new string(border.Horz, width + 2 * _options.HorizontalPadding), _options.BorderColor);
            if (columnIndex < _options.ColumnCount - 1) {
                Write(border.Inner, _options.BorderColor);
            }
        }
        Write(border.Right, _options.BorderColor);
        WriteLine();
    }
}
