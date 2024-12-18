namespace RvB.AoC2020;

class Day25 : AoCDay {
    public override object Part1(PuzzleInput input) {
        const int Divisor = 20201227;
        const int InitSubjectNr = 7;

        int pubKey1 = 12092626;
        int pubKey2 = 4707356;

        long v = 1;
        int secretKey;
        int publicKey;
        for (int i = 1; ; i++) {
            v = (v * InitSubjectNr) % Divisor;
            if (v == pubKey1) {
                publicKey = pubKey2;
                secretKey = i;
                break;
            } else if (v == pubKey2) {
                publicKey = pubKey1;
                secretKey = i;
                break;
            }
        }
        v = 1;
        for (int i = 0; i < secretKey; ++i) {
            v = (v * publicKey) % Divisor;
        }
        return v;
    }
}
