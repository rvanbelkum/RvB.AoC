#pragma warning disable IDE0005
global using System.Diagnostics;
global using RvB.AoC.Shared;
global using static RvB.AoC.Shared.Utils;
#pragma warning restore IDE0005

using System.Reflection;
using RvB.CommandLine;

namespace RvB.AoC;

internal class Program {
    private static HandleOutput s_handleOutput = HandleOutput.Save;

    private static void Invoke(string name, MethodInfo f, PuzzleInput input) {
        Display(name, ConsoleColor.Yellow);
        Display("---");
        var stopWatch = Stopwatch.StartNew();
        f.Invoke(null, [input]);
        stopWatch.Stop();
        Display("---");
        Display($"Finished in {stopWatch.ElapsedMilliseconds}ms\r\n", ConsoleColor.Green);
    }

    private static void HandleResult(object? result, string day, string part, string assetsPath) {
        if (result is not null) {
            var filename = Path.Combine(assetsPath, "Results.txt");
            Dictionary<string, string> results = [];
            var key = $"{day}-{part}";

            if (s_handleOutput == HandleOutput.Save) {
                if (File.Exists(filename)) {
                    var lines = File.ReadAllLines(filename);
                    results = lines.ToDictionary(l => l.Split('\t')[0], l => l.Split('\t')[1]);
                }
                if (result is ValueTuple<long, string> valueArray) {
                    result = valueArray.Item1;
                }
                results[key] = result.ToString()!;
                File.WriteAllLines(filename, results.Select(kv => $"{kv.Key}\t{kv.Value}"));
            } else if (s_handleOutput == HandleOutput.Validate) {
                if (File.Exists(filename)) {
                    var lines = File.ReadAllLines(filename);
                    results = lines.ToDictionary(l => l.Split('\t')[0], l => l.Split('\t')[1]);
                    if (results.TryGetValue(key, out var value)) {
                        if (result is ValueTuple<long, string> valueArray) {
                            result = valueArray.Item1;
                        }
                        if (value != result.ToString()) {
                            Display($"Validation failed. Expected: [{value}], result: [{result}]", ConsoleColor.Red);
                        }
                    }
                }
            }
        }
    }

    static (long, long) RunDay(int year, Type dayClass) {
        long part1 = 0;
        long part2 = 0;
        if (dayClass is not null) {
            var assetsPath = Path.GetFullPath($@"..\..\..\..\RvB.AoC{year}\Assets\");
            var inputFileName = Path.Combine(assetsPath, $"{dayClass.Name}.txt");
            PuzzleInput input;
            if (File.Exists(inputFileName)) {
                input = new PuzzleInput(File.ReadAllText(inputFileName));
            } else {
                input = new PuzzleInput(string.Empty);
            }
            var @base = (AoCDay?)Activator.CreateInstance(dayClass);
            if (@base is null) {
                Display($"Cannot create {dayClass.Name} in {year}.", ConsoleColor.Red);
                return (0, 0);
            }
            Display($"{year} - {dayClass.Name}");
            (var result1, part1) = @base.DoPart1(dayClass.Name, input);
            HandleResult(result1, dayClass.Name, "Part 1", assetsPath);
            (var result2, part2) = @base.DoPart2(dayClass.Name, input);
            HandleResult(result2, dayClass.Name, "Part 2", assetsPath);
        }
        return (part1, part2);
    }

    class CmdLine : DefaultOptions {
        [Option('y', "Years", MinValues = 1, MaxValues = 10, Delimiter = ',')]
        public int[]? Years { get; set; }

        [Option('d', "Days", IsRequired = true, MinValues = 1, MaxValues = 25, Delimiter = ',', SetNames = "Days")]
        public int[]? Days { get; set; }

        [Option('l', "Latest", IsRequired = true, IsSwitch = true, SetNames = "Latest")]
        public bool Latest { get; set; } = false;

        [Option('a', "Alldays", IsSwitch = true, IsRequired = true, SetNames = "AllDays")]
        public bool AllDays { get; set; } = false;

        [Option('w', "Validate", IsSwitch = true)]
        public bool Validate { get; set; } = false;
    }

    static void Main(string[] args) {

        var s = "1,2,3,,4, 80,";
        var e = new SpanSplitEnumerableV2(s.AsSpan(), ",", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        var arr = e.AsArray();
        var x = arr[2];
        var y = arr[1];

        var z = "abcdef".AsSpan();
        Range r = new Range(1, 4);
        z = z[r];

        foreach (var ss in e) {
            Console.WriteLine(ss.ToString());
        }
        Console.ReadLine();
        return;

        var options = new ParserOptions() { HandleDefaultOptions = true, HandleErrors = true };
        var cmdLineParser = new Parser<CmdLine>(args, options);
        if (cmdLineParser.HasErrors) {
            Console.WriteLine("Finished!");
            Console.ReadKey();
            return;
        }
        var parsedArgs = cmdLineParser.ParsedArgs;
        List<(int Year, string Day, (long Part1, long Part2) Time)> timings = [];
        if (parsedArgs.Years is null) {
            return;
        }
        if (parsedArgs.Validate) {
            s_handleOutput = HandleOutput.Validate;
        }
        foreach (var year in parsedArgs.Years) {
            var assembly = Assembly.Load($"RvB.AoC{year}");
            var dayClasses = assembly.GetTypes()
                .Where(t => t.Name.Length >= 5 && t.Name.StartsWith("Day"))
                .OrderBy(t => int.Parse(t.Name.AsSpan()[3..]));

            if (parsedArgs.AllDays) {
                dayClasses.ForEach(d => timings.Add((year, d.Name, RunDay(year, d))));
            } else if (parsedArgs.Days is not null && parsedArgs.Days.Length > 0) {
                foreach (var day in parsedArgs.Days) {
                    var dayClass = dayClasses.FirstOrDefault(d => d.Name == $"Day{day:00}")!;
                    timings.Add((year, dayClass.Name, RunDay(year, dayClass)));
                }
            } else if (parsedArgs.Latest) {
                var dayClass = dayClasses.LastOrDefault()!;
                timings.Add((year, dayClass.Name, RunDay(year, dayClass)));
            }
        }
        if (timings.Count > 1) {
            Console.WriteLine();
            Console.WriteLine("Timing overview");
            Console.WriteLine();
            Console.WriteLine($"|  Year  | Day  |  Part1  |  Part2  |");
            Console.WriteLine($"|-----------------------------------|");
            foreach (var (year, day, time) in timings) {
                Console.WriteLine($"|  {year}  |  {day[3..]}  | {time.Part1,7:n0} | {time.Part2,7:n0} |");
            }
            Console.WriteLine($"|-----------------------------------|");
            Console.WriteLine();
        }
        Display("Program finished. Press [enter] to quit.");
        Console.ReadLine();
    }
}

public static class EnumerateExtension {
    public static void ForEach<T>(this IEnumerable<T> elements, Action<T> action) {
        foreach (var element in elements)
            action(element);
    }
}
