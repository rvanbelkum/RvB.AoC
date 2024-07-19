using System.Drawing;

namespace RvB.AoC2018;

class Day10 : AoCDay {
    class Star {
        public Point Position;
        public Point Velocity;
        public Star(Point poistion, Point velocity) {
            Position = poistion;
            Velocity = velocity;
        }
    }

    public override object Part1(PuzzleInput input) {
        var stars = new List<Star>();
        foreach (var line in input.GetLinesAsSpans()) {
            int x = int.Parse(line.Slice(10, 6).Trim());
            int y = int.Parse(line.Slice(18, 6).Trim());
            int vx = int.Parse(line.Slice(36, 2).Trim());
            int vy = int.Parse(line.Slice(40, 2).Trim());
            stars.Add(new(new(x, y), new(vx, vy)));
        }
        int time = 0;
        var result = Environment.NewLine;
        while (true) {
            int minX = int.MaxValue, minY = int.MaxValue;
            int maxX = int.MinValue, maxY = int.MinValue;
            foreach (var star in stars) {
                star.Position.X += star.Velocity.X;
                star.Position.Y += star.Velocity.Y;
                minX = Math.Min(minX, star.Position.X);
                maxX = Math.Max(maxX, star.Position.X);
                minY = Math.Min(minY, star.Position.Y);
                maxY = Math.Max(maxY, star.Position.Y);
            }
            time++;
            if (maxY - minY == 9) {
                char[,] grid = new char[maxY - minY + 1, maxX - minX + 1];
                foreach (var star in stars) {
                    grid[star.Position.Y - minY, star.Position.X - minX] = '#';
                }
                for (int y = minY; y <= maxY; ++y) {
                    for (int x = minX; x <= maxX; ++x) {
                        result += (grid[y - minY, x - minX] == '#') ? '#' : ' ';
                    }
                    result += Environment.NewLine;
                }
                break;
            }
        }
        return result;
    }

    public override object Part2(PuzzleInput input) {
        var stars = new List<Star>();
        foreach (var line in input.GetLinesAsSpans()) {
            int x = int.Parse(line.Slice(10, 6).Trim());
            int y = int.Parse(line.Slice(18, 6).Trim());
            int vx = int.Parse(line.Slice(36, 2).Trim());
            int vy = int.Parse(line.Slice(40, 2).Trim());
            stars.Add(new(new(x, y), new(vx, vy)));
        }
        int time = 0;
        while (true) {
            int minX = int.MaxValue, minY = int.MaxValue;
            int maxX = int.MinValue, maxY = int.MinValue;
            foreach (var star in stars) {
                star.Position.X += star.Velocity.X;
                star.Position.Y += star.Velocity.Y;
                minX = Math.Min(minX, star.Position.X);
                maxX = Math.Max(maxX, star.Position.X);
                minY = Math.Min(minY, star.Position.Y);
                maxY = Math.Max(maxY, star.Position.Y);
            }
            time++;
            if (maxY - minY == 9) {
                break;
            }
        }
        return time;
    }
}
