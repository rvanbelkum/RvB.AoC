using RvB.Graphs;
using System.Text.RegularExpressions;

namespace RvB.AoC2022;

public class Day16 : AoCDay {
    //Valve AA has flow rate=0; tunnels lead to valves DD, II, BB
    static Regex s_regex = new("Valve (..) has flow rate=(\\d+); tunnel.? lead.? to valve.? (..)(, (..))*", RegexOptions.Compiled);

    class Valve : IConnected<Valve>, IComparable<Valve> {
        public string Name;
        public int Rate;
        public List<Valve> Next = [];
        public bool Open = false;
        public Dictionary<Valve, int> Distance = [];

        public void CalcDistances() {
            foreach (var (v, d) in Dijkstra.CalcMinimalDistances(this, u => u.Next.Select(n => (n, 1)))) {
                Distance.Add(v, d);
            }
        }

        public IEnumerable<Valve> GetConnectedNodes() {
            return Next;
        }

        public int CompareTo(Valve other) {
            if (other is null)
                return 1;
            return Name.CompareTo(other.Name);
        }

        public override string ToString() => $"{Name} (Rate={Rate})";
    }

    static Valve GetOrAddValve(Dictionary<string, Valve> valves, string name, int? rate = null) {
        if (!valves.TryGetValue(name, out var valve)) {
            valve = new Valve() {
                Name = name,
            };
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
        foreach (var line in input.AsLineArray) {
            var match = s_regex.Match(line);
            var name = match.Groups[1].Value;
            var rate = int.Parse(match.Groups[2].Value);
            var valve = GetOrAddValve(valves, name, rate);
            var toName = match.Groups[3].Value;
            var toValve = GetOrAddValve(valves, toName);
            valve.Next.Add(toValve);
            foreach (object c in match.Groups[5].Captures) {
                toName = c.ToString();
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
                    subset[n] = null;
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
                    subset[n] = null;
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

    class Player {
        public Valve Valve;
        public int TimeToNext;
    }

    static List<Valve> GetCandidates(Valve valve, List<Valve> remaining) {
        List<Valve> candidates = [];
        foreach (var candidate in remaining) {
            var candidateDist = valve.Distance[candidate];
            bool isValid = true;
            foreach (var other in remaining.Where(c => c != candidate)) {
                if ((candidateDist - valve.Distance[other]) * other.Rate > candidate.Rate) {
                    isValid = false;
                    break;
                }
            }
            if (isValid) {
                candidates.Add(candidate);
            }
        }
        return remaining.ToList();
    }

    static int SolveNew(Player p1, Player p2, int timeLeft, List<Valve> remaining, int currentFlow) {
        int totalFlow = 0;
        if (timeLeft > 0) {
            int nextEvent = p1.TimeToNext;
            if (p2.TimeToNext >= 0) {
                if (nextEvent < 0)
                    nextEvent = p2.TimeToNext;
                else
                    nextEvent = Math.Min(nextEvent, p2.TimeToNext);
            }
            if (nextEvent < 0 || nextEvent >= timeLeft) {
                return totalFlow;
            }
            p1.TimeToNext -= nextEvent;
            p2.TimeToNext -= nextEvent;
            timeLeft -= nextEvent;

            if (p1.TimeToNext == 0) {
                currentFlow += p1.Valve.Rate;
                totalFlow += timeLeft * p1.Valve.Rate;
            }
            if (p2.TimeToNext == 0) {
                currentFlow += p2.Valve.Rate;
                totalFlow += timeLeft * p2.Valve.Rate;
            }
            Console.WriteLine($"Minute {27 - timeLeft}: Current Flow = {currentFlow}, Total Flow = {totalFlow}");
            if (p1.TimeToNext == 0 && p2.TimeToNext == 0) {
                if (remaining.Count >= 2) {
                    var p1Candidates = GetCandidates(p1.Valve, remaining);
                    var p2Candidates = GetCandidates(p2.Valve, remaining);
                    /*                    if (p1.Valve.Name == "AA") {
                                            p1Candidates = new() { remaining.Where(r => r.Name == "JJ").First() };
                                            p2Candidates = new() { remaining.Where(r => r.Name == "DD").First() };
                                        } else if (p1.Valve.Name == "BB") {
                                            p1Candidates = new() { remaining.Where(r => r.Name == "CC").First() };
                                            p2Candidates = new() { remaining.Where(r => r.Name == "EE").First() };
                                        }
                    */
                    int maxSubFlow = int.MinValue;
                    foreach (var p1c in p1Candidates) {
                        remaining.Remove(p1c);
                        foreach (var p2c in p2Candidates.Where(c => c != p1c)) {
                            remaining.Remove(p2c);
                            if (p1c.Name == "JJ" && p2c.Name == "DD") {
                                ;
                            }
                            var subFlow = SolveNew(
                                new() { Valve = p1c, TimeToNext = p1.Valve.Distance[p1c] },
                                new() { Valve = p2c, TimeToNext = p2.Valve.Distance[p2c] },
                                timeLeft - 1,
                                remaining,
                                currentFlow);
                            if (subFlow == 1789) {
                                ;
                            }
                            maxSubFlow = Math.Max(maxSubFlow, subFlow);
                            remaining.Add(p2c);
                        }
                        remaining.Add(p1c);
                    }
                    return totalFlow + maxSubFlow;
                } else if (remaining.Count == 1) {
                    if (p1.Valve.Distance[remaining[0]] < p2.Valve.Distance[remaining[0]]) {
                        p1.TimeToNext = p1.Valve.Distance[remaining[0]];
                        p1.Valve = remaining[0];
                        p2.TimeToNext = -1;
                    } else {
                        p2.TimeToNext = p2.Valve.Distance[remaining[0]];
                        p2.Valve = remaining[0];
                        p1.TimeToNext = -1;
                    }
                    remaining.Clear();
                    return totalFlow + SolveNew(p1, p2, timeLeft - 1, remaining, currentFlow);
                } else {
                    return totalFlow;
                }
            } else if (p1.TimeToNext == 0) {
                if (remaining.Count > 0) {
                    var p1Candidates = GetCandidates(p1.Valve, remaining);
                    if (p2.Valve.Name == "JJ" && p2.Valve.Name == "DD") {
                        ;
                    }
                    /*                    if (p1.Valve.Name == "JJ") {
                                            p1Candidates = new() { remaining.Where(r => r.Name == "BB").First() };
                                        }
                    */
                    int maxSubFlow = int.MinValue;
                    p2.TimeToNext -= 1;
                    foreach (var p1c in p1Candidates) {
                        remaining.Remove(p1c);
                        var subFlow = SolveNew(
                            new() { Valve = p1c, TimeToNext = p1.Valve.Distance[p1c] },
                            p2,
                            timeLeft - 1,
                            remaining,
                            currentFlow);
                        maxSubFlow = Math.Max(maxSubFlow, subFlow);
                        remaining.Add(p1c);
                    }
                    return totalFlow + maxSubFlow;
                } else {
                    p1.TimeToNext = -1;
                    p2.TimeToNext -= 1;
                    return totalFlow + SolveNew(p1, p2, timeLeft - 1, remaining, currentFlow);
                }
            } else if (p2.TimeToNext == 0) {
                if (remaining.Count > 0) {
                    var p2Candidates = GetCandidates(p2.Valve, remaining);
                    if (p2.Valve.Name == "JJ" && p2.Valve.Name == "DD") {
                        ;
                    }
                    /*                    if (p2.Valve.Name == "DD") {
                                            p2Candidates = new() { remaining.Where(r => r.Name == "HH").First() };
                                        }
                    */
                    int maxSubFlow = int.MinValue;
                    p1.TimeToNext -= 1;
                    foreach (var p2c in p2Candidates) {
                        remaining.Remove(p2c);
                        var subFlow = SolveNew(
                            p1,
                            new() { Valve = p2c, TimeToNext = p2.Valve.Distance[p2c] },
                            timeLeft - 1,
                            remaining,
                            currentFlow);
                        maxSubFlow = Math.Max(maxSubFlow, subFlow);
                        remaining.Add(p2c);
                    }
                    return totalFlow + maxSubFlow;
                } else {
                    p1.TimeToNext = -1;
                    p2.TimeToNext = -1;
                    return totalFlow + SolveNew(p1, p2, timeLeft - 1, remaining, currentFlow);
                }
            }
        }
        return totalFlow;
    }

    static int SolveNew2(Player p1, Player p2, int timeLeft, List<Valve> remaining, int currentFlow, List<Valve> path1, List<Valve> path2) {
        int totalFlow = 0;
        if (path1.Any(p => remaining.Contains(p))) {
            ;
        }
        if (path2.Any(p => remaining.Contains(p))) {
            ;
        }
        if (timeLeft > 0) {
            int nextEvent = p1.TimeToNext;
            if (p2.TimeToNext >= 0) {
                if (nextEvent < 0)
                    nextEvent = p2.TimeToNext;
                else
                    nextEvent = Math.Min(nextEvent, p2.TimeToNext);
            }
            if (nextEvent < 0 || nextEvent >= timeLeft) {
                return totalFlow;
            }
            p1.TimeToNext -= nextEvent;
            p2.TimeToNext -= nextEvent;
            timeLeft -= nextEvent;

            if (p1.TimeToNext == 0) {
                currentFlow += p1.Valve.Rate;
                totalFlow += timeLeft * p1.Valve.Rate;
            }
            if (p2.TimeToNext == 0) {
                currentFlow += p2.Valve.Rate;
                totalFlow += timeLeft * p2.Valve.Rate;
            }
            //Console.WriteLine($"Minute {27 - timeLeft}: Current Flow = {currentFlow}, Total Flow = {totalFlow}");

            List<Valve> p1Candidates, p2Candidates;
            if (p1.TimeToNext == 0 && p2.TimeToNext == 0) {
                if (remaining.Count >= 2) {
                    p1Candidates = GetCandidates(p1.Valve, remaining);
                    p2Candidates = GetCandidates(p2.Valve, remaining);
                } else if (remaining.Count == 1) {
                    if (p1.Valve.Distance[remaining[0]] < p2.Valve.Distance[remaining[0]]) {
                        p1Candidates = [remaining[0]];
                        p2Candidates = [p2.Valve];
                    } else {
                        p1Candidates = [p1.Valve];
                        p2Candidates = [remaining[0]];
                    }
                } else {
                    return totalFlow;
                }
            } else if (p1.TimeToNext == 0) {
                if (remaining.Count > 0) {
                    p1Candidates = GetCandidates(p1.Valve, remaining);
                    p2Candidates = [p2.Valve];
                } else {
                    return totalFlow;
                }
            } else { // if (p2.TimeToNext == 0) {
                if (remaining.Count > 0) {
                    p1Candidates = [p1.Valve];
                    p2Candidates = GetCandidates(p2.Valve, remaining);
                } else {
                    return totalFlow;
                }
            }

            p1.TimeToNext -= 1;
            p2.TimeToNext -= 1;
            var bestPath1 = new List<Valve>();
            var bestPath2 = new List<Valve>();
            var maxSubFlow = int.MinValue;
            foreach (var p1vc in p1Candidates) {
                var path11 = new List<Valve>();
                Player p1c;
                if (p1vc == p1.Valve) {
                    p1c = p1;
                } else {
                    path11.Add(p1vc);
                    p1c = new() { Valve = p1vc, TimeToNext = p1.Valve.Distance[p1vc] };
                }

                foreach (var p2vc in p2Candidates.Where(c => c != p1vc)) {
                    var path21 = new List<Valve>();
                    Player p2c;
                    if (p2vc == p2.Valve) {
                        p2c = p2;
                    } else {
                        path21.Add(p2vc);
                        p2c = new() { Valve = p2vc, TimeToNext = p2.Valve.Distance[p2vc] };
                    }
                    var subFlow = SolveNew2(
                        p1c,
                        p2c,
                        timeLeft - 1,
                        remaining.Where(r => r != p1vc && r != p2vc).ToList(),
                        currentFlow,
                        path11, path21);
                    if (subFlow > maxSubFlow) {
                        maxSubFlow = subFlow;
                        bestPath1 = new(path11);
                        bestPath2 = new(path21);
                    }
                }
            }
            path1.AddRange(bestPath1);
            path2.AddRange(bestPath2);
            totalFlow += maxSubFlow;
        }
        return totalFlow;
    }

    public override object Part2(PuzzleInput input) {
        long result = 0;

        Dictionary<string, Valve> valves = new();
        foreach (var line in input.AsLineArray) {
            var match = s_regex.Match(line);
            var valve = GetOrAddValve(valves, match.Groups[1].Value, int.Parse(match.Groups[2].Value));
            valve.Next.Add(GetOrAddValve(valves, match.Groups[3].Value));
            foreach (object c in match.Groups[5].Captures) {
                valve.Next.Add(GetOrAddValve(valves, c.ToString()));
            }
        }

        var valveList = valves.Values.ToList();
        valveList.ForEach(v => v.CalcDistances());

        int timeleft = 26;
        result = Solve2(valves["AA"], valveList.Where(v => v.Rate > 0).ToList(), timeleft);
        return result;
    }

    static bool IsBitSet(int bit, uint state) => (state & (1U << bit)) != 0;
    static uint SetBit(int bit, uint state) => state |= 1U << bit;
    static uint ClearBit(int bit, uint state) => state &= ~(1U << bit);
}
