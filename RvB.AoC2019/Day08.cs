using System.Text;

namespace RvB.AoC2019;

public class Day08 : AoCDay {
    const int IMAGEWIDTH = 25;
    const int IMAGEHEIGHT = 6;

    public override object? Part1(PuzzleInput input) {
        var image = input.AsStringRange();
        int layerCount = image.Length / (IMAGEWIDTH * IMAGEHEIGHT);
        int minZeroLayer = 0;
        int minZeroLayerCount = int.MaxValue;
        for (var l = 0; l < layerCount; l += 1) {
            var layer = image.Slice(l * IMAGEWIDTH * IMAGEHEIGHT, IMAGEWIDTH * IMAGEHEIGHT);
            var zeroCount = layer.AsSpan().Count('0');
            if (zeroCount < minZeroLayerCount) {
                minZeroLayerCount = zeroCount;
                minZeroLayer = l;
            }
        }
        var minLayer = image.Slice(minZeroLayer * IMAGEWIDTH * IMAGEHEIGHT, IMAGEWIDTH * IMAGEHEIGHT);
        return minLayer.AsSpan().Count('1') * minLayer.AsSpan().Count('2');
    }

    public override object? Part2(PuzzleInput input) {
        var image = input.AsStringRange();
        int layerCount = image.Length / (IMAGEWIDTH * IMAGEHEIGHT);
        var result = new StringBuilder(Environment.NewLine);
        for (var y = 0; y < IMAGEHEIGHT; y += 1) {
            for (var x = 0; x < IMAGEWIDTH; x += 1) {
                var l = 0;
                while (l < layerCount) {
                    var color = image[x + y * IMAGEWIDTH + l * IMAGEWIDTH * IMAGEHEIGHT];
                    if (color == '0') {
                        result.Append(' ');
                        break;
                    }
                    if (color == '1') {
                        result.Append('#');
                        break;
                    }
                    l += 1;
                }
                if (l == layerCount) {
                    result.Append(' ');
                }
            }
            result.AppendLine();
        }
        return result.ToString();
    }
}
