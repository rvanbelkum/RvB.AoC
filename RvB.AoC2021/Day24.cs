using Microsoft.Win32;
using RvB;
using System.Collections.Generic;

namespace RvB.AoC2021;

public class Day24 : AoCDay {
    int MonadPart(int z, int[] n, int d) {
        /*
         * inp w
         * mul x 0
         * add x z
         * mod x 26
         * div z n0
         * add x n1
         * eql x w
         * eql x 0
         * mul y 0
         * add y 25
         * mul y x
         * add y 1
         * mul z y
         * mul y 0
         * add y w
         * add y n2
         * mul y x
         * add z y
         */
        var x = z.Modulo(26) + n[1];
        z /= n[0];
        if (x != d) {
            z *= 26;
            z += d + n[2];
        }
        return z;
    }

    void BuildDependencies(int i, int[][] parameters, List<int> outcomes, Dictionary<int, List<(int, int)>>[] solutionPerLevel) {
        var solutions = new Dictionary<int, List<(int, int)>>();

        var n0 = parameters[i][0];
        var n1 = parameters[i][1];
        var n2 = parameters[i][2];
        for (var w = 9; w > 0; w--) {
            foreach (var z in outcomes) {
                foreach (var a in Enumerable.Range(0, n0)) {
                    var pz = z * n0 + a;
                    if (pz % 26 + n1 == w) {
                        if (pz / n0 == z) {
                            if (!solutions.TryGetValue(pz, out var col)) {
                                col = [(w, z)];
                                solutions[pz] = col;
                            } else
                                col.Add((w, z));
                        }
                    }
                    pz = (z - w - n2) / 26 * n0 + a;
                    if (pz % 26 + n1 != w) {
                        if (pz / n0 * 26 + w + n2 == z) {
                            if (!solutions.TryGetValue(pz, out var col)) {
                                col = [(w, z)];
                                solutions[pz] = col;
                            } else
                                col.Add((w, z));
                        }
                    }
                }
            }
        }
        solutionPerLevel[i] = solutions;
        if (i > 0) {
            BuildDependencies(i - 1, parameters, [.. solutions.Keys], solutionPerLevel);
        }
    }

    long SolveP(int i, int z, int[] sol, bool largest, Dictionary<int, List<(int, int)>>[] solutionPerLevel) {
        if (i == 14) {
            long result = 0;
            sol.ForEach(x => { result = 10 * result + x; });
            return result;
        }
        foreach (var (w, nz) in solutionPerLevel[i][z].OrderBy(p => largest ? -p.Item1 : p.Item1)) {
            var ans = SolveP(i + 1, nz, [.. sol, w], largest, solutionPerLevel);
            if (ans != 0) {
                return ans;
            }
        }
        return 0;
    }

    long Solve(int[][] parameters, bool largest) {
        var solutionPerLevel = new Dictionary<int, List<(int, int)>>[14];
        BuildDependencies(13, parameters, [0], solutionPerLevel);
        return SolveP(0, 0, [], largest, solutionPerLevel);
    }

    int[][] _parameters = [
        [ 1,  13, 15],
        [ 1,  13, 16],
        [ 1,  10,  4],
        [ 1,  15, 14],
        [26,  -8,  1],
        [26, -10,  5],
        [ 1,  11,  1],
        [26,  -3,  3],
        [ 1,  14,  3],
        [26,  -4,  7],
        [ 1,  14,  5],
        [26,  -5, 13],
        [26,  -8,  3],
        [26, -11, 10],
    ];

    public override object Part1(PuzzleInput input) {
        long result = 0;

        result = Solve(_parameters, true);

        return result;
    }

    public override object Part2(PuzzleInput input) {
        long result = 0;

        result = Solve(_parameters, false);

        return result;
    }
}
