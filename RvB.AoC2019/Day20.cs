using RvB.Graphs;
using System.Diagnostics.CodeAnalysis;
using Tile = (int X, int Y);

namespace RvB.AoC2019;

public class Day20 : AoCDay {
    class Maze {
        HashSet<Tile> _tiles = [];
        Dictionary<Tile, string> _portalsByTile = [];
        Dictionary<string, (Tile Outer, Tile Inner)> _portalsByName = [];

        public Maze(PuzzleInput input) {
            int y = 0;
            var minX = int.MaxValue;
            var minY = int.MaxValue;
            var maxX = int.MinValue;
            var maxY = int.MinValue;
            Dictionary<Tile, char> portalLabels = [];
            foreach (var line in input.GetLinesAsSpans()) {
                int x = 0;
                foreach (var c in line) {
                    if (c == '.') {
                        _tiles.Add((x, y));
                        minX = Math.Min(minX, x);
                        minY = Math.Min(minY, y);
                        maxX = Math.Max(maxX, x);
                        maxY = Math.Max(maxY, y);
                    } else if (char.IsAsciiLetter(c)) {
                        portalLabels.Add((x, y), c);
                    }
                    x += 1;
                }
                y += 1;
            }
            while (portalLabels.Count > 0) {
                var (tile1, c1) = portalLabels.OrderBy(kv => kv.Key.X).ThenBy(kv => kv.Key.Y).First();
                var (tile2, c2) = portalLabels.Where(kv => kv.Key == (tile1.X - 1, tile1.Y) || kv.Key == (tile1.X + 1, tile1.Y) || kv.Key == (tile1.X, tile1.Y - 1) || kv.Key == (tile1.X, tile1.Y + 1)).First();
                Tile portal;
                if (tile1.X == tile2.X) {
                    if (_tiles.Contains((tile1.X, Math.Min(tile1.Y, tile2.Y) - 1))) {
                        portal = (tile1.X, Math.Min(tile1.Y, tile2.Y) - 1);
                    } else {
                        portal = (tile1.X, Math.Max(tile1.Y, tile2.Y) + 1);
                    }
                } else {
                    if (_tiles.Contains((Math.Min(tile1.X, tile2.X) - 1, tile1.Y))) {
                        portal = (Math.Min(tile1.X, tile2.X) - 1, tile1.Y);
                    } else {
                        portal = (Math.Max(tile1.X, tile2.X) + 1, tile1.Y);
                    }
                }
                var portalName = $"{c1}{c2}";
                _portalsByTile[portal] = portalName;
                if (!_portalsByName.TryGetValue(portalName, out var portalTiles)) {
                    portalTiles = default;
                }
                if (portal.X <= minX || portal.X >= maxX || portal.Y <= minY || portal.Y >= maxY) {
                    _portalsByName[portalName] = (portal, portalTiles.Inner);
                } else {
                    _portalsByName[portalName] = (portalTiles.Outer, portal);
                }
                portalLabels.Remove(tile1);
                portalLabels.Remove(tile2);
            }
        }

        public bool Contains(Tile tile)
            => _tiles.Contains(tile);
      
        public bool TryGetPortalName(Tile tile, [NotNullWhen(true)] out string? name) {
            if (_portalsByTile.TryGetValue(tile, out name))
                return true;
            name = default;
            return false;
        }

        public (Tile Outer, Tile Inner) GetPortalTiles(string name)
            => _portalsByName[name];

        public void RemovePortal(string name) {
            var portal = _portalsByName[name];
            _portalsByName.Remove(name);
            _portalsByTile.Remove(portal.Inner);
            _portalsByTile.Remove(portal.Outer);
        }
    }

    public override object? Part1(PuzzleInput input) {
        var maze = new Maze(input);

        var start = maze.GetPortalTiles("AA").Outer;
        var end = maze.GetPortalTiles("ZZ").Outer;

        maze.RemovePortal("AA");
        maze.RemovePortal("ZZ");

        return Dijkstra.CalcMinimalDistance(start, end, GetNeighbors);

        IEnumerable<(Tile, int)> GetNeighbors(Tile tile) {
            if (maze.TryGetPortalName(tile, out var name)) {
                var tiles = maze.GetPortalTiles(name);
                if (tiles.Inner == tile) {
                    yield return (tiles.Outer, 1);
                } else {
                    yield return (tiles.Inner, 1);
                }
            }
            foreach (var neighbor in Neighbors.GetOrthogonalNeighbors(tile)) {
                if (maze.Contains(neighbor))
                    yield return (neighbor, 1);
            }
        }
    }

    public override object? Part2(PuzzleInput input) {
        var maze = new Maze(input);

        var start = maze.GetPortalTiles("AA").Outer;
        var end = maze.GetPortalTiles("ZZ").Outer;

        maze.RemovePortal("AA");
        maze.RemovePortal("ZZ");

        return Dijkstra.CalcMinimalDistance((start, 0), (end, 0), GetNeighbors);

        IEnumerable<((Tile tile, int Level), int)> GetNeighbors((Tile tile, int Level) vertex) {
            if (maze.TryGetPortalName(vertex.tile, out var name)) {
                var tiles = maze.GetPortalTiles(name);
                if (tiles.Outer == vertex.tile) {
                    if (vertex.Level > 0)
                        yield return ((tiles.Inner, vertex.Level - 1), 1);
                } else {
                    yield return ((tiles.Outer, vertex.Level + 1), 1);
                }
            }
            foreach (var neighbor in Neighbors.GetOrthogonalNeighbors(vertex.tile)) {
                if (maze.Contains(neighbor))
                    yield return ((neighbor, vertex.Level), 1);
            }
        }
    }
}
