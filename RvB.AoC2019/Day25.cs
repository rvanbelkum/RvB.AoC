using System.Runtime.InteropServices;

namespace RvB.AoC2019;

public class Day25 : AoCDay {
    enum Door {  // Opposite = 3 - current
        south = 0,
        north = 3,
        west = 1,
        east = 2
    }

    public override object? Part1(PuzzleInput input) {
        var code = input.AsStringRange().Split(",").ToNumberArray<long>();

        //string[] forbiddenItems = ["molten lava", "infinite loop", "photons", "giant electromagnet", "escape pod"];
        string[] itemsById = ["easter egg", "manifold", "hologram", "weather machine", "antenna", "astrolabe", "fuel cell", "space law space brochure"];
        var itemsByName = itemsById.Index().ToDictionary(i => i.Item, i => i.Index);
        var itemsByNameSpanLookup = itemsByName.GetAlternateLookup<ReadOnlySpan<char>>();

        for (int items = 1; items < (1 << itemsByName.Count); items += 1) {
            var itemsToTake = new BitSet32((uint)items);
            Dictionary<string, BitSet32> visited = [];
            var visitedSpanLookup = visited.GetAlternateLookup<ReadOnlySpan<char>>();
            List<int> path = [];
            BitSet32 availableDoors = 0;
            BitSet32 availableItems = 0;

            ReadOnlySpan<char> roomName = [];
            var comp = new IntcodeInterpreter(code);
            CancellationTokenSource tokenSource = new();
            var result = ExecuteCode();
            while (result != IntcodeResult.Finished && result != IntcodeResult.Cancelled) {
                if (result == IntcodeResult.OutputProvided) {
                    var text = comp.GetOutputAsText().AsSpan()[..^1];
                    switch (text) {
                        case "Doors here lead:": {
                            var door = GetNextOutput();
                            while (door.Length > 0) {
                                var d = Enum.Parse<Door>(door[2..]);
                                availableDoors.Add((int)d);
                                door = GetNextOutput();
                            }
                            break;
                        }
                        case "Items here:": {
                            var item = GetNextOutput();
                            while (item.Length > 0) {
                                if (itemsByNameSpanLookup.TryGetValue(item[2..], out var i)) {
                                    availableItems.Add(i);
                                }
                                item = GetNextOutput();
                            }
                            break;
                        }
                        case ReadOnlySpan<char> span when span.StartsWith("=="):
                            roomName = text;
                            availableDoors = 0;
                            availableItems = 0;
                            break;
                        case ReadOnlySpan<char> span when span.StartsWith("\"Oh, hello!"):
                            //"Oh, hello! You should be able to get in by typing XXXX on the keypad at the main airlock."
                            return int.Parse(text[51..^36]);
                    }
                } else {
                    var text = GetCommand(roomName);
                    foreach (var c in text) {
                        comp.AddInput(c);
                    }
                }
                result = ExecuteCode();
            }

            IntcodeResult ExecuteCode() => comp.Execute((_, lastItem) => lastItem == '\n', tokenSource.Token);

            ReadOnlySpan<char> GetNextOutput() {
                if (ExecuteCode() != IntcodeResult.OutputProvided)
                    throw new NotSupportedException();
                return comp.GetOutputAsText().AsSpan()[..^1];
            }

            string GetCommand(ReadOnlySpan<char> roomName) {
                availableItems = availableItems.Intersect(itemsToTake);
                if (availableItems.Count > 0) {
                    var item = availableItems.First();
                    availableItems = 0;
                    return $"take {itemsById[item]}\n";
                }
                ref var usedDoors = ref CollectionsMarshal.GetValueRefOrAddDefault(visitedSpanLookup, roomName, out var exists);
                int nextDoor = 0;
                var unusedDoors = availableDoors.Subtract(usedDoors);
                if (unusedDoors == 0) {
                    if (path.Count > 0) {
                        var lastDoor = path[^1];
                        nextDoor = 3 - lastDoor;
                        if (!availableDoors.Contains(nextDoor)) {
                            tokenSource.Cancel();
                            return "\n";
                        }
                        path.RemoveAt(path.Count - 1);
                    } else {
                        tokenSource.Cancel();
                        return "\n";
                    }
                } else {
                    nextDoor = unusedDoors.First();
                    path.Add(nextDoor);
                }
                usedDoors.Add(nextDoor);
                availableDoors = 0;
                return $"{(Door)nextDoor}\n";
            }
        }
        return null;
    }

    public override object? Part2(PuzzleInput input) {
        return null;
    }
}
