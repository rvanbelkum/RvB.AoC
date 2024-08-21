namespace AoC_2020;

class Day20 : AoCDay {
    enum Edge {
        top, right, bottom, left, topRev, rightRev, bottomRev, leftRev
    }

    enum TileType { Corner, Edge, Middle }

    class ImageTile {
        public int Id;
        public Grid<bool> Tile;

        public TileType Type;

        public int[] Edges = new int[8];

        Dictionary<(Edge, Edge), Func<Grid<bool>, Grid<bool>>> _mutations = new() {
            [(Edge.top, Edge.top)] = g => g,
            [(Edge.top, Edge.right)] = g => Rotate90(g),
            [(Edge.top, Edge.bottom)] = g => Rotate180(g),
            [(Edge.top, Edge.left)] = g => Rotate270(g),
            [(Edge.top, Edge.topRev)] = g => FlipVert(g),
            [(Edge.top, Edge.rightRev)] = g => FlipHorz(Rotate90(g)),
            [(Edge.top, Edge.bottomRev)] = g => FlipVert(Rotate180(g)),
            [(Edge.top, Edge.leftRev)] = g => FlipHorz(Rotate270(g)),
        };

        public ImageTile(int id, Grid<bool> grid) {
            Id = id;
            Tile = grid;
            CalcEdges();
        }

        public void Rotate90() {
            Tile = Rotate90(Tile);
            CalcEdges();
        }
        public void Rotate180() {
            Tile = Rotate180(Tile);
            CalcEdges();
        }
        public void Rotate270() {
            Tile = Rotate270(Tile);
            CalcEdges();
        }

        private static Grid<bool> Rotate90(Grid<bool> tile) {
            var rotated = new Grid<bool>(tile.Width, tile.Height);
            for (var row = 0; row < tile.Height; row += 1) {
                for (var col = 0; col < tile.Height; col += 1) {
                    rotated[row, tile.Width - 1 - col] = tile[col, row];
                }
            }
            return rotated;
        }

        private static Grid<bool> Rotate180(Grid<bool> tile) {
            var rotated = new Grid<bool>(tile.Width, tile.Height);
            for (var row = 0; row < tile.Height; row += 1) {
                for (var col = 0; col < tile.Height; col += 1) {
                    rotated[tile.Height - 1 - row, tile.Width - 1 - col] = tile[col, row];
                }
            }
            return rotated;
        }

        private static Grid<bool> Rotate270(Grid<bool> tile) {
            var rotated = new Grid<bool>(tile.Width, tile.Height);
            for (var row = 0; row < tile.Height; row += 1) {
                for (var col = 0; col < tile.Height; col += 1) {
                    rotated[tile.Height - 1 - row, col] = tile[col, row];
                }
            }
            return rotated;
        }

        private static Grid<bool> FlipHorz(Grid<bool> tile) {
            var flipped = new Grid<bool>(tile.Width, tile.Height);
            for (var row = 0; row < tile.Height; row += 1) {
                for (var col = 0; col < tile.Height; col += 1) {
                    flipped[col, tile.Height - 1 - row] = tile[col, row];
                }
            }
            return flipped;
        }

        private static Grid<bool> FlipVert(Grid<bool> tile) {
            var flipped = new Grid<bool>(tile.Width, tile.Height);
            for (var row = 0; row < tile.Height; row += 1) {
                for (var col = 0; col < tile.Height; col += 1) {
                    flipped[tile.Width - 1 - col, row] = tile[col, row];
                }
            }
            return flipped;
        }

        public void CalcEdges() {
            int top = 0;
            int topRev = 0;
            int bottom = 0;
            int bottomRev = 0;
            for (var x = 0; x < Tile.Width; x += 1) {
                top = (top << 1) + (Tile[x, 0] ? 1 : 0);
                topRev = (topRev << 1) + (Tile[Tile.Width - 1 - x, 0] ? 1 : 0);
                bottom = (bottom << 1) + (Tile[Tile.Width - 1 - x, Tile.Height - 1] ? 1 : 0);
                bottomRev = (bottomRev << 1) + (Tile[x, Tile.Height - 1] ? 1 : 0);
            }
            int left = 0;
            int leftRev = 0;
            int right = 0;
            int rightRev = 0;
            for (var y = 0; y < Tile.Width; y += 1) {
                left = (left << 1) + (Tile[0, Tile.Width - 1 - y] ? 1 : 0);
                leftRev = (leftRev << 1) + (Tile[0, y] ? 1 : 0);
                right = (right << 1) + (Tile[Tile.Width - 1, y] ? 1 : 0);
                rightRev = (rightRev << 1) + (Tile[Tile.Width - 1, Tile.Height - 1 - y] ? 1 : 0);
            }
            Edges = [top, right, bottom, left, topRev, rightRev, bottomRev, leftRev];
        }

        public Edge GetEdge(int edge) {
            var e = Edges.Select((e, i) => new { e, i }).Where(ei => ei.e == edge).Select(ei => ei.i).ToArray();
            if (e.Length == 1) {
                return (Edge)e[0];
            }
            throw new Exception();
        }

        public void ReOrient(int source, Edge target) {
            ;
        }
    }

    private List<ImageTile> ParseTiles(PuzzleInput input) {
        List<ImageTile> tiles = [];
        foreach (var tilesDef in input.GetSectionsAsSpans()) {
            var enumerator = tilesDef.SplitAny(["\r\n", "\n"]);
            _ = enumerator.TryTake(out var title);
            var id = int.Parse(title.Split(' ').Last()[..^1]);

            var (height, _, width) = enumerator.Count();
            var grid = new Grid<bool>(width, height);
            var rowNr = 0;
            foreach (var row in enumerator) {
                var colNr = 0;
                foreach (var cell in row) {
                    grid[colNr, rowNr] = cell == '#';
                    colNr += 1;
                }
                rowNr += 1;
            }
            var tile = new ImageTile(id, grid);
            tiles.Add(tile);
        }
        return tiles;
    }

    private Dictionary<int, List<ImageTile>> CalcEdges(List<ImageTile> tiles) {
        Dictionary<int, List<ImageTile>> edges = [];
        foreach (var tile in tiles) {
            foreach (var edge in tile.Edges) {
                edges.AddOrUpdate(edge, tile);
            }
        }
        return edges;
    }

    private List<(ImageTile Tile, Edge Edge1, Edge Edge2)> FindCornerTiles(List<ImageTile> tiles, Dictionary<int, List<ImageTile>> edges) {
        List<(ImageTile Tile, Edge Edge1, Edge Edge2)> corners = [];
        foreach (var tile in tiles) {
            var count = 0;
            var edgeIndice = new int[8];
            var index = 0;
            foreach (var edge in tile.Edges) {
                if (edges.TryGetValue(edge, out var edgeImages) && edgeImages.Count > 1) {
                    edgeIndice[count++] = index;
                }
                index += 1;
            }
            if (count == 4) {
                corners.Add((tile, (Edge)edgeIndice[0], (Edge)edgeIndice[1]));
            }
            tile.Type = count switch {
                4 => TileType.Corner,
                6 => TileType.Edge,
                _ => TileType.Middle,
            };
        }
        return corners;
    }

    public override object? Part1(PuzzleInput input) {
        var tiles = ParseTiles(input);
        var edges = CalcEdges(tiles);
        var corners = FindCornerTiles(tiles, edges);
        long result = 1;
        corners.ForEach(c => result *= c.Tile.Id);
        return result;
    }

    public override object? Part2(PuzzleInput input) {
        var tiles = ParseTiles(input);
        var edges = CalcEdges(tiles);
        var corners = FindCornerTiles(tiles, edges);

        var arrangement = new ImageTile[(int)Math.Sqrt(tiles.Count), (int)Math.Sqrt(tiles.Count)];
        var (topLeft, edge1, edge2) = corners[0];
        HashSet<ImageTile> visited = [topLeft];
        if ((edge1 == Edge.bottom && edge2 == Edge.left) || (edge1 == Edge.left && edge2 == Edge.bottom)) {
            topLeft.Rotate270();
        }

        arrangement[0, 0] = topLeft;
        for (var col = 1; col < arrangement.GetLength(0); col += 1) {
            var nextEdge = arrangement[col - 1, 0].Edges[(int)Edge.right];
            var candidate = edges[nextEdge].Where(t => !visited.Contains(t) && t.Type == TileType.Edge).First();
            edge1 = candidate.GetEdge(nextEdge);
            arrangement[col, 0] = candidate;
        }

        return null;
    }
}
