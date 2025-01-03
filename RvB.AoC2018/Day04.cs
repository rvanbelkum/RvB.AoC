using System.Text.RegularExpressions;

namespace RvB.AoC2018;

class Day04 : AoCDay {
    class Action {
        public int? guardId;
        public string action;
        public Action(int? guardId, string action) {
            this.guardId = guardId;
            this.action = action;
        }
    }

    public override object Part1(PuzzleInput input) {
        var actions = new Dictionary<DateTime, Action>();
        var re = new Regex(@"^\[(.*)\] (wakes up|falls asleep|Guard #(\d+) begins shift)$");
        int? guardId = null;
        foreach (var line in input.GetLinesAsSpans()) {
            var match = re.Match(line.ToString());
            var dateTime = DateTime.Parse(match.Groups[1].Value);
            guardId = null;
            if (match.Groups[3].Value != "") {
                guardId = int.Parse(match.Groups[3].Value);
            }
            actions.Add(dateTime, new Action(guardId, match.Groups[2].Value));
        }
        var times = actions.Keys.ToArray();
        Array.Sort(times);
        guardId = null;
        var lastTime = DateTime.Now;
        var sleepTimes = new Dictionary<int, Dictionary<int, int>>();
        foreach (var time in times) {
            var action = actions[time];
            if (null != action.guardId) {
                guardId = action.guardId;
                lastTime = time.AddHours(1);
                lastTime = lastTime.AddHours(-lastTime.Hour).AddMinutes(-lastTime.Minute);
            } else if (action.action == "falls asleep") {
                lastTime = time;
            } else if (action.action == "wakes up") {
                int startSleep = lastTime.Minute;
                int stopSleep = time.Minute - 1;
                if (!sleepTimes.ContainsKey(guardId!.Value)) {
                    sleepTimes[guardId.Value] = new Dictionary<int, int>();
                }
                for (int i = startSleep; i <= stopSleep; ++i) {
                    if (!sleepTimes[guardId.Value].ContainsKey(i)) {
                        sleepTimes[guardId.Value][i] = 1;
                    } else {
                        sleepTimes[guardId.Value][i]++;
                    }
                }
            }
        }
        int max = 0;
        int gId = 0;
        foreach (int g in sleepTimes.Keys) {
            if (sleepTimes[g].Count > max) {
                max = sleepTimes[g].Count;
                gId = g;
            }
        }
        max = 0;
        int tt = 0;
        foreach (int t in sleepTimes[gId].Keys) {
            if (sleepTimes[gId][t] > max) {
                max = sleepTimes[gId][t];
                tt = t;
            }
        }
        return gId * tt;
    }

    public override object Part2(PuzzleInput input) {
        var actions = new Dictionary<DateTime, Action>();
        var re = new Regex(@"^\[(.*)\] (wakes up|falls asleep|Guard #(\d+) begins shift)$");
        int? guardId = null;
        foreach (var line in input.GetLinesAsSpans()) {
            var match = re.Match(line.ToString());
            var dateTime = DateTime.Parse(match.Groups[1].Value);
            guardId = null;
            if (match.Groups[3].Value != "") {
                guardId = int.Parse(match.Groups[3].Value);
            }
            actions.Add(dateTime, new Action(guardId, match.Groups[2].Value));
        }
        var times = actions.Keys.ToArray();
        Array.Sort(times);
        guardId = null;
        var lastTime = DateTime.Now;
        var sleepTimes = new Dictionary<int, Dictionary<int, int>>();
        foreach (var time in times) {
            var action = actions[time];
            if (null != action.guardId) {
                guardId = action.guardId;
                lastTime = time.AddHours(1);
                lastTime = lastTime.AddHours(-lastTime.Hour).AddMinutes(-lastTime.Minute);
            } else if (action.action == "falls asleep") {
                lastTime = time;
            } else if (action.action == "wakes up") {
                int startSleep = lastTime.Minute;
                int stopSleep = time.Minute - 1;
                if (!sleepTimes.ContainsKey(guardId!.Value)) {
                    sleepTimes[guardId.Value] = [];
                }
                for (int i = startSleep; i <= stopSleep; ++i) {
                    if (!sleepTimes[guardId.Value].ContainsKey(i)) {
                        sleepTimes[guardId.Value][i] = 1;
                    } else {
                        sleepTimes[guardId.Value][i]++;
                    }
                }
            }
        }

        int max = 0;
        int gId = 0;
        int tt = 0;
        foreach (int g in sleepTimes.Keys) {
            foreach (int t in sleepTimes[g].Keys) {
                if (sleepTimes[g][t] > max) {
                    max = sleepTimes[g][t];
                    gId = g;
                    tt = t;
                }
            }
        }
        return gId * tt;
    }
}
