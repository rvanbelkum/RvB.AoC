#pragma warning disable IDE0005
global using System.Diagnostics;
global using RvB.AoC.Shared;
global using static RvB.AoC.Shared.Display;
#pragma warning restore IDE0005

using System.Reflection;
using RvB.CommandLine;

namespace RvB.AoC;

internal class Program {
    private static HandleOutput s_handleOutput = HandleOutput.Save;

    private static void HandleResult(object? result, int year, string day, string part, string assetsPath, List<string> validationErrors) {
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
                            validationErrors.Add($"[{year} {key}] Validation failed. Expected: [{value}], result: [{result}]");
                            WriteLine($"Validation failed. Expected: [{value}], result: [{result}]", ConsoleColor.Red);
                        }
                    } else {
                        validationErrors.Add($"[{year} {key}] Validation failed: Known good result not found.");
                    }
                } else {
                    var error = $"[{year}] Validation failed: Cannot find results file.";
                    if (!validationErrors.Contains(error)) {
                        validationErrors.Add(error);
                    }
                }
            }
        }
    }

    static (long, long) RunDay(int year, Type dayClass, bool microSeconds, int benchmark, List<string> validationErrors) {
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
                WriteLine($"Cannot create {dayClass.Name} in {year}.", ConsoleColor.Red);
                return (0, 0);
            }
            WriteLine($"{year} - {dayClass.Name}");
            (var result1, part1) = @base.DoPart1(input, microSeconds, benchmark);
            HandleResult(result1, year, dayClass.Name, "Part 1", assetsPath, validationErrors);
            (var result2, part2) = @base.DoPart2(input, microSeconds, benchmark);
            HandleResult(result2, year, dayClass.Name, "Part 2", assetsPath, validationErrors);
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

        [Option('b', "Benchmark")]
        public int Benchmark { get; set; } = 1;

        [Option('u', "Micro", IsSwitch = true)]
        public bool Microseconds { get; set; } = false;
    }

    static void Main(string[] args) {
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
        List<string> validationErrors = [];
        if (parsedArgs.Validate) {
            s_handleOutput = HandleOutput.Validate;
        }
        foreach (var year in parsedArgs.Years) {
            var assembly = Assembly.Load($"RvB.AoC{year}");
            var dayClasses = assembly.GetTypes()
                .Where(t => t.Name.Length >= 5 && t.Name.StartsWith("Day"))
                .OrderBy(t => int.Parse(t.Name.AsSpan()[3..]));

            if (parsedArgs.AllDays) {
                dayClasses.ForEach(d => timings.Add((year, d.Name, RunDay(year, d, parsedArgs.Microseconds, parsedArgs.Benchmark, validationErrors))));
            } else if (parsedArgs.Days is not null && parsedArgs.Days.Length > 0) {
                foreach (var day in parsedArgs.Days) {
                    var dayClass = dayClasses.FirstOrDefault(d => d.Name == $"Day{day:00}")!;
                    timings.Add((year, dayClass.Name, RunDay(year, dayClass, parsedArgs.Microseconds, parsedArgs.Benchmark, validationErrors)));
                }
            } else if (parsedArgs.Latest) {
                var dayClass = dayClasses.LastOrDefault()!;
                timings.Add((year, dayClass.Name, RunDay(year, dayClass, parsedArgs.Microseconds, parsedArgs.Benchmark, validationErrors)));
            }
        }
        if (timings.Count > 1) {
            WriteLine($"Timing results in {(parsedArgs.Microseconds ? "μs" : "ms")}");
            var tableOptions = new ASCIITableOptions([
                    new() { Title = "Year", Alignment = Alignment.Center, Color = ConsoleColor.Gray },
                    new() { Title = "Day", Alignment = Alignment.Center, Color = ConsoleColor.Gray },
                    new() { Title = "Part 1", Alignment = Alignment.Right, Color = ConsoleColor.White },
                    new() { Title = "Part 2", Alignment = Alignment.Right, Color = ConsoleColor.White }
                    ]) {
                BorderColor = ConsoleColor.Cyan,
                HorizontalPadding = 2,
                DefaultHeaderAlignment = Alignment.Center
            };
            ASCIITable.DrawTable(
                tableOptions,
                timings.Select(t => new string[] { $"{t.Year}", $"{t.Day[3..]}", $"{t.Time.Part1:n0}", $"{t.Time.Part2:n0}" })
                );
        }
        if (validationErrors.Count > 0) {
            WriteLine("Validation Errors");
            foreach (var error in validationErrors) {
                WriteLine(error, ConsoleColor.Red);
            }
            WriteLine();
        }
        WriteLine("Program finished. Press [enter] to quit.");
        Console.ReadLine();
    }
}

public static class EnumerateExtension {
    public static void ForEach<T>(this IEnumerable<T> elements, Action<T> action) {
        foreach (var element in elements)
            action(element);
    }
}
