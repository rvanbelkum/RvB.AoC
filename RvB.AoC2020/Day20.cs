using System.Diagnostics.CodeAnalysis;

namespace AoC_2020;

class DDay20 : AoCDay {
    struct Image {
        public string Name;
        public int t, b, l, r;
        static int Reverse(int n) {
            int r = 0;
            for (var i = 0; i < 10; ++i) {
                r = 2 * r + (n & 1);
                n >>= 1;
            }
            return r;
        }
        public int T { get { return Reverse(t); } }
        public int B { get { return Reverse(b); } }
        public int L { get { return Reverse(l); } }
        public int R { get { return Reverse(r); } }

        public bool HasSide(int s) {
            return (s == t || s == b || s == l || s == r);
        }
    }

    class Rotator {
        static IEnumerable<Image> Permutations(Image img) {
            List<Image> images = new List<Image>();
            images.Add(img);
            images.Add(new Image() { t = img.l, b = img.r, l = img.b, r = img.t });
            return images.Distinct();
        }
        public static int NrOfNonMatchingSides(Image img, List<Image> images) {
            int t = 1, b = 1, l = 1, r = 1;
            foreach (var i in images) {
                if (i.Name == img.Name)
                    continue;
                if (i.HasSide(img.t) || i.HasSide(img.T)) t = 0;
                if (i.HasSide(img.b) || i.HasSide(img.B)) b = 0;
                if (i.HasSide(img.l) || i.HasSide(img.L)) l = 0;
                if (i.HasSide(img.r) || i.HasSide(img.R)) r = 0;
            }
            return t + b + l + r;
        }
    }

    public override object Part1(PuzzleInput input) {
        var lines = input.AsLineArray;
        var lineNr = 0;
        List<Image> images = new List<Image>();
        while (lineNr < lines.Length) {
            int row = 0;
            int t = 0, b = 0, l = 0, r = 0;
            var line = lines[lineNr++];
            string tileName = line.Substring(5, line.Length - 6);
            while (lineNr < lines.Length && lines[lineNr] != "") {
                b = 0;
                char[] chars = lines[lineNr].ToCharArray();
                for (var col = 0; col < chars.Length; ++col) {
                    if (row == 0)
                        t = 2 * t + (chars[col] == '#' ? 1 : 0);
                    if (col == 0)
                        l = 2 * l + (chars[col] == '#' ? 1 : 0);
                    if (col == chars.Length - 1)
                        r = 2 * r + (chars[col] == '#' ? 1 : 0);
                    b = 2 * b + (chars[col] == '#' ? 1 : 0);
                }
                ++lineNr;
                ++row;
            }
            Image img = new Image() { Name = tileName, t = t, b = b, l = l, r = r };
            images.Add(img);
            ++lineNr;
        }
        long prd = 1;
        int count = 0;
        foreach (var img in images) {
            int nrOfNonMatchingSides = Rotator.NrOfNonMatchingSides(img, images);
            //Console.WriteLine($"{img.name}: {nrOfNonMatchingSides}");
            if (nrOfNonMatchingSides == 2) {
                Console.WriteLine($"Corner: {img.Name}");
                prd *= long.Parse(img.Name);
                ++count;
            }
        }
        return prd;
    }

    class Image2 {
        public string Name { get; }

        private bool[,] _grid;
        private int? _t, _b, _l, _r;

        public int Top { get { if (_t == null) TBLR(); return _t.Value; } }
        public int Bottom { get { if (_b == null) TBLR(); return _b.Value; } }
        public int Left { get { if (_l == null) TBLR(); return _l.Value; } }
        public int Right { get { if (_r == null) TBLR(); return _r.Value; } }
        public int[] Borders { get { return [Top, Bottom, Left, Right]; } }

        public Image2(string name, bool[,] grid) {
            this.Name = name;
            this._grid = grid;
        }

        public Image2(string[] rows) {
            Name = rows[0].Substring(5, rows[0].Length - 6);
            _grid = new bool[rows.Length - 1, rows.Length - 1];
            for (int row = 1; row < rows.Length; ++row) {
                for (int col = 0; col < rows[row].Length; ++col) {
                    if (rows[row][col] == '#')
                        _grid[row - 1, col] = true;
                }
            }
        }

        [MemberNotNull(nameof(_t), nameof(_b), nameof(_l), nameof(_r))]
        private void TBLR() {
            _t = _b = _l = _r = 0;
            for (int col = 0; col < _grid.GetLength(1); col++) {
                _t = 2 * _t + (_grid[0, col] ? 1 : 0);
                _b = 2 * _b + (_grid[_grid.GetLength(0) - 1, col] ? 1 : 0);
            }
            for (int row = 0; row < _grid.GetLength(0); row++) {
                _l = 2 * _l + (_grid[row, 0] ? 1 : 0);
                _r = 2 * _r + (_grid[row, _grid.GetLength(1) - 1] ? 1 : 0);
            }
        }

        static void ReverseColumns(bool[,] grid) {
            for (int col = 0; col < grid.GetLength(1); col++)
                for (int row = 0, revRow = grid.GetLength(1) - 1; row < revRow; row++, revRow--) {
                    (grid[row, col], grid[revRow, col]) = (grid[revRow, col], grid[row, col]);
                }
        }
        static void Transpose(bool[,] grid) {
            for (int row = 0; row < grid.GetLength(0); row++)
                for (int col = row; col < grid.GetLength(1); col++)
                    (grid[row, col], grid[col, row]) = (grid[col, row], grid[row, col]);
        }

        public Image2 HFlip() {
            bool[,] flip = (bool[,])_grid.Clone();
            for (var row = 0; row < _grid.GetLength(0); ++row) {
                for (var col = 0; col < _grid.GetLength(1); ++col) {
                    flip[row, col] = _grid[_grid.GetLength(0) - row - 1, col];
                }
            }
            Image2 imgFlip = new Image2(Name, flip);
            return imgFlip;
        }
        public Image2 VFlip() {
            bool[,] flip = (bool[,])_grid.Clone();
            for (var row = 0; row < _grid.GetLength(0); ++row) {
                for (var col = 0; col < _grid.GetLength(1); ++col) {
                    flip[row, col] = _grid[row, _grid.GetLength(1) - col - 1];
                }
            }
            Image2 imgFlip = new Image2(Name, flip);
            return imgFlip;
        }
        public Image2 Rotate() {
            bool[,] rotate = (bool[,])_grid.Clone();
            Transpose(rotate);
            ReverseColumns(rotate);
            Image2 imgRotate = new Image2(Name, rotate);
            return imgRotate;
        }
        public IEnumerable<Image2> GetVariants() {
            var img = this;
            yield return img;
            for (var i = 0; i < 3; ++i) {
                img = img.Rotate();
                yield return img;
            }
            img = HFlip();
            yield return img;
            for (var i = 0; i < 3; ++i) {
                img = img.Rotate();
                yield return img;
            }
        }

        static int Reverse(int n) {
            int r = 0;
            for (var i = 0; i < 10; ++i) {
                r = 2 * r + (n & 1);
                n >>= 1;
            }
            return r;
        }

        public int NrOfOpenBorders(List<Image2> images) {
            int t = 1, b = 1, l = 1, r = 1;
            int rTop = Reverse(Top);
            int rBottom = Reverse(Bottom);
            int rLeft = Reverse(Left);
            int rRight = Reverse(Right);
            foreach (var i in images) {
                if (i.Name == Name)
                    continue;
                int[] borders = i.Borders;
                if (borders.Contains(Top) || borders.Contains(rTop)) t = 0;
                if (borders.Contains(Bottom) || borders.Contains(rBottom)) b = 0;
                if (borders.Contains(Left) || borders.Contains(rLeft)) l = 0;
                if (borders.Contains(Right) || borders.Contains(rRight)) r = 0;
            }
            return t + b + l + r;
        }

        public static Image2? FindTLCorner(ref List<Image2> images) {
            foreach (var c in images) {
                int t = 1, b = 1, l = 1, r = 1;
                int rTop = Reverse(c.Top);
                int rBottom = Reverse(c.Bottom);
                int rLeft = Reverse(c.Left);
                int rRight = Reverse(c.Right);
                foreach (var i in images) {
                    if (i.Name == c.Name)
                        continue;
                    int[] borders = i.Borders;
                    if (borders.Contains(c.Top) || borders.Contains(rTop)) t = 0;
                    if (borders.Contains(c.Bottom) || borders.Contains(rBottom)) b = 0;
                    if (borders.Contains(c.Left) || borders.Contains(rLeft)) l = 0;
                    if (borders.Contains(c.Right) || borders.Contains(rRight)) r = 0;
                }
                if (t + b + l + r == 2) {
                    images.Remove(c);
                    if (t == 1 && l == 1)
                        return c;
                    if (t == 1 && r == 1)
                        return c.VFlip();
                    if (b == 1 && l == 1)
                        return c.HFlip();
                    if (b == 1 && r == 1)
                        return c.Rotate().Rotate();
                    Debugger.Break();
                }
            }
            return null;
        }

        public static Image2? FindNeighbor(int? left, int? top, ref List<Image2> images) {
            foreach (var img in images) {
                if ((left == null || img.Left == left) && (top == null || img.Top == top)) {
                    ;
                }
            }
            return null;
        }

        public void Display() {
            for (var row = 0; row < _grid.GetLength(0); ++row) {
                for (var col = 0; col < _grid.GetLength(1); ++col)
                    Console.Write(_grid[row, col] ? '#' : '.');
                Console.WriteLine("");
            }
            Console.WriteLine("---\r\n");
        }
    }

    public override object Part2(PuzzleInput input) {
        List<Image2> srcImages = new List<Image2>();
        foreach (var imgRows in input.AsSplitEmptyLines) {
            var img = new Image2(imgRows.AsLineArray);
            srcImages.Add(img);
        }
        /*
        foreach (var img in srcImages[0].GetVariants()) {
            img.Display();
        }
        */
        var corner = Image2.FindTLCorner(ref srcImages);
        int gridSize = (int)Math.Sqrt(srcImages.Count);
        Image2[,] imageGrid = new Image2[gridSize, gridSize];
        imageGrid[0, 0] = corner!;
        var next = Image2.FindNeighbor(corner!.Right, null, ref srcImages);
        ;
        //while (srcImages.Count > 0) {}
        return 0;
    }
}

