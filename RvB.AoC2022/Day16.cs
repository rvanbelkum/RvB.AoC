using System.Text.RegularExpressions;

namespace RvB.AoC2022;

public class Day16 : AoCDay {
    //Valve AA has flow rate=0; tunnels lead to valves DD, II, BB
    static Regex s_regex = new("Valve (..) has flow rate=(\\d+); tunnel.? lead.? to valve.? (..)(, (..))*", RegexOptions.Compiled);

    class Valve : IComparable<Valve> {
        public string Name;
        public int Rate;
        public List<Valve> Next = [];
        public bool Open = false;
        public Dictionary<Valve, int> Distance = [];

        public Valve(string name) => Name = name;

        public void CalcDistances() {
            foreach (var (v, d) in Dijkstra.CalcMinimalDistances<Valve, int>(this, u => u.Next)) {
                Distance.Add(v, d);
            }
        }

        public int CompareTo(Valve? other) {
            if (other is null)
                return 1;
            return Name.CompareTo(other.Name);
        }

        public override string ToString() => $"{Name} (Rate={Rate})";
    }

    static Valve GetOrAddValve(Dictionary<string, Valve> valves, string name, int? rate = null) {
        if (!valves.TryGetValue(name, out var valve)) {
            valve = new Valve(name);
            valves[name] = valve;
        }
        if (rate is not null)
            valve.Rate = rate.Value;
        return valve;
    }

    static int Solve(Valve curr, IEnumerable<Valve> unvisited, int timeLeft, Dictionary<(Valve, string, int), int> cache) {
        if (timeLeft <= 1)
            return 0;
        int total = 0;
        if (curr.Rate > 0) {
            timeLeft -= 1;
            total = timeLeft * curr.Rate;
        }
        int maxSubTotal = 0;
        if (timeLeft > 1) {
            var h = string.Join(",", unvisited.OrderBy(u => u.Name).Select(u => u.Name));
            if (cache.TryGetValue((curr, h, timeLeft), out var t)) {
                maxSubTotal = t;
            } else {
                foreach (var v in unvisited) {
                    var subTotal = Solve(v, unvisited.Where(u => u != v).ToArray(), timeLeft - curr.Distance[v], cache);
                    if (subTotal > maxSubTotal)
                        maxSubTotal = subTotal;
                }
                cache[(curr, h, timeLeft)] = maxSubTotal;
            }
        }
        return total + maxSubTotal;
    }

    public override object Part1(PuzzleInput input) {
        long result = 0;

        Dictionary<string, Valve> valves = new();
        foreach (var line in input.GetLinesAsSpans()) {
            var match = s_regex.Match(line.ToString());
            var name = match.Groups[1].Value;
            var rate = int.Parse(match.Groups[2].Value);
            var valve = GetOrAddValve(valves, name, rate);
            var toName = match.Groups[3].Value;
            var toValve = GetOrAddValve(valves, toName);
            valve.Next.Add(toValve);
            foreach (object c in match.Groups[5].Captures) {
                toName = c.ToString()!;
                toValve = GetOrAddValve(valves, toName);
                valve.Next.Add(toValve);
            }
        }

        var valveList = valves.Values.ToList();
        valveList.ForEach(v => v.CalcDistances());

        int timeleft = 30;
        result = Solve(valves["AA"], valveList.Where(v => v.Rate > 0), timeleft, []);

        return result;
    }

    private static IEnumerable<(Valve[], int)> EnumPossiblePaths(List<Valve> valves, Valve[] subset, int n, HashSet<Valve> exclude, int time, int total) {
        foreach (var valve in valves) {
            if (exclude.Add(valve)) {
                var t = 1 + subset[n - 1].Distance[valve];
                if (time - t > 0) {
                    var newTime = time - t;
                    var newTotal = total + newTime * valve.Rate;
                    subset[n] = valve;
                    if (n == subset.Length - 1)
                        yield return (subset, newTotal);
                    else {
                        foreach (var ss in EnumPossiblePaths(valves, subset, n + 1, exclude, newTime, newTotal)) {
                            yield return ss;
                        }
                    }
                    //subset[n] = default;
                }
                exclude.Remove(valve);
            }
        }
    }

    private static Dictionary<string, int> s_maxPathLength = [];

    private static int MaxPossiblePaths(List<Valve> valves, Valve[] subset, int n, HashSet<Valve> exclude, int time) {
        //var id = $"{string.Join('.', valves.Where(v => !exclude.Contains(v)))}|{string.Join(',', subset.Where(v => v is not null).Select(v => v.Name))}|{time}";
        var id = $"{string.Join('.', valves.Where(v => !exclude.Contains(v)))}|{time}";
        if (s_maxPathLength.TryGetValue(id, out var maxPathLength)) {
            return maxPathLength;
        }
        int maxSubtotal = 0;
        foreach (var valve in valves) {
            if (exclude.Add(valve)) {
                var t = 1 + subset[n - 1].Distance[valve];
                if (time - t > 0) {
                    var newTime = time - t;
                    var subTotal = newTime * valve.Rate;
                    subset[n] = valve;
                    if (subTotal > maxSubtotal) {
                        maxSubtotal = subTotal;
                    }
                    if (n < subset.Length - 1) {
                        var subSubTotal = MaxPossiblePaths(valves, subset, n + 1, exclude, newTime);
                        if (subTotal + subSubTotal > maxSubtotal) {
                            maxSubtotal = subTotal + subSubTotal;
                        }
                    }
                    //subset[n] = null;
                }
                exclude.Remove(valve);
            }
        }
        s_maxPathLength[id] = maxSubtotal;
        return maxSubtotal;
    }

    static int Solve2(Valve start, List<Valve> unvisited, int timeLeft) {
        int bestTotal = 0;

        int n = unvisited.Count / 2 - 1;

        var valves = new Valve[n + 1];
        valves[0] = start;
        unvisited = unvisited.OrderByDescending(u => u.Rate).ToList();

        foreach (var (path1, total1) in EnumPossiblePaths(unvisited, valves, 1, new(unvisited.Count), timeLeft, 0)) {
            var remaining = unvisited.Where(u => !path1.Contains(u)).ToList();
            var valves2 = new Valve[remaining.Count + 1];
            valves2[0] = start;

            var total2 = MaxPossiblePaths(remaining, valves2, 1, new(remaining.Count), timeLeft);
            if (total1 + total2 > bestTotal) {
                bestTotal = total1 + total2;
            }
        }
        return bestTotal;
    }

    public override object Part2(PuzzleInput input) {
        long result = 0;

        Dictionary<string, Valve> valves = new();
        foreach (var line in input.GetLinesAsSpans()) {
            var match = s_regex.Match(line.ToString());
            var valve = GetOrAddValve(valves, match.Groups[1].Value, int.Parse(match.Groups[2].Value));
            valve.Next.Add(GetOrAddValve(valves, match.Groups[3].Value));
            foreach (object c in match.Groups[5].Captures) {
                valve.Next.Add(GetOrAddValve(valves, c.ToString()!));
            }
        }

        var valveList = valves.Values.ToList();
        valveList.ForEach(v => v.CalcDistances());

        int timeleft = 26;
        result = Solve2(valves["AA"], valveList.Where(v => v.Rate > 0).ToList(), timeleft);
        return result;
    }
}
