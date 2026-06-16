namespace RvB.AoC2020;

class Day22 : AoCDay {
    public override object Part1(PuzzleInput input) {
        List<List<int>> decks = [];
        foreach (var section in input.AsSections()) {
            decks.Add(section.GetLines().Skip(1).Select(l => int.Parse(l)).ToList());
        }
        while (decks[0].Count > 0 && decks[1].Count > 0) {
            int winDeckNr = 0;
            if (decks[0][0] < decks[1][0]) {
                winDeckNr = 1;
            }
            decks[winDeckNr].Add(decks[winDeckNr][0]);
            decks[winDeckNr].Add(decks[1 - winDeckNr][0]);
            decks[winDeckNr].RemoveAt(0);
            decks[1 - winDeckNr].RemoveAt(0);
        }
        List<int> theDeck;
        if (decks[0].Count > 0)
            theDeck = decks[0];
        else
            theDeck = decks[1];
        int score = theDeck.Select((v, i) => (theDeck.Count - i) * v).Sum();
        return score;
    }

    static int SubGameWinner(List<int>[] decks) {
        var prevs = new List<string>();
        while (decks[0].Count > 0 && decks[1].Count > 0) {

            var key = string.Join(",", decks.Select((d, i) => $"P{i}:" + string.Join(",", d)));
            if (prevs.Contains(key))
                return 0;
            prevs.Add(key);

            int winDeckNr = 0;
            if (decks[0][0] < decks[1][0]) {
                winDeckNr = 1;
            }
            decks[winDeckNr].Add(decks[winDeckNr][0]);
            decks[winDeckNr].Add(decks[1 - winDeckNr][0]);
            decks[winDeckNr].RemoveAt(0);
            decks[1 - winDeckNr].RemoveAt(0);
        }
        if (decks[0].Count > 0)
            return 0;
        else
            return 1;
    }

    public override object Part2(PuzzleInput input) {
        List<List<int>> decks = [];
        foreach (var section in input.AsSections()) {
            decks.Add(section.GetLines().Skip(1).Select(l => int.Parse(l)).ToList());
        }
        while (decks[0].Count > 0 && decks[1].Count > 0) {
            int winDeckNr = 0;
            if (decks[0].Count > decks[0][0] && decks[1].Count > decks[1][0]) {
                var subDecks = new List<int>[] {
                    decks[0].Skip(1).Take(decks[0][0]).ToList(),
                    decks[1].Skip(1).Take(decks[1][0]).ToList()
                };
                winDeckNr = Day22.SubGameWinner(subDecks);
            } else if (decks[0][0] < decks[1][0]) {
                winDeckNr = 1;
            }
            decks[winDeckNr].Add(decks[winDeckNr][0]);
            decks[winDeckNr].Add(decks[1 - winDeckNr][0]);
            decks[winDeckNr].RemoveAt(0);
            decks[1 - winDeckNr].RemoveAt(0);
        }
        List<int> theDeck;
        if (decks[0].Count > 0)
            theDeck = decks[0];
        else
            theDeck = decks[1];
        int score = theDeck.Select((v, i) => (theDeck.Count - i) * v).Sum();
        return score;
    }
}
