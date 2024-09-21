using RvB.Collections;

namespace RvB.AoC2015;

public class Day09 : AoCDay {
    private const int CityCount = 8;

    public override object? Part1(PuzzleInput input) {
        Dictionary<string, int> cityId = [];
        var distances = new int[CityCount, CityCount];
        foreach (var line in input.GetLinesAsSpans()) {
            var e = line.Split(' ');
            var (c1, _, c2) = e;
            var d = int.Parse(e.Last());
            var id1 = GetCityId(c1.ToString());
            var id2 = GetCityId(c2.ToString());
            distances[id1, id2] = d;
            distances[id2, id1] = d;
        }
        var minDistance = int.MaxValue;
        foreach (var subset in SetsV2.SubsetsOrderSensitive(Enumerable.Range(0, CityCount), CityCount)) {
            var distance = 0;
            for (int i=1; i < subset.Length;i+=1) {
                distance += distances[subset[i - 1], subset[i]];
            }
            if (distance < minDistance) {
                minDistance = distance;
            }
        }
        return minDistance;

        int GetCityId(string city) {
            if (!cityId.TryGetValue(city, out var d)) {
                d = cityId.Count;
                cityId.Add(city, d);
            }
            return d;
        }
    }

    public override object? Part2(PuzzleInput input) {
        Dictionary<string, int> cityId = [];
        var distances = new int[CityCount, CityCount];
        foreach (var line in input.GetLinesAsSpans()) {
            var e = line.Split(' ');
            var (c1, _, c2) = e;
            var d = int.Parse(e.Last());
            var id1 = GetCityId(c1.ToString());
            var id2 = GetCityId(c2.ToString());
            distances[id1, id2] = d;
            distances[id2, id1] = d;
        }
        var maxDistance = int.MinValue;
        foreach (var subset in SetsV2.SubsetsOrderSensitive(Enumerable.Range(0, CityCount), CityCount)) {
            var distance = 0;
            for (int i = 1; i < subset.Length; i += 1) {
                distance += distances[subset[i - 1], subset[i]];
            }
            if (distance > maxDistance) {
                maxDistance = distance;
            }
        }
        return maxDistance;

        int GetCityId(string city) {
            if (!cityId.TryGetValue(city, out var d)) {
                d = cityId.Count;
                cityId.Add(city, d);
            }
            return d;
        }
    }
}
