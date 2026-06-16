namespace RvB.AoC2018;

class Day08 : AoCDay {
    private class Tree {
        required public int[] items;
        public int idx = 0;
        public int metaDataSum = 0;
    }

    private static int ParseTree(Tree tree) {
        int sum = 0;
        int nrOfChildren = tree.items[tree.idx++];
        int nrOfMetaData = tree.items[tree.idx++];
        for (int c = 0; c < nrOfChildren; c++) {
            sum += ParseTree(tree);
        }
        for (int c = 0; c < nrOfMetaData; c++) {
            sum += tree.items[tree.idx++];
        }
        return sum;
    }

    public override object Part1(PuzzleInput input) {
        var tree = new Tree {
            items = input.AsStringRange().Split(' ').Select(x => int.Parse(x)).ToArray()
        };
        return ParseTree(tree);
    }

    static int ParseTree2(Tree tree) {
        int sum = 0;
        int nrOfChildren = tree.items[tree.idx++];
        int nrOfMetaData = tree.items[tree.idx++];
        if (nrOfChildren == 0) {
            for (int c = 0; c < nrOfMetaData; c++) {
                sum += tree.items[tree.idx++];
            }
        } else {
            int[] sums = new int[nrOfChildren];
            for (int c = 0; c < nrOfChildren; c++) {
                sums[c] = ParseTree2(tree);
            }
            for (int c = 0; c < nrOfMetaData; c++) {
                int metaData = tree.items[tree.idx++];
                if (metaData > 0 && metaData <= nrOfChildren) {
                    sum += sums[metaData - 1];
                }
            }
        }
        return sum;
    }

    public override object Part2(PuzzleInput input) {
        var tree = new Tree {
            items = input.AsStringRange().Split(' ').Select(x => int.Parse(x)).ToArray()
        };
        return ParseTree2(tree);
    }
}
