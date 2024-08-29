using RvB.Graphs;
using System.Diagnostics.CodeAnalysis;
using Pair = (int Generator, int Microchip);

namespace RvB.AoC2016;

public class Day11 : AoCDay {
    const int Polonium = 1;
    const int Thulium = 2;
    const int Promethium = 4;
    const int Ruthenium = 8;
    const int Cobalt = 16;

    const int Elerium = 32;
    const int Dilithium = 64;

    private readonly struct State {
        public int Elevator { get; }
        public ulong FloorItems { get; }
        public int Steps { get; }

        private static int[] s_indices = [0, 1, 2, 3, 4, 5, 6, 8, 9, 10, 11, 12, 13, 14];

        private string Id { get; }

        public State(int elevator, ulong floorItems, int steps) {
            Elevator = elevator;
            FloorItems = floorItems;
            Steps = steps;
            Id = Codify();
        }

        public bool IsEndState => (FloorItems & 0b11111111_11111111_11111111_11111111_11111111_11111111) == 0;

        public IEnumerable<(State, int)> GetNextStates() {
            for (int idir = 0; idir < 2; idir++) {
                int dir = idir == 0 ? 1 : -1;
                if (Elevator == 0 && dir == -1)
                    continue;
                if (Elevator == 3 && dir == 1)
                    continue;

                for (int i = 0; i < s_indices.Length - 1; i++) {
                    for (int j = i + 1; j < s_indices.Length; j++) {
                        if (TryMove(dir, s_indices[i], s_indices[j], out var newState2)) {
                            yield return (newState2, 1);
                        }
                    }
                    if (TryMove(dir, s_indices[i], out var newState1)) {
                        yield return (newState1, 1);
                    }
                }
            }
        }

        public bool TryMove(int dir, int item1, [MaybeNullWhen(false)] out State state) {
            int newElevator = Elevator + dir;

            ulong oldBit1 = 1ul << (Elevator * 16 + item1);
            ulong newBit1 = 1ul << (newElevator * 16 + item1);

            if ((FloorItems & oldBit1) == 0) {
                state = default;
                return false; // Item not on floor
            }

            ulong newFloorItems = FloorItems;
            newFloorItems &= ~oldBit1;
            newFloorItems |= newBit1;

            if (!IsValidFloor(newFloorItems)) {
                state = default;
                return false;
            }
            state = new(newElevator, newFloorItems, Steps + 1);
            return true;
        }

        public bool TryMove(int dir, int item1, int item2, [MaybeNullWhen(false)] out State state) {
            if ((item1 >= 8 && item2 < 8 && item2 != item1 - 8) || (item1 < 8 && item2 >= 8 && item1 != item2 - 8)) {
                // One is microchip, other is generator, and they are not of same kind
                state = default;
                return false;
            }

            int newElevator = Elevator + dir;

            ulong oldBit1 = 1ul << (Elevator * 16 + item1);
            ulong oldBit2 = 1ul << (Elevator * 16 + item2);

            ulong newBit1 = 1ul << (newElevator * 16 + item1);
            ulong newBit2 = 1ul << (newElevator * 16 + item2);

            if ((FloorItems & oldBit1) == 0 || (FloorItems & oldBit2) == 0) {
                state = default;
                return false; // Items not on floor
            }

            ulong newFloorItems = FloorItems;
            newFloorItems &= ~oldBit1;
            newFloorItems &= ~oldBit2;

            newFloorItems |= newBit1;
            newFloorItems |= newBit2;

            if (!IsValidFloor(newFloorItems)) {
                state = default;
                return false;
            }
            state = new(newElevator, newFloorItems, Steps + 1);
            return true;
        }

        private static bool IsValidFloor(ulong newFloorItems) {
            for (int i = 0; i < 4; i++) {
                int microchips = (int)(newFloorItems & 0xFF);
                newFloorItems >>= 8;
                int generators = (int)(newFloorItems & 0xFF);
                newFloorItems >>= 8;

                // If a floor contains a generator and a chip of different kinds,
                // the chip must be protected to avoid frying.
                // We can remove the microchips that are protected with & ~generators.
                int unprotected = microchips & ~generators;
                // Now if there are any generators too, then the unprotected ones would be fried.
                if (unprotected != 0 && generators != 0) {
                    return false;
                }
            }
            return true;
        }

        private string Codify() {
            var items = FloorItems;
            Pair[] pairs = new Pair[7];
            for (var floor = 0; floor < 4; floor += 1) {
                var m = items & 0xFF;
                var g = (items >> 8) & 0xFF;

                for (var b = 0; b < 8; b += 1) {
                    if ((m & 1) == 1) {
                        pairs[b] = (pairs[b].Generator, floor + 1);
                    }
                    if ((g & 1) == 1) {
                        pairs[b] = (floor + 1, pairs[b].Microchip);
                    }
                    m >>= 1;
                    g >>= 1;
                }
                items >>= 16;
            }
            return string.Join("", pairs.OrderBy(p => p.Generator).ThenBy(p => p.Microchip));
        }

        public bool Equals(State other) {
            if (Elevator != other.Elevator) 
                return false;
            return Id == other.Id;
            return Elevator == other.Elevator && FloorItems == other.FloorItems;
        }

        public override bool Equals(object? obj) {
            if (obj is State state)
                return Equals(state);
            return false;
        }

        public override int GetHashCode() {
            return HashCode.Combine(Elevator, FloorItems);
        }
    }

    public override object? Part1(PuzzleInput input) {
        uint[] generators = [
            Polonium + Thulium + Promethium + Ruthenium + Cobalt,
            0,
            0,
            0
        ];
        uint[] microchips = [
            Thulium + Ruthenium + Cobalt,
            Polonium + Promethium,
            0,
            0
        ];

        // First byte is microchips on floor 0, second is generators on floor 0, third is microchips on floor 1, etc.
        ulong initialState = 0;

        initialState = 0;
        for (int i = 0; i < 4; i++) {
            initialState = (initialState << 8) + microchips[3 - i];
            initialState = (initialState << 8) + generators[3 - i];
        }

        var state = new State(0, initialState, 0);
        return Dijkstra.CalcMinimalDistance(state, s => s.IsEndState, s => s.GetNextStates(), 0);
    }

    public override object? Part2(PuzzleInput input) {
        uint[] generators = [
            Polonium + Thulium + Promethium + Ruthenium + Cobalt + Elerium + Dilithium,
            0,
            0,
            0
        ];
        uint[] microchips = [
            Thulium + Ruthenium + Cobalt + Elerium + Dilithium,
            Polonium + Promethium,
            0,
            0
        ];

        // First byte is microchips on floor 0, second is generators on floor 0, third is microchips on floor 1, etc.
        ulong initialState = 0;

        initialState = 0;
        for (int i = 0; i < 4; i++) {
            initialState = (initialState << 8) + microchips[3 - i];
            initialState = (initialState << 8) + generators[3 - i];
        }

        var state = new State(0, initialState, 0);
        return Dijkstra.CalcMinimalDistance(state, s => s.IsEndState, s => s.GetNextStates(), 0);
    }
}
