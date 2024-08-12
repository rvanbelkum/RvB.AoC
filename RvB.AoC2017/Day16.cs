using System;

namespace RvB.AoC2017;

public class Day16 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var programs = Enumerable.Range(0, 16).Select(r => (char)('a' + r)).ToArray();
        foreach (var move in input.AsSpan().Split(',')) {
            switch (move[0]) {
                case 's': {
                        var size = int.Parse(move.Slice(1));
                        programs = [.. programs[(programs.Length - size)..], .. programs[0..(programs.Length - size)]];
                        break;
                    }
                case 'x': {
                        var (p1, p2) = move.Slice(1).Split('/');
                        var (ip1, ip2) = (int.Parse(p1), int.Parse(p2));
                        (programs[ip1], programs[ip2]) = (programs[ip2], programs[ip1]);
                        break;
                    }
                case 'p': {
                        var (p1, p2) = (move[1], move[3]);
                        var ip1 = programs.AsSpan().IndexOfAny(p1, p2);
                        var ip2 = programs.AsSpan().Slice(ip1 + 1).IndexOfAny(p1, p2) + ip1 + 1;
                        (programs[ip1], programs[ip2]) = (programs[ip2], programs[ip1]);
                        break;
                    }
            }
        }
        return string.Join("", programs);
    }

    private char[] OneRound(ReadOnlySpan<char> input, char[] programs) {
        foreach (var move in input.Split(',')) {
            switch (move[0]) {
                case 's': {
                        var size = int.Parse(move.Slice(1));
                        programs = [.. programs[(programs.Length - size)..], .. programs[0..(programs.Length - size)]];
                        break;
                    }
                case 'x': {
                        var (p1, p2) = move.Slice(1).Split('/');
                        var (ip1, ip2) = (int.Parse(p1), int.Parse(p2));
                        (programs[ip1], programs[ip2]) = (programs[ip2], programs[ip1]);
                        break;
                    }
                case 'p': {
                        var (p1, p2) = (move[1], move[3]);
                        var ip1 = programs.AsSpan().IndexOfAny(p1, p2);
                        var ip2 = programs.AsSpan().Slice(ip1 + 1).IndexOfAny(p1, p2) + ip1 + 1;
                        (programs[ip1], programs[ip2]) = (programs[ip2], programs[ip1]);
                        break;
                    }
            }
        }
        return programs;
    }

    public override object? Part2(PuzzleInput input) {
        var programs = Enumerable.Range(0, 16).Select(r => (char)('a' + r)).ToArray();

        Dictionary<string, int> seen = [];
        int round = 0;
        var result = string.Empty;
        while (true) {
            programs = OneRound(input.Text, programs);
            var id = string.Join("", programs);
            if (seen.TryGetValue(id, out var inRound)) {
                var index = (1_000_000_000 - 1 - inRound) % (round - inRound) + inRound;
                result = seen.First(kv => kv.Value == index).Key;
                break;
            }
            seen.Add(id, round);
            round += 1;
        }
        return result;
    }
}
