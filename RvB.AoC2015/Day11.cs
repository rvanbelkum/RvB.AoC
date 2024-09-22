namespace RvB.AoC2015;

public class Day11 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var password = input.Text.ToCharArray();
        while (true) {
            var n = password.Length - 1;
            while (password[n] == 'z') {
                password[n] = 'a';
                n -= 1;
            }
            var c = (char)(password[n] + 1);
            if (c == 'i' || c == 'o' || c == 'l') {
                c = (char)(c + 1);
            }
            password[n] = c;
            bool hasIncrSeq = false;
            var doubleCount = 0;
            var lastDoubleIndex = -1;
            for (var i = 1; i < password.Length; i++) {
                if (i >= 2 && password[i - 2] + 1 == password[i - 1] && password[i - 1] + 1 == password[i]) {
                    hasIncrSeq = true;
                }
                if (password[i - 1] == password[i] && i > lastDoubleIndex + 1) {
                    doubleCount += 1;
                    lastDoubleIndex = i;
                }
            }
            if (doubleCount == 2 && hasIncrSeq) {
                break;
            }
        }
        return string.Join("", password);
    }

    public override object? Part2(PuzzleInput input) {
        var password = ((string)Part1(input)!).ToCharArray();
        while (true) {
            var n = password.Length - 1;
            while (password[n] == 'z') {
                password[n] = 'a';
                n -= 1;
            }
            var c = (char)(password[n] + 1);
            if (c == 'i' || c == 'o' || c == 'l') {
                c = (char)(c + 1);
            }
            password[n] = c;
            bool hasIncrSeq = false;
            var doubleCount = 0;
            var lastDoubleIndex = -1;
            for (var i = 1; i < password.Length; i++) {
                if (i >= 2 && password[i - 2] + 1 == password[i - 1] && password[i - 1] + 1 == password[i]) {
                    hasIncrSeq = true;
                }
                if (password[i - 1] == password[i] && i > lastDoubleIndex + 1) {
                    doubleCount += 1;
                    lastDoubleIndex = i;
                }
            }
            if (doubleCount == 2 && hasIncrSeq) {
                break;
            }
        }
        return string.Join("", password);
    }
}
