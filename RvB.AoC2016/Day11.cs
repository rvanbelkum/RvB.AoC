using RvB.Collections;
using RvB.Graphs;

using Floor = System.Collections.Generic.HashSet<int>;

namespace RvB.AoC2016;

public class Day11 : AoCDay {
#pragma warning disable IDE1006 // Naming Styles
    const int polonium_generator = 1;
    const int thulium_generator = 2;
    const int promethium_generator = 4;
    const int ruthenium_generator = 8;
    const int cobalt_generator = 16;

    const int polonium_microchip = polonium_generator + 32;
    const int thulium_microchip = thulium_generator + 32;
    const int promethium_microchip = promethium_generator + 32;
    const int ruthenium_microchip = ruthenium_generator + 32;
    const int cobalt_microchip = cobalt_generator + 32;
#pragma warning restore IDE1006 // Naming Styles

    public override object? Part1(PuzzleInput input) {
        /*
The first floor contains a 
        polonium generator, 
        thulium generator,
        promethium generator,
        ruthenium generator,
        cobalt generator, 
        thulium-compatible microchip,
        ruthenium-compatible microchip,
        cobalt-compatible microchip.
The second floor contains a 
        polonium-compatible microchip 
        promethium-compatible microchip.
The third floor contains nothing relevant.
The fourth floor contains nothing relevant.
        */

        var floors = new Floor[4];
        floors[0] = [
            polonium_generator, thulium_generator, promethium_generator, ruthenium_generator, cobalt_generator,
            thulium_microchip, ruthenium_microchip, cobalt_microchip
            ];
        floors[1] = [polonium_microchip, promethium_microchip];
        floors[2] = [];
        floors[3] = [];

        /*floors[0] = [
            polonium_microchip, thulium_microchip
            ];
        floors[1] = [polonium_generator];
        floors[2] = [thulium_generator];
        floors[3] = [];*/

        var start = new State(floors);
        var result = start.FindSolution(0, 0);

        return null;
    }

    class State {
        private const int Infinite = 1_000_000;

        public Floor[] Floors;
        public HashSet<string> InProgress = [];
        public Dictionary<string, int> Calculated = [];
        public int TotalItemCount;

        public State(Floor[] floors) {
            Floors = floors;
            TotalItemCount = floors.Sum(f => f.Count);
        }

        public bool IsEndState => Floors[^1].Count == TotalItemCount;

        private static bool IsGenerator(int item) => item < 32;
        private static bool IsMicrochip(int item) => item > 32;
        private static int GeneratorMicrochip(int g) => g + 32;
        private static int MicrochipGenerator(int m) => m - 32;

        private int _minPathLength = Infinite;

        private bool MoveItem(int fromFloor, int toFloor, int item) {
            Floors[fromFloor].Remove(item);
            Floors[toFloor].Add(item);
            var canMove = FloorIsStable(fromFloor) && FloorIsStable(toFloor);
            if (!canMove) {
                Floors[fromFloor].Add(item);
                Floors[toFloor].Remove(item);
            }
            return canMove;
        }

        private bool MoveItems(int fromFloor, int toFloor, int item1, int item2) {
            Floors[fromFloor].Remove(item1);
            Floors[fromFloor].Remove(item2);
            Floors[toFloor].Add(item1);
            Floors[toFloor].Add(item2);
            var canMove = FloorIsStable(fromFloor) && FloorIsStable(toFloor);
            if (!canMove) {
                Floors[fromFloor].Add(item1);
                Floors[fromFloor].Add(item2);
                Floors[toFloor].Remove(item1);
                Floors[toFloor].Remove(item2);
            }
            return canMove;
        }

        private bool FloorIsStable(int floor) {
            var generators = Floors[floor].Where(IsGenerator).ToArray();
            if (generators.Length > 0) {
                var microchips = Floors[floor].Where(IsMicrochip).ToArray();
                foreach (var microchip in microchips) {
                    if (!generators.Contains(MicrochipGenerator(microchip)))
                        return false;
                }
            }
            return true;
        }

        private string GetId() {
            var positions = new (int G, int M)[TotalItemCount / 2];
            for (int i = 0; i < TotalItemCount / 2; i += 1) {
                for (var floor = 0; floor < Floors.Length; floor += 1) {
                    var generator = (1 << i);
                    if (Floors[floor].Contains(generator)) {
                        positions[i].G = floor + 1;
                    }
                    var microchip = GeneratorMicrochip(generator);
                    if (Floors[floor].Contains(microchip)) {
                        positions[i].M = floor + 1;
                    }
                }
            }
            var id = string.Join("", positions.OrderBy(i => i.G).ThenBy(i => i.M));
            return id;
            return string.Join('|', Floors.Select(f => $"{f.Count},{f.Count(IsGenerator)}"));
        }

        public override string ToString() {
            var str = string.Empty;
            for (var floor =  Floors.Length - 1; floor >= 0; floor -= 1) {
                str += Environment.NewLine;
                str += $"{floor}: {string.Join(',', Floors[floor])}";
            }
            return str;
        }

        public int FindSolution(int currentFloor, int stepCount) {
            if (IsEndState) {
                return 0;
            }
            if (stepCount >= _minPathLength) {
                //return Infinite;
            }
            var id = $"{currentFloor}:{GetId()}";
            if (Calculated.TryGetValue(id, out var result)) {
                return result;
            }
            if (!InProgress.Add(id)) {
                return Infinite;
            }
            result = Infinite;
            var minDirection = (currentFloor == 0) ? 1 : -1;
            var maxDirection = (currentFloor == 3) ? -1 : 1;
            for (var direction = maxDirection; direction >= minDirection; direction -= 2) {
                var nextfloor = currentFloor + direction;

                var singleItems = Floors[currentFloor].ToArray();
                foreach (var item in singleItems) {
                    if (!MoveItem(currentFloor, nextfloor, item))
                        continue;
                    var subResult = FindSolution(nextfloor, stepCount + 1);
                    if (subResult < Infinite) {
                        _minPathLength = Math.Min(_minPathLength, stepCount + 1 + subResult);
                        result = Math.Min(result, 1 + subResult);
                    }
                    MoveItem(nextfloor, currentFloor, item);
                }

                if (Floors[currentFloor].Count > 1) {
                    var doubleItems = SetsV2.SubsetsOrderInsensitive(Floors[currentFloor], 2).ToList();
                    foreach (var items in doubleItems) {
                        var (item1, item2) = items;
                        if (item1 > item2) {
                            (item1, item2) = (item2, item1);
                        }
                        if (IsGenerator(item1) && IsMicrochip(item2) && item1 != MicrochipGenerator(item2)) {
                            //continue;
                        }
                        if (!MoveItems(currentFloor, nextfloor, item1, item2))
                            continue;
                        var subResult = FindSolution(nextfloor, stepCount + 1);
                        if (subResult < Infinite) {
                            _minPathLength = Math.Min(_minPathLength, stepCount + 1 + subResult);
                            result = Math.Min(result, 1 + subResult);
                        }
                        MoveItems(nextfloor, currentFloor, item1, item2);
                    }
                }
            }
            Calculated[id] = result;
            InProgress.Remove(id);
            if (stepCount == 0) {
                ;
            }
            return result;
        }
    }

    public override object? Part2(PuzzleInput input) {
        return null;
    }
}
