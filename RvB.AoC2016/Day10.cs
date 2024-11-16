namespace RvB.AoC2016;

public class Day10 : AoCDay {
    class Bot {
        public string Name;
        public string Low;
        public string High;

        public Bot(string name, string low, string high) {
            Name = name;
            Low = low;
            High = high;
        }
    }

    public override object? Part1(PuzzleInput input) {
        Dictionary<string, Bot> bots = [];
        Dictionary<string, List<int>> botValues = [];

        foreach (var instruction in input.GetLinesAsSpans()) {
            var enumerator = instruction.SplitSpan(' ');
            _ = enumerator.TryTake(out var command);
            if (command.SequenceEqual("bot")) {
                _ = enumerator.TryTake(out var botNr);
                enumerator = enumerator.Skip(3);
                _ = enumerator.TryTake(out var loType, out var lowDest);
                _ = enumerator.Skip(3).TryTake(out var hitype, out var hiDest);
                var botName = $"bot {botNr.ToString()}";
                var bot = new Bot(
                    botName,
                    $"{loType.ToString()} {lowDest.ToString()}",
                    $"{hitype.ToString()} {hiDest.ToString()}");
                bots.Add(botName, bot);
            } else {
                _ = enumerator.TryTake(out int value);
                _ = enumerator.Skip(3).TryTake(out var dest);
                botValues.AddOrUpdate($"bot {dest.ToString()}", value);
            }
        }
        var theBotName = botValues.Where(bv => bv.Value.Count == 2).Select(bv => bv.Key).First();
        var result = 0;
        while (true) {
            var values = botValues[theBotName];
            var (value1, value2) = (Math.Min(values[0], values[1]), Math.Max(values[0], values[1]));
            if (value1 == 17 && value2 == 61) {
                result = int.Parse(theBotName.Split(" ")[1]);
                break;
            }
            botValues[theBotName] = [];
            var bot = bots[theBotName];
            botValues.AddOrUpdate(bot.Low, value1);
            botValues.AddOrUpdate(bot.High, value2);
            if (botValues[bot.Low].Count == 2)
                theBotName = bot.Low;
            else if (botValues[bot.High].Count == 2)
                theBotName = bot.High;
            else
                theBotName = botValues.Where(bv => bv.Value.Count == 2).Select(bv => bv.Key).First();
        }
        return result;
    }

    public override object? Part2(PuzzleInput input) {
        Dictionary<string, Bot> bots = [];
        Dictionary<string, List<int>> botValues = [];

        foreach (var instruction in input.GetLinesAsSpans()) {
            var enumerator = instruction.SplitSpan(' ');
            _ = enumerator.TryTake(out var command);
            if (command.SequenceEqual("bot")) {
                _ = enumerator.TryTake(out var botNr);
                enumerator = enumerator.Skip(3);
                _ = enumerator.TryTake(out var loType, out var lowDest);
                _ = enumerator.Skip(3).TryTake(out var hitype, out var hiDest);
                var botName = $"bot {botNr.ToString()}";
                var bot = new Bot(
                    botName,
                    $"{loType.ToString()} {lowDest.ToString()}",
                    $"{hitype.ToString()} {hiDest.ToString()}");
                bots.Add(botName, bot);
            } else {
                _ = enumerator.TryTake(out int value);
                _ = enumerator.Skip(3).TryTake(out var dest);
                botValues.AddOrUpdate($"bot {dest.ToString()}", value);
            }
        }
        var theBotName = botValues.Where(bv => bv.Value.Count == 2).Select(bv => bv.Key).First();
        var result = 0;
        while (true) {
            var values = botValues[theBotName];
            var (value1, value2) = (Math.Min(values[0], values[1]), Math.Max(values[0], values[1]));
            botValues[theBotName] = [];
            var bot = bots[theBotName];
            botValues.AddOrUpdate(bot.Low, value1);
            botValues.AddOrUpdate(bot.High, value2);
            if (botValues[bot.Low].Count == 2)
                theBotName = bot.Low;
            else if (botValues[bot.High].Count == 2)
                theBotName = bot.High;
            else {
                theBotName = botValues.Where(bv => bv.Value.Count == 2).Select(bv => bv.Key).FirstOrDefault();
                if (string.IsNullOrEmpty(theBotName)) {
                    result = botValues["output 0"][0] * botValues["output 1"][0] * botValues["output 2"][0];
                    break;
                }
            }
        }
        return result;
    }
}
