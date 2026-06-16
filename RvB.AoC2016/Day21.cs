namespace RvB.AoC2016;

public class Day21 : AoCDay {
    /*
     * swap position X with position Y
     *      means that the letters at indexes X and Y (counting from 0) should be swapped.
     * swap letter X with letter Y
     *      means that the letters X and Y should be swapped (regardless of where they appear in the string).
     * rotate left/right X steps
     *      means that the whole string should be rotated; for example, one right rotation would turn abcd into dabc.
     * rotate based on position of letter X
     *      means that the whole string should be rotated to the right based on the index of letter X (counting from 0)
     *      as determined before this instruction does any rotations.
     *      Once the index is determined, rotate the string to the right one time, plus a number of times equal to that index,
     *      plus one additional time if the index was at least 4.
     * reverse positions X through Y
     *      means that the span of letters at indexes X through Y (including the letters at X and Y) should be reversed in order.
     * move position X to position Y
     *      means that the letter which is at index X should be removed from the string, then inserted such that it ends up at index Y.
     */

    private static void Move(Span<char> password, int x, int y) {
        Span<char> tmpPassword = stackalloc char[password.Length];
        tmpPassword = new char[password.Length];
        var i = 0;
        var j = 0;
        tmpPassword[y] = password[x];
        while (i < password.Length && j < password.Length) {
            if (i == y)
                i += 1;
            if (j == x)
                j += 1;
            tmpPassword[i] = password[j];
            i += 1;
            j += 1;
        }
        tmpPassword.CopyTo(password);
    }

    private static void Rotate(Span<char> password, int r) {
        Span<char> tmpPassword = stackalloc char[password.Length];
        if (r < 0)
            r += password.Length;
        else if (r >= password.Length)
            r -= password.Length;
        for (int i = 0; i < password.Length; i += 1) {
            tmpPassword[(i + r) % password.Length] = password[i];
        }
        tmpPassword.CopyTo(password);
    }

    private static void Reverse(Span<char> password, int i1, int i2) {
        for (int i = i1; i <= (i1 + i2) / 2; i += 1) {
            (password[i], password[i1 + i2 - i]) = (password[i1 + i2 - i], password[i]);
        }
    }

    public override object? Part1(PuzzleInput input) {
        var password = "abcdefgh".ToCharArray().AsSpan();

        foreach (var instruction in input.GetLines()) {
            var enumerable = instruction.Split(' ');
            enumerable.TryTake(out var operation);
            if (operation.SequenceEqual("swap")) {
                enumerable.TryTake(out var which);
                int x, y;
                if (which.SequenceEqual("position")) {
                    enumerable.TryTake(out x);
                    enumerable.Skip(2).TryTake(out y);
                } else {
                    enumerable.TryTake(out var a);
                    enumerable.Skip(2).TryTake(out var b);
                    x = password.IndexOf(a);
                    y = password.IndexOf(b);
                }
                (password[x], password[y]) = (password[y], password[x]);
            } else if (operation.SequenceEqual("rotate")) {
                enumerable.TryTake(out var direction);
                int r;
                if (direction.SequenceEqual("based")) {
                    var a = enumerable.Last();
                    r = password.IndexOf(a);
                    if (r >= 4)
                        r += 2;
                    else
                        r += 1;
                } else {
                    enumerable.TryTake(out r);
                    if (direction.SequenceEqual("left")) {
                        r = -r;
                    }
                }
                Rotate(password, r);
            } else if (operation.SequenceEqual("reverse")) {
                var enumerable1 = enumerable.Skip(1);
                enumerable1.TryTake(out int i1);
                enumerable1.Skip(1).TryTake(out int i2);
                Reverse(password, i1, i2);
            } else { //move
                var enumerable1 = enumerable.Skip(1);
                enumerable1.TryTake(out int x);
                enumerable1.Skip(2).TryTake(out int y);
                Move(password, x, y);
            }
        }
        return password.ToString();
    }

    public override object? Part2(PuzzleInput input) {
        var scrambledPassword = "fbgdceah".ToCharArray().AsSpan();
        int[] basedRotations = [-1, -1, -6, -2, -7, -3, 0, -4];

        foreach (var instruction in input.GetLines().Reverse()) {
            var enumerable = instruction.Split(' ');
            enumerable.TryTake(out var operation);
            if (operation.SequenceEqual("swap")) {
                enumerable.TryTake(out var which);
                int x, y;
                if (which.SequenceEqual("position")) {
                    enumerable.TryTake(out x);
                    enumerable.Skip(2).TryTake(out y);
                } else {
                    enumerable.TryTake(out var a);
                    enumerable.Skip(2).TryTake(out var b);
                    x = scrambledPassword.IndexOf(a);
                    y = scrambledPassword.IndexOf(b);
                }
                (scrambledPassword[x], scrambledPassword[y]) = (scrambledPassword[y], scrambledPassword[x]);
            } else if (operation.SequenceEqual("rotate")) {
                enumerable.TryTake(out var direction);
                int r;
                if (direction.SequenceEqual("based")) {
                    var a = enumerable.Last();
                    r = scrambledPassword.IndexOf(a);
                    r = basedRotations[r];
                } else {
                    enumerable.TryTake(out r);
                    if (direction.SequenceEqual("right")) {
                        r = -r;
                    }
                }
                Rotate(scrambledPassword, r);
            } else if (operation.SequenceEqual("reverse")) {
                var enumerable1 = enumerable.Skip(1);
                enumerable1.TryTake(out int i1);
                enumerable1.Skip(1).TryTake(out int i2);
                Reverse(scrambledPassword, i1, i2);
            } else { //move
                var enumerable1 = enumerable.Skip(1);
                enumerable1.TryTake(out int x);
                enumerable1.Skip(2).TryTake(out int y);
                Move(scrambledPassword, y, x);
            }
        }
        return scrambledPassword.ToString();
    }
}
