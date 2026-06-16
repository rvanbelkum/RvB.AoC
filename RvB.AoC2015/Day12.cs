namespace RvB.AoC2015;

public class Day12 : AoCDay {
    private string _ignoreValue = string.Empty;

    private StringRange ParseValue(StringRange json, out int value, out bool ignore) {
        value = 0;
        ignore = false;
        if (json[0] == '"') {
            json = json[1..];
            int i = 0;
            while (json[i] != '"') {
                i += 1;
            }
            if (_ignoreValue.Length > 0 && json[..i].SequenceEqual(_ignoreValue)) {
                ignore = true;
            }
            json = json[(i + 1)..];
        } else if (char.IsDigit(json[0]) || json[0] == '-') {
            var sign = 1;
            if (json[0] == '-') {
                json = json[1..];
                sign = -1;
            }
            while (char.IsDigit(json[0])) {
                value = 10 * value + (json[0] - '0');
                json = json[1..];
            }
            value *= sign;
        } else if (json[0] == '{') {
            json = ParseObject(json, out value);
        } else if (json[0] == '[') {
            json = ParseArray(json, out value);
        } else {
            throw new ArgumentException($"Invalid character: {json[0]}");
        }
        return json;
    }

    private StringRange ParseKeyAndValue(StringRange json, out int value, out bool ignore) {
        if (json[0] != '"') {
            throw new ArgumentException("Expected '\"'");
        }
        json = json[1..];
        while (json[0] != '"') {
            json = json[1..];
        }
        json = json[1..];
        if (json[0] != ':') {
            throw new ArgumentException("Expcted: ':'");
        }
        return ParseValue(json[1..], out value, out ignore);
    }

    private StringRange ParseObject(StringRange json, out int sum) {
        if (json[0] != '{') {
            throw new ArgumentException("Expected: '{'");
        }
        var subSum = 0;
        json = json[1..];
        var ignoreObject = false;
        while (json[0] != '}') {
            json = ParseKeyAndValue(json, out var value, out var ignore);
            if (ignore) {
                ignoreObject = true;
            }
            if (json[0] == ',') {
                json = json[1..];
            }
            subSum += value;
        }
        if (ignoreObject) {
            sum = 0;
        } else {
            sum = subSum;
        }
        return json[1..];
    }

    private StringRange ParseArray(StringRange json, out int sum) {
        if (json[0] != '[') {
            throw new ArgumentException("Expected: '['");
        }
        sum = 0;
        json = json[1..];
        while (json[0] != ']') {
            json = ParseValue(json, out var value, out _);
            if (json[0] == ',') {
                json = json[1..];
            }
            sum += value;
        }
        return json[1..];
    }

    private StringRange Parse(StringRange json, out int sum) {
        if (json[0] == '[') {
            json = ParseArray(json, out sum);
        } else if (json[0] == '{') {
            json = ParseObject(json, out sum);
        } else {
            throw new ArgumentException("Expected '[' or '{'");
        }
        return json;
    }


    public override object? Part1(PuzzleInput input) {
        _ignoreValue = string.Empty;
        Parse(input, out var sum);
        return sum;
    }

    public override object? Part2(PuzzleInput input) {
        _ignoreValue = "red";
        Parse(input, out var sum);
        return sum;
    }
}
