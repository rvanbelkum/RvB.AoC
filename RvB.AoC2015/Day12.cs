namespace RvB.AoC2015;

public class Day12 : AoCDay {
    private string _ignoreValue = string.Empty;

    private ReadOnlySpan<char> ParseValue(ReadOnlySpan<char> json, out int value, out bool ignore) {
        value = 0;
        ignore = false;
        if (json[0] == '"') {
            json = json.Slice(1);
            int i = 0;
            while (json[i] != '"') {
                i += 1;
            }
            if (_ignoreValue.Length > 0 && json.Slice(0, i).SequenceEqual(_ignoreValue)) {
                ignore = true;
            }
            json = json.Slice(i + 1);
        } else if (char.IsDigit(json[0]) || json[0] == '-') {
            var sign = 1;
            if (json[0] == '-') {
                json = json.Slice(1);
                sign = -1;
            }
            while (char.IsDigit(json[0])) {
                value = 10 * value + (json[0] - '0');
                json = json.Slice(1);
            }
            value *= sign;
        } else if (json[0] == '{') {
            json = ParseObject(json, out value);
        } else if (json[0] == '[') {
            json = ParseArray(json, out value);
        } else {
            throw new ArgumentException();
        }
        return json;
    }

    private ReadOnlySpan<char> ParseKeyAndValue(ReadOnlySpan<char> json, out int value, out bool ignore) {
        if (json[0] != '"') {
            throw new ArgumentException();
        }
        json = json.Slice(1);
        while (json[0] != '"') {
            json = json.Slice(1);
        }
        json = json.Slice(1);
        if (json[0] != ':') {
            throw new ArgumentException();
        }
        return ParseValue(json.Slice(1), out value, out ignore);
    }

    private ReadOnlySpan<char> ParseObject(ReadOnlySpan<char> json, out int sum) {
        if (json[0] != '{') {
            throw new ArgumentException();
        }
        var subSum = 0;
        json = json.Slice(1);
        var ignoreObject = false;
        while (json[0] != '}') {
            json = ParseKeyAndValue(json, out var value, out var ignore);
            if (ignore) {
                ignoreObject = true;
            }
            if (json[0] == ',') {
                json = json.Slice(1);
            }
            subSum += value;
        }
        if (ignoreObject) {
            sum = 0;
        } else {
            sum = subSum;
        }
        return json.Slice(1);
    }

    private ReadOnlySpan<char> ParseArray(ReadOnlySpan<char> json, out int sum) {
        if (json[0] != '[') {
            throw new ArgumentException();
        }
        sum = 0;
        json = json.Slice(1);
        while (json[0] != ']') {
            json = ParseValue(json, out var value, out _);
            if (json[0] == ',') {
                json = json.Slice(1);
            }
            sum += value;
        }
        return json.Slice(1);
    }

    private ReadOnlySpan<char> Parse(ReadOnlySpan<char> json, out int sum) {
        if (json[0] == '[') {
            json = ParseArray(json, out sum);
        } else if (json[0] == '{') {
            json = ParseObject(json, out sum);
        } else {
            throw new ArgumentException();
        }
        return json;
    }


    public override object? Part1(PuzzleInput input) {
        _ignoreValue = string.Empty;
        Parse(input.AsSpan(), out var sum);
        return sum;
    }

    public override object? Part2(PuzzleInput input) {
        _ignoreValue = "red";
        Parse(input.AsSpan(), out var sum);
        return sum;
    }
}
