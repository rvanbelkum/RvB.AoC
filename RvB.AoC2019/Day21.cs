namespace RvB.AoC2019;

public class Day21 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var code = input.AsStringRange().Split(",").ToNumberArray<long>();
        var comp = new IntcodeInterpreter(code);

        /*
         * Jump if 
         *  NOT A (&& D)
         * or 
         *  NOT B && D
         * or
         *  NOT C && D
         */
        var springScript = "NOT A J\nNOT B T\nOR T J\nNOT C T\nOR T J\nAND D J\nWALK\n";
        var springScriptIndex = 0;
        long result = 0;
        comp.Execute(Reader, Writer);

        return result;

        long Reader(CancellationToken token) {
            if (springScriptIndex < springScript.Length) {
                return springScript[springScriptIndex++];
            }
            return 0;
        }
        void Writer(long value, CancellationToken token) {
            result = value;
        }
    }

    public override object? Part2(PuzzleInput input) {
        var code = input.AsStringRange().Split(",").ToNumberArray<long>();
        var comp = new IntcodeInterpreter(code);

        /*
         * We need to also check if H is ground, not just D.
         * Because we're trying to decide if jumping early is better. If H is not ground then there need to be two jumps
         * between A and H. We could jump now, land at D and then jump instantly to land at H. But H isn't ground,
         * we have to jump sometime after D, so either at E or F or G.
         * But if H is empty and D is ground, we can't jump instantly after landing, which means E is safe walk to walk to,
         * and if E is safe to walk to then we can jump into that tile on the next turn.
         */
        var springScript = "NOT B J\nNOT C T\nOR T J\nAND D J\nAND H J\nNOT A T\nOR T J\nRUN\n";
        var springScriptIndex = 0;
        long result = 0;
        comp.Execute(Reader, Writer);

        return result;

        long Reader(CancellationToken token) {
            if (springScriptIndex < springScript.Length) {
                return springScript[springScriptIndex++];
            }
            return 0;
        }
        void Writer(long value, CancellationToken token) {
            result = value;
        }
    }
}
