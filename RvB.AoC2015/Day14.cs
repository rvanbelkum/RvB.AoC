namespace RvB.AoC2015;

public class Day14 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var duration = 2503;

        var maxDistance = int.MinValue;
        foreach (var item in input.GetLinesAsSpans()) {
            var split = item.SplitSpan(' ').Skip(3);
            split.TryTake(out int speed);
            split = split.Skip(2);
            split.TryTake(out int flyTime);
            split.Reverse().Skip(1).TryTake(out int restTime);

            // X * flyTime + (X - 1) * restTime = 2503 => X = (2503 + restTime) / (flyTime + restTime)
            var n = (duration + restTime) / (flyTime + restTime);
            var dist = n * speed * flyTime;
            if (n * (flyTime + restTime) < duration) {
                dist += speed * (duration - n * (flyTime + restTime));
            }
            if (dist > maxDistance) {
                maxDistance = dist;
            }
        }
        return maxDistance;
    }

    public override object? Part2(PuzzleInput input) {
        var duration = 2503;

        int n = 0;
        List<(int, int, int)> reindeers = [];
        foreach (var item in input.GetLinesAsSpans()) {
            var split = item.SplitSpan(' ').Skip(3);
            split.TryTake(out int speed);
            split = split.Skip(2);
            split.TryTake(out int flyTime);
            split.Reverse().Skip(1).TryTake(out int restTime);

            reindeers.Add((speed, flyTime, restTime));
        }

        var points = new int[reindeers.Count];
        for (var time = 1; time <= duration; time++) {
            List<int> ahead = [];
            int maxDistance = int.MinValue; 
            for (var reindeer = 0; reindeer < reindeers.Count; reindeer += 1) {
                var dist = Distance(reindeer, time);
                if (dist == maxDistance) {
                    ahead.Add(reindeer);
                } else if (dist > maxDistance) {
                    ahead.Clear();
                    ahead.Add(reindeer);
                    maxDistance = dist;
                }
            }
            foreach (var reindeer in ahead) {
                points[reindeer] += 1;
            }
        }
        return points.Max();

        int Distance(int reindeer, int time) {
            var (speed, flyTime, restTime) = reindeers[reindeer];
            var n = (time + restTime) / (flyTime + restTime);
            var dist = n * speed * flyTime;
            if (n * (flyTime + restTime) < time) {
                dist += speed * (time - n * (flyTime + restTime));
            }
            return dist;
        }
    }
}
