namespace RvB.AoC2021;

public class Day23 : AoCDay {
    enum AmphipodType { NONE, A, B, C, D }

    class Room {
        public readonly AmphipodType Type;
        public readonly int HallIndex;
        public readonly AmphipodType[] Slots;

        public Room(AmphipodType type, int hallIndex, int size = 2) {
            Type = type;
            HallIndex = hallIndex;
            Slots = new AmphipodType[size]; // 0 = top
        }

        public (AmphipodType, int) GetCandidate() {
            if (Slots[^1] == AmphipodType.NONE || Slots.All(s => s == AmphipodType.NONE || s == Type)) {
                return (AmphipodType.NONE, 0);
            }
            var slot = Slots.Select((s, i) => new { s, i }).Where(si => si.s != AmphipodType.NONE).First();
            Slots[slot.i] = AmphipodType.NONE;
            return (slot.s, slot.i);
        }

        public void UndoGetCandidate(AmphipodType candidate) {
            int slot = Slots.Select((s, i) => new { s, i }).Where(si => si.s == AmphipodType.NONE).Select(si => si.i).Last();
            Slots[slot] = candidate;
        }

        public bool CanReceive() {
            return Slots.All(s => s == AmphipodType.NONE || s == Type);
        }

        public int Receive() {
            if (!CanReceive()) {
                throw new Exception();
            }
            int slot = Slots.Select((s, i) => new { s, i }).Where(si => si.s == AmphipodType.NONE).Select(si => si.i).Last();
            Slots[slot] = Type;
            return slot;
        }

        public void UndoReceive() {
            int slot = Slots.Select((s, i) => new { s, i }).Where(si => si.s != AmphipodType.NONE).Select(si => si.i).First();
            Slots[slot] = AmphipodType.NONE;
        }

        public bool Complete() {
            return Slots.All(s => s == Type);
        }
    }

    class State {
        public static int[] Entrances = [2, 4, 6, 8];
        public AmphipodType[] HallTiles;
        public Room[] Rooms;


        public string Id => $"{string.Join("", HallTiles.AsEnumerable().Select(Map))}|{string.Join("", Rooms.AsEnumerable().Select(r => string.Join("", r.Slots.AsEnumerable().Select(Map))))}";

        public State(Room[] rooms) {
            HallTiles = Enumerable.Range(0, 11).Select(_ => AmphipodType.NONE).ToArray();
            Rooms = rooms;
        }

        public IEnumerable<int> GetFreeHallLocations(int startIndex) {
            for (var i = startIndex - 1; i >= 0; i -= 1) {
                if (Entrances.Contains(i))
                    continue;
                if (HallTiles[i] == AmphipodType.NONE) {
                    yield return i;
                } else {
                    break;
                }
            }
            for (var i = startIndex + 1; i < HallTiles.Length; i += 1) {
                if (Entrances.Contains(i))
                    continue;
                if (HallTiles[i] == AmphipodType.NONE) {
                    yield return i;
                } else {
                    break;
                }
            }
        }

        public IEnumerable<(AmphipodType type, int distance)> MoveToHallMoves() {
            foreach (var room in Rooms) {
                var (candidate, dist) = room.GetCandidate();
                if (candidate != AmphipodType.NONE) {
                    foreach (var i in GetFreeHallLocations(room.HallIndex)) {
                        HallTiles[i] = candidate;
                        yield return (candidate, dist + 1 + Math.Abs(i - room.HallIndex));
                        HallTiles[i] = AmphipodType.NONE;
                    }
                    room.UndoGetCandidate(candidate);
                }
            }
        }

        public IEnumerable<(AmphipodType type, int distance)> MoveToRoomMoves() {
            for (var index = 0; index < HallTiles.Length; index += 1) {
                if (HallTiles[index] != AmphipodType.NONE) {
                    var candidate = HallTiles[index];
                    var homeRoomIndex = (int)candidate - 1;
                    if (Rooms[homeRoomIndex].CanReceive()) {
                        var roomEntrance = Entrances[homeRoomIndex];
                        int idx1, idx2;
                        if (index < roomEntrance) {
                            idx1 = index + 1;
                            idx2 = roomEntrance + 1;
                        } else {
                            idx1 = roomEntrance;
                            idx2 = index;
                        }
                        if (HallTiles[idx1..idx2].All(t => t == AmphipodType.NONE)) {
                            var dist = Rooms[homeRoomIndex].Receive();
                            HallTiles[index] = AmphipodType.NONE;
                            yield return (candidate, dist + 1 + idx2 - idx1);
                            HallTiles[index] = candidate;
                            Rooms[homeRoomIndex].UndoReceive();
                        }
                    }
                }
            }
        }

        public bool Finished() {
            return Rooms.All(r => r.Complete());
        }

        private static string Map(AmphipodType t) => t == AmphipodType.NONE ? "." : t.ToString();

        /*
         * #############
         * #0.2.4.6.8..#
         * ###B#C#B#D###
         *   #A#D#C#A#
         *   #########
         */
        public void Print() {
            Console.WriteLine(new string('#', HallTiles.Length + 2));
            Console.WriteLine($"#{string.Join("", HallTiles.AsEnumerable().Select(Map))}#");
            Console.WriteLine($"###{Map(Rooms[0].Slots[0])}#{Map(Rooms[1].Slots[0])}#{Map(Rooms[2].Slots[0])}#{Map(Rooms[3].Slots[0])}###");
            Console.WriteLine($"  #{Map(Rooms[0].Slots[1])}#{Map(Rooms[1].Slots[1])}#{Map(Rooms[2].Slots[1])}#{Map(Rooms[3].Slots[1])}#");
        }
    }

    static AmphipodType Map(char c)
        => c switch { 'A' => AmphipodType.A, 'B' => AmphipodType.B, 'C' => AmphipodType.C, 'D' => AmphipodType.D, _ => throw new ArgumentException() };

    static Dictionary<AmphipodType, int> s_effort = new() {
        [AmphipodType.A] = 1, [AmphipodType.B] = 10, [AmphipodType.C] = 100, [AmphipodType.D] = 1000
    };

    private int Solve(State state, int effort, Dictionary<string, int> cache, ref int totalMinEffort) {
        //state.Print(); Console.WriteLine();
        if (state.Finished()) {
            if (effort < totalMinEffort)
                totalMinEffort = effort;
            return 0;
        }
        if (cache.TryGetValue(state.Id, out var result)) {
            return result;
        }
        int minEffort = 1_000_000;
        foreach (var (candidate, distance) in state.MoveToHallMoves()) {
            var moveEffort = distance * s_effort[candidate];
            var e = moveEffort + Solve(state, effort + moveEffort, cache, ref totalMinEffort);
            if (e < minEffort)
                minEffort = e;
        }
        foreach (var (candidate, distance) in state.MoveToRoomMoves()) {
            var moveEffort = distance * s_effort[candidate];
            var e = moveEffort + Solve(state, effort + moveEffort, cache, ref totalMinEffort);
            if (e < minEffort)
                minEffort = e;
        }
        cache[state.Id] = minEffort;
        return minEffort;
    }

    public override object Part1(PuzzleInput input) {
        long result = 0;

        var (_, roomLine1, roomLine2) = input.GetLines().Skip(1).SkipLast(1);

        var rooms = new Room[] {
            new(AmphipodType.A, 2),
            new(AmphipodType.B, 4),
            new(AmphipodType.C, 6),
            new(AmphipodType.D, 8)
        };
        rooms[0].Slots[0] = Map(roomLine1[3]);
        rooms[0].Slots[1] = Map(roomLine2[3]);
        rooms[1].Slots[0] = Map(roomLine1[5]);
        rooms[1].Slots[1] = Map(roomLine2[5]);
        rooms[2].Slots[0] = Map(roomLine1[7]);
        rooms[2].Slots[1] = Map(roomLine2[7]);
        rooms[3].Slots[0] = Map(roomLine1[9]);
        rooms[3].Slots[1] = Map(roomLine2[9]);

        var state = new State(rooms);

        int minEffort = int.MaxValue;
        Dictionary<string, int> cache = [];

        result = Solve(state, 0, cache, ref minEffort);

        return result;
    }

    public override object Part2(PuzzleInput input) {
        long result = 0;

        var (_, roomLine1, roomLine2) = input.GetLines().Skip(1).SkipLast(1);

        var rooms = new Room[] {
            new(AmphipodType.A, 2, 4),
            new(AmphipodType.B, 4, 4),
            new(AmphipodType.C, 6, 4),
            new(AmphipodType.D, 8, 4)
        };
        /* #D#C#B#A#
         * #D#B#A#C#
         */
        rooms[0].Slots[0] = Map(roomLine1[3]);
        rooms[0].Slots[1] = AmphipodType.D;
        rooms[0].Slots[2] = AmphipodType.D;
        rooms[0].Slots[3] = Map(roomLine2[3]);
        rooms[1].Slots[0] = Map(roomLine1[5]);
        rooms[1].Slots[1] = AmphipodType.C;
        rooms[1].Slots[2] = AmphipodType.B;
        rooms[1].Slots[3] = Map(roomLine2[5]);
        rooms[2].Slots[0] = Map(roomLine1[7]);
        rooms[2].Slots[1] = AmphipodType.B;
        rooms[2].Slots[2] = AmphipodType.A;
        rooms[2].Slots[3] = Map(roomLine2[7]);
        rooms[3].Slots[0] = Map(roomLine1[9]);
        rooms[3].Slots[1] = AmphipodType.A;
        rooms[3].Slots[2] = AmphipodType.C;
        rooms[3].Slots[3] = Map(roomLine2[9]);

        var state = new State(rooms);

        int minEffort = int.MaxValue;
        Dictionary<string, int> cache = [];

        result = Solve(state, 0, cache, ref minEffort);

        return result;
    }
}
