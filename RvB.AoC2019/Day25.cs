
using System.Text;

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

        var comp = new IntcodeInterpreter<long>(code);
        CancellationTokenSource tokenSource = new();
        StringBuilder buffer = new();

        Dictionary<string, HashSet<Door>> visited = [];
        var roomName = string.Empty;
        var state = State.None;
        List<Door> path = [];
        List<string> collectedItems = [];
        List<Door> availableDoors = [];
        List<string> availableItems = [];
        string commandText = string.Empty;

        comp.Execute(Reader, Writer, tokenSource.Token);
        return null;

        long Reader(CancellationToken token) {
            if (state == State.Command) {
                string[] forbiddenItems = ["molten lava", "infinite loop", "photons", "giant electromagnet", "escape pod"];
                availableItems = availableItems.Where(item => !forbiddenItems.Contains(item)).ToList();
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
                                ;
                            }
                            path = path[..^1];
                        } else {
                            ;
                        }
                        //door = availableDoors[0];
                    } else {
                        door = unusedDoors[0];
                        path.Add(door);
                    }
                    usedDoors.Add(door);
                    commandText = door.ToString() + '\n';
                    state = State.None;
                    availableDoors = [];
                }
                if (commandText.Length > 0) {
                    Console.WriteLine(commandText);
                }
            }
            if (commandText.Length > 0) {
                var ch = commandText[0];
                commandText = commandText[1..];
                return ch;
            }
            return 0;
        }
        void Writer(long value, CancellationToken token) {
            var ch = (char)value;
            if (ch == '\n') {
                if (buffer.Length == 0) {
                    state = State.None;
                } else {
                    var text = buffer.ToString();
                    if (state == State.Doors) {
                        Enum.TryParse<Door>(text[2..], true, out var door);
                        availableDoors.Add(door);
                        if (roomName == "== Security Checkpoint ==") {
                            Console.WriteLine($"{roomName}: {string.Join(", ", availableDoors)}");
                        }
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
                    }
                    buffer.Clear();
                }
            } else {
                buffer.Append(ch);
            }
            Console.Write((char)value);
        }
    }

    public override object? Part2(PuzzleInput input) {
        return null;
    }
}
