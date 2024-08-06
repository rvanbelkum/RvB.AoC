using System.Text;
using System.Text.RegularExpressions;

namespace RvB.AoC2019;

public class Day25 : AoCDay {
    enum State {
        None,
        Command,
        Doors,
        Items
    }

    enum Door {
        None = 0,
        south = 1,
        north = 2,
        west = 4,
        east = 5
    }

    public override object? Part1(PuzzleInput input) {
        var code = input.AsSpan().Split(",").ToNumberArray<long>();

        //string[] forbiddenItems = ["molten lava", "infinite loop", "photons", "giant electromagnet", "escape pod"];
        string[] allPossibleItemsToTake = ["easter egg", "manifold", "hologram", "weather machine", "antenna", "astrolabe", "fuel cell", "space law space brochure"];

        List<string> itemsToTake = [];
        for (int i = 1; i < (1 << allPossibleItemsToTake.Length); i += 1) {
            itemsToTake.Clear();
            for (var b = 0; b < allPossibleItemsToTake.Length; b += 1) {
                if ((i & (1 << b)) != 0) {
                    itemsToTake.Add(allPossibleItemsToTake[b]);
                }
            }
            Dictionary<string, HashSet<Door>> visited = [];
            var roomName = string.Empty;
            var state = State.None;
            List<Door> path = [];
            List<string> collectedItems = [];
            List<Door> availableDoors = [];
            List<string> availableItems = [];

            var comp = new IntcodeInterpreter(code);
            CancellationTokenSource tokenSource = new();
            string result = string.Empty;
            var intcodeResult = comp.Execute((_, lastItem) => lastItem == '\n', tokenSource.Token);
            while (intcodeResult != IntcodeResult.Finished && intcodeResult != IntcodeResult.Cancelled) {
                if (intcodeResult == IntcodeResult.OutputProvided) {
                    var text = comp.GetOutputAsText();
                    //Console.Write(text);
                    ProcessOutput(text, tokenSource.Token);
                } else {
                    var text = GetCommand(tokenSource.Token);
                    //Console.Write(text);
                    foreach (var c in text) {
                        comp.AddInput(c);
                    }
                }
                intcodeResult = comp.Execute((_, lastItem) => lastItem == '\n', tokenSource.Token);
            }

            if (result.Contains("airlock")) {
                //"Oh, hello! You should be able to get in by typing XXXX on the keypad at the main airlock."
                var regEx = new Regex("Oh, hello! You should be able to get in by typing (\\d+) on the keypad at the main airlock.");
                var match = regEx.Match(result);
                return match.Groups[1].Value;
            }

            string GetCommand(CancellationToken token) {
                string commandText = string.Empty;
                availableItems = availableItems.Where(itemsToTake.Contains).ToList();
                if (availableItems.Count > 0) {
                    var item = availableItems[0];
                    collectedItems.Add(item);
                    commandText = "take " + item.ToString() + '\n';
                    availableItems = [];
                    state = State.None;
                }
                if (availableDoors.Count > 0 && commandText.Length == 0) {
                    if (!visited.TryGetValue(roomName, out var usedDoors)) {
                        usedDoors = [];
                        visited[roomName] = usedDoors;
                    }
                    Door door = Door.None;
                    var unusedDoors = availableDoors.Where(d => !usedDoors.Contains(d)).ToList();
                    if (unusedDoors.Count == 0) {
                        if (path.Count > 0) {
                            var lastDoor = path[^1];
                            door = lastDoor switch {
                                Door.north => Door.south,
                                Door.south => Door.north,
                                Door.east => Door.west,
                                Door.west => Door.east,
                                _ => throw new NotImplementedException()
                            };
                            if (!availableDoors.Contains(door)) {
                                tokenSource.Cancel();
                                return "\n";
                            }
                            path = path[..^1];
                        } else {
                            tokenSource.Cancel();
                            return "\n";
                        }
                    } else {
                        door = unusedDoors[0];
                        path.Add(door);
                    }
                    usedDoors.Add(door);
                    commandText = door.ToString() + '\n';
                    state = State.None;
                    availableDoors = [];
                }
                return commandText;
            }
            void ProcessOutput(string text, CancellationToken token) {
                text = text[..^1];
                if (text.Length == 0) {
                    state = State.None;
                } else {
                    if (state == State.Doors) {
                        Enum.TryParse<Door>(text[2..], true, out var door);
                        availableDoors.Add(door);
                    } else if (state == State.Items) {
                        availableItems.Add(text[2..]);
                    } else if (text == "Command?") {
                        state = State.Command;
                    } else if (text == "Doors here lead:") {
                        state = State.Doors;
                    } else if (text == "Items here:") {
                        state = State.Items;
                    } else if (text.StartsWith("==")) {
                        roomName = text;
                        availableDoors = [];
                        availableItems = [];
                    } else if (roomName == "== Pressure-Sensitive Floor ==") {
                        result = text;
                    }
                }
            }
        }
        return null;
    }

    public override object? Part2(PuzzleInput input) {
        return null;
    }
}
