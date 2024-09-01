namespace RvB.AoC2016;

public class Day16 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var state = input.Text;
        var state2 = state.Reverse().Select(c => (char)(49 - c)).ToArray();

        int n = 272; // => 17 * 2^4 => 4 rounds for checksum
        int l = state.Length;
        var doubles = 0;
        while (l < n) {
            l = 2 * l + 1;
            doubles += 1;
        }
        var count = (int)Math.Pow(2, doubles);

        int[] seperators = [0, 0, 1, 0, 0, 1, 1, 0, 0, 0, 1, 1, 0, 1, 1];
        int sepIndex = 0;

        char[] result = new char[17];
        int resultIndex = 0;

        char[] buf = new char[4];
        var bufIndex = 0;
        while (n > 0) {
            foreach (var c in state) {
                Process(c);
            }
            Process((char)('0' + seperators[sepIndex++]));
            foreach (var c in state2) {
                Process(c);
            }
        }
        return null;

        void Process(char c) {
            buf[bufIndex++] = c;
            if (bufIndex == buf.Length) {
                Checksum();
                bufIndex = 0;
            }
            n -= 1;
        }
        void Checksum() {
            var tmpBuf = buf;
            while (tmpBuf.Length > 1) {
                var tmpBuf2 = new char[tmpBuf.Length / 2];
                for (int i = 0; i < tmpBuf.Length; i += 2) {
                    if (tmpBuf[i] == tmpBuf[i + 1]) {
                        tmpBuf2[i / 2] = '1';
                    } else {
                        tmpBuf2[i / 2] = '0';
                    }
                }
                tmpBuf = tmpBuf2;
            }
            result[resultIndex++] = tmpBuf[0];
        }
    }

    public override object? Part2(PuzzleInput input) {
        var state = input.Text;
        var state2 = state.Reverse().Select(c => (char)(49 - c)).ToArray();

        int n = 35_651_584; // => 17 * 2^21 => 21 rounds for checksum
        int l = state.Length;
        var doubles = 0;
        while (l < n) {
            l = 2 * l + 1;
            doubles += 1;
        }
        var count = (int)Math.Pow(2, doubles);
        while (count > 0) {
            count -= 1;
        }

        return null;
    }
}
