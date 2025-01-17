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

    private readonly struct NewState {
        public readonly int Floor;
        public readonly ulong FloorItems;
        private readonly Pair[] _pairs;
        private readonly int _hashCode;

        public NewState(int floor, ulong floorItems) {
            Floor = floor;
            FloorItems = floorItems;
            _pairs = new Pair[s_bitsUsed];

            for (var f = 0; f < 4; f += 1) {
                var m = (int)(floorItems & 0xFF);
                var g = (int)((floorItems >> 8) & 0xFF);
                var bit = 1;
                for (var b = 0; b < s_bitsUsed; b += 1) {
                    if ((m & bit) == bit) {
                        _pairs[b].Microchip = f + 1;
                    }
                    if ((g & bit) == bit) {
                        _pairs[b].Generator = f + 1;
                    }
                    bit <<= 1;
                }
                floorItems >>= 16;
            }
            Array.Sort(_pairs, PairComparer);
            _hashCode = Floor;
            foreach (var (p1, p2) in _pairs) {
                _hashCode = HashCode.Combine(_hashCode, p1, p2);
            }
        }

        public override bool Equals([NotNullWhen(true)] object? obj) {
            if (obj is NewState state)
                return Floor == state.Floor && _pairs.SequenceEqual(state._pairs);
            return false;
        }

        public override int GetHashCode() {
            return _hashCode;
        }

        private static int PairComparer(Pair p1, Pair p2) {
            if (p1.Generator == p2.Generator)
                return p1.Microchip - p2.Microchip;
            return p1.Generator - p2.Generator;
        }
    }

    private static int[] s_indices = [];

    private static int s_bitsUsed;

    private static void SetBits(int bits) {
        s_bitsUsed = bits;
        s_indices = Enumerable.Range(0, bits).Concat(Enumerable.Range(8, bits)).ToArray();
    }

    private static bool IsEndState(ulong floorItems) => (floorItems & 0xFFFFFFFFFFFF) == 0;

    private static IEnumerable<(NewState, int)> GetNextStates(NewState state) {
        for (int dir = 1; dir >= -1; dir -= 2) {
            if (state.Floor == 0 && dir == -1)
                continue;
            if (state.Floor == 3 && dir == 1)
                continue;
            if (dir == -1) {
                // Don't bother bringing items down if all lower floors are empty
                if ((state.Floor == 1 && (state.FloorItems & 0xFFFF) == 0) || (state.Floor == 2 && (state.FloorItems & 0xFFFFFFFF) == 0)) {
                    continue;
                }
            }

            bool movedAnything = false;
            for (var pass = 0; pass < 2 && !movedAnything; pass += 1) {
                // If we can move two items up, don't bother moving one item up
                // If we can move one item down, don't bother moving two items down
                // pass = 0 tries the first, pass = 1 the other if applicable
                if ((pass == 0 && dir == 1) || (pass == 1 && dir == -1)) {
                    for (int i = 0; i < s_bitsUsed - 1; i++) {
                        for (int j = i + 1; j < s_bitsUsed; j++) {
                            // = Try to move two microchips
                            if (TryMove(dir, s_indices[i], s_indices[j], state, out var newState1)) {
                                movedAnything = true;
                                yield return (newState1, 1);
                            }
                        }
                        // = Try to move a microchip + matching generator
                        if (TryMove(dir, s_indices[i], s_indices[i] + 8, state, out var newState2)) {
                            movedAnything = true;
                            yield return (newState2, 1);
                        }
                    }
                    for (int i = 0; i < s_bitsUsed - 1; i++) {
                        // = Try to move two generators
                        for (int j = i + 1; j < s_bitsUsed; j++) {
                            if (TryMove(dir, s_indices[i + s_bitsUsed], s_indices[j + s_bitsUsed], state, out var newState2)) {
                                movedAnything = true;
                                yield return (newState2, 1);
                            }
                        }
                    }
                } else {
                    for (int i = 0; i < s_indices.Length - 1; i++) {
                        if (TryMove(dir, s_indices[i], state, out var newState1)) {
                            movedAnything = true;
                            yield return (newState1, 1);
                        }
                    }
                }
            }
        }
    }

    private static bool TryMove(int dir, int item1, NewState state, [MaybeNullWhen(false)] out NewState newState) {
        int newFloor = state.Floor + dir;

        var oldBit1 = 1ul << (state.Floor * 16 + item1);
        var newBit1 = 1ul << (newFloor * 16 + item1);

        if ((state.FloorItems & oldBit1) == 0) {
            newState = default;
            return false; // Item not on floor
        }

        var newFloorItems = state.FloorItems;
        newFloorItems &= ~oldBit1;
        newFloorItems |= newBit1;

        if (!IsValidFloor(newFloorItems)) {
            newState = default;
            return false;
        }
        newState = new(newFloor, newFloorItems);
        return true;
    }

    private static bool TryMove(int dir, int item1, int item2, NewState state, [MaybeNullWhen(false)] out NewState newState) {
        // Assert: One is microchip, other is generator, and they are not of same kind
        Debug.Assert((item1 >= 8 && item2 < 8 && item2 != item1 - 8) || (item1 < 8 && item2 >= 8 && item1 != item2 - 8) == false);

        var oldBits = (1ul << (state.Floor * 16 + item1)) | (1ul << (state.Floor * 16 + item2));
        if ((state.FloorItems & oldBits) != oldBits) {
            newState = default;
            return false; // Items not on floor
        }

        int newFloor = state.Floor + dir;
        var newBits = (1ul << (newFloor * 16 + item1)) | (1ul << (newFloor * 16 + item2));

        var newFloorItems = state.FloorItems;
        newFloorItems &= ~oldBits;
        newFloorItems |= newBits;

        if (!IsValidFloor(newFloorItems)) {
            newState = default;
            return false;
        }
        newState = new(newFloor, newFloorItems);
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
        SetBits(5);
        // First byte is microchips on floor 0, second is generators on floor 0, third is microchips on floor 1, etc.
        ulong initialState = 0;
        for (int i = 0; i < 4; i++) {
            initialState = (initialState << 8) + microchips[3 - i];
            initialState = (initialState << 8) + generators[3 - i];
        }

        NewState newState = new(0, initialState);

        return Dijkstra.CalcMinimalDistance(newState, s => IsEndState(s.FloorItems), s => GetNextStates(s), 0);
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
        SetBits(7);

        // First byte is microchips on floor 0, second is generators on floor 0, third is microchips on floor 1, etc.
        ulong initialState = 0;
        for (int i = 0; i < 4; i++) {
            initialState = (initialState << 8) + microchips[3 - i];
            initialState = (initialState << 8) + generators[3 - i];
        }

        NewState newState = new(0, initialState);
        return Dijkstra.CalcMinimalDistance(newState, s => IsEndState(s.FloorItems), s => GetNextStates(s), 0);
    }
}
