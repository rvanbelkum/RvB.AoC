namespace RvB.AoC2019;

using System.Collections.Generic;
using Position = (int X, int Y);

public class Day10 : AoCDay {
    private static int ManhattanDistance(Position p1, Position p2)
        => Math.Abs(p1.X - p2.X) + Math.Abs(p1.Y - p2.Y);

    private (Position Position, Dictionary<Position, List<Position>> VectorSet) FindBestAsteroid(List<Position> asteroids) {
        Position bestAsteroid = default;
        Dictionary<Position, List<Position>> bestVectorSet = [];
        foreach (var asteroid1 in asteroids) {
            Dictionary<Position, List<Position>> vectorSet = [];
            foreach (var asteroid2 in asteroids) {
                if (asteroid1 == asteroid2) {
                    continue;
                }
                var (dx, dy) = (asteroid2.X - asteroid1.X, asteroid2.Y - asteroid1.Y);
                if (dx == 0)
                    dy = Math.Sign(dy);
                else if (dy == 0)
                    dx = Math.Sign(dx);
                else {
                    var k = Math.Abs(MathEx.GCD(dx, dy));
                    dx /= k;
                    dy /= k;
                }
                if (!vectorSet.TryGetValue((dx, dy), out var alignedAsteroids)) {
                    vectorSet[(dx, dy)] = [asteroid2];
                } else {
                    alignedAsteroids.Add(asteroid2);
                }
            }
            if (vectorSet.Count > bestVectorSet.Count) {
                bestVectorSet = vectorSet;
                bestAsteroid = asteroid1;
            }
        }
        return (bestAsteroid, bestVectorSet);
    }

    public override object? Part1(PuzzleInput input) {
        List<Position> asteroids = [];
        int y = 0;
        foreach (var line in input.GetLinesAsSpans()) {
            var x = 0;
            foreach (var c in line) {
                if (c == '#') {
                    asteroids.Add((x, y));
                }
                x += 1;
            }
            y += 1;
        }
        var (_, vectorSet) = FindBestAsteroid(asteroids);
        return vectorSet.Count;
    }

    public override object? Part2(PuzzleInput input) {
        List<Position> asteroids = [];
        int y = 0;
        foreach (var line in input.GetLinesAsSpans()) {
            var x = 0;
            foreach (var c in line) {
                if (c == '#') {
                    asteroids.Add((x, y));
                }
                x += 1;
            }
            y += 1;
        }
        var (bestAsteroid, vectorSet) = FindBestAsteroid(asteroids);

        var sorted = vectorSet.OrderBy(kv => -Math.Atan2(kv.Key.X, kv.Key.Y)).Select(kv => kv.Value).ToList();

        int qIndex = 0;
        Position lastRemovedAsteroid = default;
        for (int i = 0; i < 200; ++i) {
            var alignedAsteroids = sorted[qIndex];
            if (alignedAsteroids.Count == 1) {
                lastRemovedAsteroid = alignedAsteroids[0];
                sorted.RemoveAt(qIndex);
            } else {
                lastRemovedAsteroid = alignedAsteroids.OrderBy(p => ManhattanDistance(p, bestAsteroid)).First();
                alignedAsteroids.Remove(lastRemovedAsteroid);
                qIndex += 1;
            }
        }
        return 100 * lastRemovedAsteroid.X + lastRemovedAsteroid.Y;
    }
}
