#define LOG1
using System.Diagnostics.CodeAnalysis;
using System.Runtime.InteropServices;
using System.Text;

namespace RvB.AoC2019;

public class Day25 : AoCDay {
    enum Door {  // Opposite = 3 - current
        south = 0,
        north = 3,
        west = 1,
        east = 2
    }

    private class Room {
        private BitSet32 _usedDoors;

        public required string Name { get; set; }

        public BitSet32 Doors { get; set; }

        public List<string> Items { get; set; } = [];

        public Room?[] Neighbors { get; } = new Room?[4];

        public void UseDoor(int door) {
            _usedDoors.Add(door);
        }

        public void UnuseDoor(int door) {
            _usedDoors.Remove(door);
        }

        public BitSet32 UnusedDoors
            => Doors.Subtract(_usedDoors);

        public override string ToString() => $"{Name}";
    }

    private enum InputAction {
        Nothing,
        PickupItem,
        MoveForward,
        MoveBackward
    }

    private class State {
        public Room? FirstRoom;
        public Room? CurrentRoom;
        public Dictionary<string, Room> VisitedRooms = [];
        public HashSet<string> CollectedItems = [];
        public HashSet<string> ForbiddenItems = [];
        public Stack<int> Directions = [];
        public List<int> DirectionsToExit = [];

        public IntcodeInterpreter.State? CompState = null;
        public string LastItemCollected = string.Empty;

        public InputAction LastAction = InputAction.Nothing;
        public int LastDoor = 0;
    }

    public override object? Part1(PuzzleInput input) {
        var code = input.AsStringRange().Split(",").ToNumberArray<long>();

        List<int> pathToCheckpoint = [];

        var comp = new IntcodeInterpreter(code);
        CancellationTokenSource tokenSource = new();

        // Step 1: visit all rooms and collect all items (excluding any uncarryable items).
        var state = new State();
        var result = comp.Execute();
        while (result != IntcodeResult.Finished && result != IntcodeResult.Cancelled) {
            if (result == IntcodeResult.OutputProvided) {
                result = ProcessOutput(comp, state);
            }
            if (result == IntcodeResult.Finished) {
                if (state.CompState != null) {
                    state.CollectedItems.Remove(state.LastItemCollected);
                    state.ForbiddenItems.Add(state.LastItemCollected);
                    comp.RestoreState(state.CompState);
                    state.CompState = null;
                    result = IntcodeResult.InputRequested;// comp.Execute();

                    if (state.LastAction == InputAction.MoveBackward) {
                        state.Directions.Push(3 - state.LastDoor);
                    } else if (state.LastAction == InputAction.MoveForward) {
                        state.CurrentRoom!.UnuseDoor(state.LastDoor);
                    }
                }
            }
            if (result == IntcodeResult.InputRequested && TryPickupItem(comp, state, out var item)) {
                state.CompState = comp.SaveState();
                state.LastItemCollected = item;
                state.CollectedItems.Add(item);
                //Console.WriteLine($"Pickup {item}");
                result = ExecuteCommand(comp, $"take {item}");
                state.LastAction = InputAction.PickupItem;
            }
            if (result == IntcodeResult.InputRequested) {
                result = Move(comp, state);
            }
        }

        // Step 2: Move to Security Checkpoint (last direction moves to the Pressure-Sensitive Floor)
        foreach (var dir in state.DirectionsToExit.SkipLast(1)) {
            result = ExecuteCommand(comp, $"{(Door)dir}");
            Debug.Assert(result == IntcodeResult.OutputProvided);
            result = GetOutputLines(comp, out _);
            Debug.Assert(result == IntcodeResult.InputRequested);
        }

        // Step 3: Try carrying all possible permutations of items and move to the pressure floor
        var allItems = state.CollectedItems.ToArray();
        var carrying = Enumerable.Repeat(1, allItems.Length).ToArray();

        int answer = 0;
        for (var n = (1 << allItems.Length) - 1; n >= 0; n--) {
            BitSet32 items = (uint)n;
            for (var i = 0; i < allItems.Length; i += 1) {
                if (items.Contains(i)) {
                    if (carrying[i] == 0) {
                        result = ExecuteCommand(comp, $"take {allItems[i]}");
                        Debug.Assert(result == IntcodeResult.OutputProvided);
                        result = GetOutputLines(comp, out _);
                        Debug.Assert(result == IntcodeResult.InputRequested);
                        carrying[i] = 1;
                    }
                } else {
                    if (carrying[i] == 1) {
                        result = ExecuteCommand(comp, $"drop {allItems[i]}");
                        Debug.Assert(result == IntcodeResult.OutputProvided);
                        result = GetOutputLines(comp, out _);
                        Debug.Assert(result == IntcodeResult.InputRequested);
                        carrying[i] = 0;
                    }
                }
            }
            result = ExecuteCommand(comp, $"{(Door)state.DirectionsToExit[^1]}");
            Debug.Assert(result == IntcodeResult.OutputProvided);
            result = GetOutputLines(comp, out var lines1);
            if (result == IntcodeResult.Finished) {
                answer = int.Parse(lines1[^2][51..^36]);
                break;
            }
        }
        return answer;

        void GenerateGraphViz() {
            var dot = new StringBuilder();
            dot.AppendLine("digraph G {");
            var visitedRooms = new HashSet<Room>();
            var toDo = new Queue<Room>();
            toDo.Enqueue(state.FirstRoom!);
            while (toDo.TryDequeue(out var room)) {
                if (!visitedRooms.Add(room))
                    continue;
                if (room.Items.Count > 0) {
                    dot.AppendLine($"\t\"{room.Name}\" [label = \"{room.Name}\\n{string.Join("\\n", room.Items)}\"];");
                }
                foreach (var n in room.Neighbors) {
                    if (n is null)
                        continue;
                    dot.AppendLine($"\t\"{room.Name}\" -> \"{n.Name}\";");
                    toDo.Enqueue(n);
                }
            }
            dot.AppendLine("}");
            File.WriteAllText(@"c:\temp\AoC2019-Day25.dot", dot.ToString());
        }
    }

    private static IntcodeResult GetOutputLines(IntcodeInterpreter comp, out string[] lines) {
        const string InfiniteLoop = "You take the infinite loop.";
        const string GiantElectromagnet = "The giant electromagnet is stuck to you.  You can't move!!";

        var output = new StringBuilder();
        IntcodeResult result;
        do {
            var r = (char)comp.GetOutput();
            if (output.Length > 0 || r != '\n') {
                output.Append(r);
                if (output.Length == InfiniteLoop.Length && output.ToString() == InfiniteLoop) {
                    lines = [];
                    return IntcodeResult.Finished;
                }
                if (output.Length == GiantElectromagnet.Length && output.ToString() == GiantElectromagnet) {
                    lines = [];
                    return IntcodeResult.Finished;
                }
            }
            result = comp.Execute();
        } while (result == IntcodeResult.OutputProvided);
        lines = output.ToString().Split('\n');
        return result;
    }

    private static IntcodeResult ProcessOutput(IntcodeInterpreter comp, State state) {
        var result = GetOutputLines(comp, out var lines);
        if (result == IntcodeResult.Finished) {
            return result;
        }
        for (var l = 0; l < lines.Length; l += 1) {
            if (lines[l].StartsWith("==")) {
                bool ejected = false;
                var roomName = lines[l][3..^3].ToString();
                if (!state.VisitedRooms.TryGetValue(roomName, out var room)) {
                    l += 1;
                    BitSet32 availableDoors = 0;
                    var availableItems = new List<string>();
                    for (; l < lines.Length && (l == lines.Length - 1 || !lines[l + 1].StartsWith("==")); l += 1) {
                        if (lines[l] == "Doors here lead:") {
                            l += 1;
                            for (; l < lines.Length && lines[l].Length > 0; l += 1) {
                                var d = Enum.Parse<Door>(lines[l][2..]);
                                availableDoors.Add((int)d);
                            }
                        } else if (lines[l] == "Items here:") {
                            l += 1;
                            for (; l < lines.Length && lines[l].Length > 0; l += 1) {
                                availableItems.Add(lines[l][2..].ToString());
                            }
                        } else if (lines[l].Contains("and you are ejected back ")) {
                            ejected = true;
                        }
                    }
                    room = new() { Name = roomName, Doors = availableDoors, Items = availableItems };
                    state.VisitedRooms[roomName] = room;
                    state.FirstRoom ??= room;

                }
                if (room != state.CurrentRoom) {
                    if (state.CurrentRoom != null && state.Directions.Count > 0 && state.LastAction == InputAction.MoveForward) {
                        room.Neighbors[3 - state.Directions.Peek()] = state.CurrentRoom;
                        room.UseDoor(3 - state.Directions.Peek());
                        state.CurrentRoom.Neighbors[state.Directions.Peek()] = room;
                    }
                    //Console.WriteLine($"{state.CurrentRoom?.Name} => {room.Name}");
                    state.CurrentRoom = room;
                }
                if (ejected) {
                    state.DirectionsToExit = [.. state.Directions.Reverse()];
                    state.Directions.Pop();
                    state.LastAction = InputAction.MoveBackward;
                }
            }
        }
        return result;
    }

    private static bool TryPickupItem(IntcodeInterpreter comp, State state, out string item) {
        var collectableItems = state.CurrentRoom.Items.Except(state.CollectedItems.Concat(state.ForbiddenItems));
        //collectableItems = [];
        if (collectableItems.Any()) {
            item = collectableItems.First();
            return true;
        }
        item = default;
        return false;
    }

    private static IntcodeResult Move(IntcodeInterpreter comp, State state) {
        var currentRoom = state.CurrentRoom;
        var unusedDoors = currentRoom.UnusedDoors;
        var nextDoor = 0;
        if (unusedDoors == 0) {
            if (state.Directions.Count > 0) {
                var lastDoor = state.Directions.Pop();
                nextDoor = 3 - lastDoor;
                if (!currentRoom.Doors.Contains(nextDoor)) {
                    Debugger.Break();
                    return IntcodeResult.Cancelled;
                }
            } else {
                return IntcodeResult.Cancelled;
            }
            //Console.WriteLine($"Move Backward {(Door)nextDoor} ({nextDoor})");
            state.LastAction = InputAction.MoveBackward;
        } else {
            nextDoor = unusedDoors.First();
            //Console.WriteLine($"Move Forward {(Door)nextDoor} ({nextDoor})");
            state.Directions.Push(nextDoor);
            state.LastAction = InputAction.MoveForward;
        }
        state.LastDoor = nextDoor;
        currentRoom.UseDoor(nextDoor);
        return ExecuteCommand(comp, $"{(Door)nextDoor}");
    }

    private static IntcodeResult ExecuteCommand(IntcodeInterpreter comp, string command) {
        comp.AddInput(command.Select(c => (long)c));
        comp.AddInput('\n');
        return comp.Execute();
    }

    public override object? Part2(PuzzleInput input) {
        return null;
    }
}
