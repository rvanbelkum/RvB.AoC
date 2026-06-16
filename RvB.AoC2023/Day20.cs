namespace RvB.AoC2023;

public class Day20 : AoCDay {
    class Signal {
        public Signal(Module? source, Module target, bool highSignal) {
            Source = source;
            Target = target;
            HighSignal = highSignal;
        }

        public Module? Source { get; set; }
        public Module Target { get; set; }
        public bool HighSignal { get; set; }
    }
    class Module {
        public string Name { get; }
        public Dictionary<Module, bool> Inputs { get; } = [];
        public List<Module> Outputs { get; } = [];
        public string[] OutputNames { get; set; } = [];
        public virtual bool Signal { get => false; }
        public Module(string name) => Name = name;
        public virtual bool IsInStartState => true;
        public virtual IEnumerable<Signal> ProcessSignal(Signal signal) {
            yield break;
        }
        public override string ToString() => Name;
    }
    class Broadcast : Module {
        public Broadcast(string name) : base(name) { }
        public override IEnumerable<Signal> ProcessSignal(Signal signal) {
            foreach (var module in Outputs) {
                yield return new(this, module, signal.HighSignal);
            }
        }
    }

    class FlipFlop : Module {
        //public Module Input { get; set; }
        public FlipFlop(string name) : base(name) { }
        public override bool IsInStartState => !Signal;
        bool _signal = false;
        public override bool Signal {
            get => _signal;
        }
        public override IEnumerable<Signal> ProcessSignal(Signal signal) {
            if (!signal.HighSignal) {
                _signal = !Signal;
                foreach (var module in Outputs) {
                    yield return new(this, module, _signal);
                }
            }
        }
    }
    class Conjunction : Module {
        public Conjunction(string name) : base(name) { }
        public override bool IsInStartState => Inputs.Values.All(v => !v);
        public override bool Signal {
            get => !Inputs.Values.All(v => v);
        }
        public override IEnumerable<Signal> ProcessSignal(Signal signal) {
            Inputs[signal.Source!] = signal.HighSignal;
            var highSignal = Signal;
            foreach (var module in Outputs) {
                yield return new(this, module, highSignal);
            }
        }
    }

    static Dictionary<string, Module> Parse(PuzzleInput input) {
        Dictionary<string, Module> modules = [];
        foreach (var line in input.GetLines()) {
            _ = line.Split(" -> ").TryTake(out var modName, out var names);
            var outputNames = names.Split(", ").Select(n => n.ToString()).ToArray();
            if (modName[0] == '%') {
                var name = modName[1..].ToString();
                modules.Add(name, new FlipFlop(name) { OutputNames = outputNames });
            } else if (modName[0] == '&') {
                var name = modName[1..].ToString();
                modules.Add(name, new Conjunction(name) { OutputNames = outputNames });
            } else if (modName.SequenceEqual("broadcaster")) {
                var name = modName.ToString();
                modules.Add(name, new Broadcast(name) { OutputNames = outputNames });
            }
        }

        foreach (var module in modules.Values.ToArray()) {
            foreach (var outputName in module.OutputNames) {
                if (!modules.TryGetValue(outputName, out var outputModule)) {
                    outputModule = new Module(outputName);
                    modules[outputName] = outputModule;
                }
                module.Outputs.Add(outputModule);
                outputModule.Inputs.Add(module, false);
            }
        }
        return modules;
    }

    public override object Part1(PuzzleInput input) {
        long result = 0;

        var modules = Parse(input);

        var start = modules["broadcaster"];
        var cyclePulseCount = new Dictionary<int, (int Low, int High)>();
        int cycle = 0;
        do {
            Queue<Signal> signals = [];
            signals.Enqueue(new Signal(null, start, false));
            int pulseHi = 0;
            int pulseLo = 1;
            while (signals.TryDequeue(out var signal)) {
                foreach (var nextSignal in signal.Target.ProcessSignal(signal)) {
                    signals.Enqueue(nextSignal);
                    if (nextSignal.HighSignal)
                        pulseHi += 1;
                    else
                        pulseLo += 1;
                }
            }
            cyclePulseCount[cycle++] = (pulseLo, pulseHi);
        } while (cycle < 1000 && !modules.Values.All(m => m.IsInStartState));

        var totalLo = cyclePulseCount.Values.Sum(c => c.Low);
        var totalHi = cyclePulseCount.Values.Sum(c => c.High);

        if (cycle < 1000) {
            var n = 1000 / cycle;
            var r = 1000 % cycle;
            result = n * totalLo * n * totalHi;
            if (r > 0) {
                // TODO
                Debugger.Break();
            }
        } else {
            result = totalLo * totalHi;
        }

        return result;
    }

    public override object Part2(PuzzleInput input) {
        long result = 0;

        var modules = Parse(input);

        var start = modules["broadcaster"];
        var rxModule = modules["rx"];

        Dictionary<Module, int> cycles = [];
        foreach (var inp1 in rxModule.Inputs.Keys) {
            foreach (var inp2 in inp1.Inputs.Keys) {
                cycles[inp2] = 0;
            }
        }

        int cycle = 0;
        do {
            cycle += 1;
            Queue<Signal> signals = [];
            signals.Enqueue(new Signal(null, start, false));
            while (signals.TryDequeue(out var signal)) {
                var nextSignals = signal.Target.ProcessSignal(signal);
                if (!signal.HighSignal && cycles.ContainsKey(signal.Target)) {
                    cycles[signal.Target] = cycle;
                }
                foreach (var nextSignal in nextSignals) {
                    signals.Enqueue(nextSignal);
                }
            }
        } while (cycles.Values.Any(c => c == 0));

        result = 1;
        foreach (var count in cycles.Values) {
            result = MathEx.LCM(result, count);
        }
        return result;
    }
}
