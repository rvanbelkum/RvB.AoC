namespace RvB.AoC2020;

class Day12 : AoCDay {
    public override object Part1(PuzzleInput input) {
        int x = 0, y = 0;
        (int, int)[] dirs = new (int, int)[] { (1,0),(0,-1),(-1,0),(0,1) }; // Pairs of (x,y)
        int currDirIdx = 0;
        foreach (var instruction in input.GetLinesAsSpans()) {
            //Console.Write($"({x},{y}) => {instruction} => ");
            char instr = instruction[0];
            int value = int.Parse(instruction.Slice(1));
            switch (instr) {
                case 'N':
                    y -= value;
                    break;
                case 'S':
                    y += value;
                    break;
                case 'E':
                    x += value;
                    break;
                case 'W':
                    x -= value;
                    break;
                case 'L': {
                        value /= 90;
                        currDirIdx = (currDirIdx + value) % dirs.Length;
                    }
                    break;
                case 'R': {
                        value /= 90;
                        currDirIdx = (currDirIdx + dirs.Length - value) % dirs.Length;
                    }
                    break;
                case 'F':
                    x += value * dirs[currDirIdx].Item1;
                    y += value * dirs[currDirIdx].Item2;
                    break;
            }
            //Console.WriteLine($"({x},{y})");
        }
        return Math.Abs(x) + Math.Abs(y);
    }

    public override object Part2(PuzzleInput input) {
        int x = 0, y = 0;
        (int, int) waypoint = (10, -1);
        foreach (var instruction in input.GetLinesAsSpans()) {
            //Console.Write($"({x},{y}), W({waypoint.Item1},{waypoint.Item2}) => {instruction} => ");
            char instr = instruction[0];
            int value = int.Parse(instruction.Slice(1));
            switch (instr) {
                case 'N':
                    waypoint.Item2 -= value;
                    break;
                case 'S':
                    waypoint.Item2 += value;
                    break;
                case 'E':
                    waypoint.Item1 += value;
                    break;
                case 'W':
                    waypoint.Item1 -= value;
                    break;
                case 'L':
                case 'R': {
                        if (instr == 'R')
                            value = 360 - value;
                        value /= 90;
                        switch (value) {
                            case 1: waypoint = (waypoint.Item2, -waypoint.Item1); break;
                            case 2: waypoint = (-waypoint.Item1, -waypoint.Item2); break;
                            case 3: waypoint = (-waypoint.Item2, waypoint.Item1); break;
                        }
                    }
                    break;
                case 'F':
                    x += value * waypoint.Item1;
                    y += value * waypoint.Item2;
                    break;
            }
            //Console.WriteLine($"({x},{y}), W({waypoint.Item1},{waypoint.Item2})");
        }
        return Math.Abs(x) + Math.Abs(y);
    }
}
