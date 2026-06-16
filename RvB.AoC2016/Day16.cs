namespace RvB.AoC2016;

public class Day16 : AoCDay {
    private static bool[] DragonCurve(int l) {
        var b = new bool[l];
        for (var k = 0; k < l - 3; k += 4) {
            b[k] = false;
            b[k + 1] = b[k / 2];
            b[k + 2] = true;
            b[k + 3] = b[(k + 2) / 2];
        }
        return b;
    }

    public override object? Part1(PuzzleInput input) {
        var state1 = input.AsStringRange().Select(c => c == '1').ToArray();
        var state2 = state1.Reverse().Select(c => !c).ToArray();

        int n = 272; // => 17 * 2^4 => 4 rounds for checksum

        var separators = DragonCurve(16);
        int sepIndex = 0;

        var result = string.Empty;

        var count = 16;
        var index = 0;

        bool checksum = true;
        while (n > 0) {
            if (!ProcessString(state1))
                break;
            if (!ProcessChar(separators[sepIndex++])) {
                break;
            }
            if (!ProcessString(state2)) {
                break;
            }
            if (!ProcessChar(separators[sepIndex++])) {
                break;
            }
        }
        return result;

        bool ProcessString(bool[] s) {
            foreach (var c in s) {
                if (!ProcessChar(c)) {
                    return false;
                }
            }
            return true;
        }

        bool ProcessChar(bool c) {
            if (n <= 0)
                return false;
            if (c)
                checksum = !checksum;
            if (++index == count) {
                result += (checksum) ? '1' : '0';
                checksum = true;
                index = 0;
            }
            n -= 1;
            return n > 0;
        }
    }

    public override object? Part2(PuzzleInput input) {
        var state1 = input.AsStringRange().Select(c => c == '1').ToArray();
        var state2 = state1.Reverse().Select(c => !c).ToArray();

        int n = 35_651_584; // => 17 * 2^21 (2_097_152) => 21 rounds for checksum

        var separators = DragonCurve(2_097_152);
        int sepIndex = 0;

        var result = string.Empty;

        var count = 2_097_152;
        var index = 0;

        bool parity = true;

        while (n > 0) {
            if (!ProcessString(state1))
                break;
            if (!ProcessChar(separators[sepIndex++])) {
                break;
            }
            if (!ProcessString(state2)) {
                break;
            }
            if (!ProcessChar(separators[sepIndex++])) {
                break;
            }
        }
        return result;

        bool ProcessString(bool[] s) {
            foreach (var c in s)
                if (!ProcessChar(c))
                    return false;
            return true;
        }

        bool ProcessChar(bool c) {
            if (n <= 0)
                return false;
            if (c)
                parity = !parity;
            if (++index == count) {
                result += (parity) ? '1' : '0';
                parity = true;
                index = 0;
            }
            n -= 1;
            return n > 0;
        }
    }
}
