using System.Diagnostics.CodeAnalysis;
using System.Numerics;

namespace RvB.AoC2020;

class Day20 : AoCDay {
    enum Edge {
        top, right, bottom, left, topRev, rightRev, bottomRev, leftRev
    }

    class ImageTile {
        public int Id;
        public Grid<bool> Tile;

        public List<int> Edges;

        static readonly Dictionary<(Edge, Edge), Func<Grid<bool>, Grid<bool>>> s_mutations = new() {
            [(Edge.top, Edge.top)] = g => g,
            [(Edge.top, Edge.right)] = g => g.Rotate90CW(),
            [(Edge.top, Edge.bottom)] = g => g.FlipHorz(),
            [(Edge.top, Edge.left)] = g => g.Rotate90CCW().FlipHorz(),

            [(Edge.right, Edge.top)] = g => g.Rotate90CCW(),
            [(Edge.right, Edge.right)] = g => g,
            [(Edge.right, Edge.bottom)] = g => g.Rotate90CW().FlipVert(),
            [(Edge.right, Edge.left)] = g => g.FlipVert(),

            [(Edge.bottom, Edge.top)] = g => g.FlipHorz(),
            [(Edge.bottom, Edge.right)] = g => g.Rotate90CCW().FlipHorz(),
            [(Edge.bottom, Edge.bottom)] = g => g,
            [(Edge.bottom, Edge.left)] = g => g.Rotate90CW(),

            [(Edge.left, Edge.top)] = g => g.Rotate90CW().FlipVert(),
            [(Edge.left, Edge.right)] = g => g.FlipVert(),
            [(Edge.left, Edge.bottom)] = g => g.Rotate90CCW(),
            [(Edge.left, Edge.left)] = g => g,

            [(Edge.topRev, Edge.top)] = g => g.FlipVert(),
            [(Edge.topRev, Edge.right)] = g => g.Rotate90CW().FlipHorz(),
            [(Edge.topRev, Edge.bottom)] = g => g.Rotate180(),
            [(Edge.topRev, Edge.left)] = g => g.Rotate90CCW(),

            [(Edge.rightRev, Edge.top)] = g => g.Rotate90CCW().FlipVert(),
            [(Edge.rightRev, Edge.right)] = g => g.FlipHorz(),
            [(Edge.rightRev, Edge.bottom)] = g => g.Rotate90CW(),
            [(Edge.rightRev, Edge.left)] = g => g.Rotate180(),

            [(Edge.bottomRev, Edge.top)] = g => g.Rotate180(),
            [(Edge.bottomRev, Edge.right)] = g => g.Rotate90CCW(),
            [(Edge.bottomRev, Edge.bottom)] = g => g.FlipVert(),
            [(Edge.bottomRev, Edge.left)] = g => g.Rotate90CW().FlipHorz(),

            [(Edge.leftRev, Edge.top)] = g => g.Rotate90CW(),
            [(Edge.leftRev, Edge.right)] = g => g.Rotate180(),
            [(Edge.leftRev, Edge.bottom)] = g => g.Rotate90CCW().FlipVert(),
            [(Edge.leftRev, Edge.left)] = g => g.FlipHorz(),
        };

        public ImageTile(int id, Grid<bool> grid) {
            Id = id;
            Tile = grid;
            CalcEdges();
        }

        [MemberNotNull(nameof(Edges))]
        public void CalcEdges() {
            int top = 0;
            //int topRev = 0;
            int bottom = 0;
            //int bottomRev = 0;
            for (var x = 0; x < Tile.Width; x += 1) {
                top = (top << 1) + (Tile[x, 0] ? 1 : 0);
                //topRev = (topRev << 1) + (Tile[Tile.Width - 1 - x, 0] ? 1 : 0);
                bottom = (bottom << 1) + (Tile[x, Tile.Height - 1] ? 1 : 0);
                //bottomRev = (bottomRev << 1) + (Tile[Tile.Width - 1 - x, Tile.Height - 1] ? 1 : 0);
            }
            int left = 0;
            //int leftRev = 0;
            int right = 0;
            //int rightRev = 0;
            for (var y = 0; y < Tile.Height; y += 1) {
                left = (left << 1) + (Tile[0, y] ? 1 : 0);
                //leftRev = (leftRev << 1) + (Tile[0, Tile.Width - 1 - y] ? 1 : 0);
                right = (right << 1) + (Tile[Tile.Width - 1, y] ? 1 : 0);
                //rightRev = (rightRev << 1) + (Tile[Tile.Width - 1, Tile.Height - 1 - y] ? 1 : 0);
            }
            Edges = [top, right, bottom, left];//, topRev, rightRev, bottomRev, leftRev];
        }

        public static int Inverse(int edgeNumber, int size = 10) {
            int reversed = 0;
            for (int i = 0; i < size; i += 1) {
                reversed = (reversed << 1) + (edgeNumber & 1);
                edgeNumber >>= 1;
            }
            return reversed;
        }

        public Edge GetEdge(int edge) {
            var e = Edges.Select((e, i) => new { e, i }).Where(ei => ei.e == edge).Select(ei => ei.i).ToArray();
            if (e.Length == 1) {
                return (Edge)e[0];
            }
            throw new Exception();
        }

        public void Display() {
            for (var row = 0; row < Tile.Height; row += 1) {
                for (var col = 0; col < Tile.Width; col += 1) {
                    Console.Write(Tile[col, row] ? '#' : '.');
                }
                Console.WriteLine();
            }
            Console.WriteLine();
        }

        public void ReOrient(int edgeId, Edge target) {
            var edgeIndex = Edges.IndexOf(edgeId);
            Edge source;
            if (edgeIndex == -1) {
                edgeIndex = Edges.IndexOf(Inverse(edgeId));
                source = (Edge)(edgeIndex + 4);
            } else {
                source = (Edge)edgeIndex;
            }
            if (source == target)
                return;
            Tile = s_mutations[(source, target)](Tile);
            CalcEdges();
        }

        public void MakeTopLeft(int edgeId1, int edgeId2) {
            var edge1 = Edges.IndexOf(edgeId1);
            var edge2 = Edges.IndexOf(edgeId2);
            if (edge1 == 0 && edge2 == 1) {
                // top & right
                Tile = Tile.FlipVert();
                CalcEdges();
            }
        }
    }

    private static List<ImageTile> ParseTiles(PuzzleInput input) {
        List<ImageTile> tiles = [];
        foreach (var tilesDef in input.GetSectionsAsSpans()) {
            var enumerator = tilesDef.SplitAnySpan(["\r\n", "\n"]);
            _ = enumerator.TryTake(out var title);
            var id = int.Parse(title.SplitSpan(' ').Last()[..^1]);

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

    private static Dictionary<int, List<ImageTile>> CalcEdges(List<ImageTile> tiles) {
        Dictionary<int, List<ImageTile>> edges = [];
        foreach (var tile in tiles) {
            foreach (var edge in tile.Edges) {
                edges.AddOrUpdate(edge, tile);
                edges.AddOrUpdate(ImageTile.Inverse(edge), tile);
            }
        }
        return edges;
    }

    private static List<(ImageTile Tile, int EdgeId1, int EdgeId2)> FindCornerTiles(List<ImageTile> tiles, Dictionary<int, List<ImageTile>> edges) {
        List<(ImageTile, int, int)> corners = [];

        foreach (var tile in tiles) {
            var count = 0;
            var edgeIndice = new int[8];
            foreach (var edge in tile.Edges) {
                var found = edges[edge].Concat(edges[ImageTile.Inverse(edge)]).Where(t => t != tile).ToArray();
                if (found.Length == 0) {
                    edgeIndice[count++] = edge;
                }
            }
            if (count == 2) {
                corners.Add((tile, edgeIndice[0], edgeIndice[1]));
            }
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
        topLeft.MakeTopLeft(edge1, edge2);
        HashSet<ImageTile> visited = [topLeft];

        arrangement[0, 0] = topLeft;
        for (var gridCol = 1; gridCol < arrangement.GetLength(0); gridCol += 1) {
            var nextEdge = arrangement[gridCol - 1, 0].Edges[(int)Edge.right];
            var candidates = edges[nextEdge].Where(t => !visited.Contains(t)).ToArray();

            ImageTile tile;
            if (candidates.Length == 1) {
                tile = candidates[0];
                tile.ReOrient(nextEdge, Edge.left);
            } else {
                candidates = edges[ImageTile.Inverse(nextEdge)].Where(t => !visited.Contains(t)).ToArray();
                tile = candidates[0];
                tile.ReOrient(ImageTile.Inverse(nextEdge), Edge.left);
            }
            visited.Add(tile);
            arrangement[gridCol, 0] = tile;
            Debug.Assert(arrangement[gridCol - 1, 0].Edges[(int)Edge.right] == arrangement[gridCol, 0].Edges[(int)Edge.left]);
        }
        for (var gridRow = 1; gridRow < arrangement.GetLength(1); gridRow += 1) {
            for (var gridCol = 0; gridCol < arrangement.GetLength(0); gridCol += 1) {
                var nextEdge = arrangement[gridCol, gridRow - 1].Edges[(int)Edge.bottom];
                var candidates = edges[nextEdge].Where(t => !visited.Contains(t)).ToArray();

                ImageTile tile;
                if (candidates.Length == 1) {
                    tile = candidates[0];
                    tile.ReOrient(nextEdge, Edge.top);
                } else {
                    candidates = edges[ImageTile.Inverse(nextEdge)].Where(t => !visited.Contains(t)).ToArray();
                    tile = candidates[0];
                    tile.ReOrient(ImageTile.Inverse(nextEdge), Edge.top);
                }
                visited.Add(tile);
                arrangement[gridCol, gridRow] = tile;
                Debug.Assert(arrangement[gridCol, gridRow - 1].Edges[(int)Edge.bottom] == arrangement[gridCol, gridRow].Edges[(int)Edge.top]);
            }
        }

        var imageSize = 8 * arrangement.GetLength(1);
        var imageValues = new UInt128[imageSize];

        for (var gridRow = 0; gridRow < arrangement.GetLength(1); gridRow += 1) {
            for (var gridCol = 0; gridCol < arrangement.GetLength(0); gridCol += 1) {
                var tile = arrangement[gridCol, gridRow];
                for (var row = 1; row < tile.Tile.Height - 1; row += 1) {
                    for (var col = 1; col < tile.Tile.Width - 1; col += 1) {
                        imageValues[gridRow * 8 + row - 1] = (imageValues[gridRow * 8 + row - 1] << 1) + (tile.Tile[col, row] ? 1u : 0);
                    }
                }
            }
        }

        var snake = @"                  # 
#    ##    ##    ###
 #  #  #  #  #  #   ";
        var seaMonsterGrid = GridFactory.Create(snake, c => c == '#');

        int result = 0;
        for (var flip = 0; flip < 2; flip++) {
            for (var rotation = 0; rotation < 4; rotation += 1) {
                if (HasSeaMonsters(imageValues, imageSize, seaMonsterGrid, out var cleanedImageValues)) {
                    result = CountBits(cleanedImageValues);
                    break;
                }
                seaMonsterGrid = seaMonsterGrid.Rotate90CW();
            }
            if (result != 0)
                break;
            seaMonsterGrid = seaMonsterGrid.FlipHorz();
        }
        return result;

        static int CountBits(UInt128[] values) {
            int bits = 0;
            foreach (var value in values) {
                bits += BitOperations.PopCount((ulong)value);
                bits += BitOperations.PopCount((ulong)(value >> 64));
            }
            return bits;
        }
    }

    private static bool HasSeaMonsters(UInt128[] imageValues, int width, Grid<bool> seaMonster, [MaybeNullWhen(false)] out UInt128[] cleanedImageValues) {
        var origSeaMonsterValues = seaMonster.AsValues();
        var hasSeaMonsters = false;
        for (var row = 0; row < imageValues.Length - seaMonster.Height; row += 1) {
            var seaMonsterValues = (UInt128[])origSeaMonsterValues.Clone();
            for (var col = 0; col < width - seaMonster.Width; col += 1) {
                int rowMatch = 0;
                for (var snakeRow = 0; snakeRow < seaMonsterValues.Length; snakeRow += 1) {
                    if ((imageValues[row + snakeRow] & seaMonsterValues[snakeRow]) == seaMonsterValues[snakeRow]) {
                        rowMatch += 1;
                    }
                }
                if (rowMatch == seaMonsterValues.Length) {
                    for (var snakeRow = 0; snakeRow < seaMonsterValues.Length; snakeRow += 1) {
                        imageValues[row + snakeRow] ^= seaMonsterValues[snakeRow];
                    }
                    hasSeaMonsters = true;
                }
                for (var snakeRow = 0; snakeRow < seaMonsterValues.Length; snakeRow += 1) {
                    seaMonsterValues[snakeRow] <<= 1;
                }
            }
        }
        if (hasSeaMonsters) {
            cleanedImageValues = imageValues;
            return true;
        }
        cleanedImageValues = null;
        return false;
    }
}

static class GridExtensions {
    public static UInt128[] AsValues(this Grid<bool> grid) {
        var rowValues = new UInt128[grid.Height];
        for (var y = 0; y < grid.Height; y += 1) {
            UInt128 row = 0;
            for (var x = 0; x < grid.Width; x += 1) {
                row = (row << 1) + (grid[x, y] ? 1u : 0);
            }
            rowValues[y] = row;
        }
        return rowValues;
    }
}
