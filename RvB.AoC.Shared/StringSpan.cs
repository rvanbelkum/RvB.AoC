using System.Collections;

namespace RvB.AoC.Shared;

public readonly struct StringSpan : IEnumerable<char> {
    private readonly string _value;
    private readonly int _offset;
    private readonly int _length;

    public int Length => _length;

    public StringSpan(string value) {
        _value = value;
        _offset = 0;
        _length = value.Length;
    }

    public StringSpan(string value, int start) {
        if (!((uint)start < (uint)value.Length)) {
            throw new ArgumentException("Invalid start specified", nameof(start));
        }
        _value = value;
        _offset = start;
        _length = value.Length - start;
    }

    public StringSpan(string value, int start, int length) {
        if (!((uint)start <= (uint)value.Length)) {
            throw new ArgumentException("Invalid start specified", nameof(start));
        }
        if (!((uint)(length) <= (uint)(value.Length - start))) {
            throw new ArgumentException("Invalid length specified", nameof(length));
        }
        _value = value;
        _offset = start;
        _length = length;
    }

    public StringSpan(string value, Range range) {
        var start = range.Start.IsFromEnd ? value.Length - range.Start.Value : range.Start.Value;
        var end = range.End.IsFromEnd ? value.Length - range.End.Value : range.End.Value;
        var length = end - start;
        if (!((uint)start <= (uint)value.Length) || !((uint)length <= (uint)(value.Length - start))) {
            throw new ArgumentException("Invalid range specified", nameof(range));
        }
        _value = value;
        _offset = start;
        _length = length;
    }

    public char this[int index] {
        get {
            if ((uint)index < (uint)_length)
                return _value[_offset + index];
            throw new IndexOutOfRangeException();
        }
    }

    public char this[Index index] {
        get {
            var start = index.IsFromEnd ? _length - index.Value : index.Value;
            return this[start];
        }
    }

    public StringSpan this[Range range] {
        get {
            var start = range.Start.IsFromEnd ? _length - range.Start.Value : range.Start.Value;
            var end = range.End.IsFromEnd ? _length - range.End.Value : range.End.Value;
            return Slice(start, end - start);
        }
    }

    public StringSpan Slice(int start) {
        return new StringSpan(_value, _offset + start, _length - start);
    }

    public StringSpan Slice(int start, int length) {
        return new StringSpan(_value, _offset + start, length);
    }

    public IEnumerable<StringSpan> Split(char separator) {
        var offset = _offset;
        var length = _length;
        var idx = _value.IndexOf(separator, offset, length);
        while (idx != -1) {
            var s = idx - offset;
            yield return new(_value, offset, s);
            (offset, length) = (offset + s + 1, length - s - 1);
            idx = _value.IndexOf(separator, offset, length);
        }
        yield return new(_value, offset, _length - offset);
    }

    public IEnumerable<StringSpan> Split(string separator) {
        var offset = _offset;
        var length = _length;
        var idx = _value.IndexOf(separator, offset, length);
        while (idx != -1) {
            var s = idx - offset;
            yield return new(_value, offset, s);
            (offset, length) = (offset + s + separator.Length, length - s - separator.Length);
            idx = _value.IndexOf(separator, offset, length);
        }
        yield return new(_value, offset, _length - offset);
    }

    public IEnumerable<StringSpan> SplitAny(string separators) {
        var seps = separators.ToArray();
        var offset = _offset;
        var length = _length;
        var idx = _value.IndexOfAny(seps, offset, length);
        while (idx != -1) {
            var s = idx - offset;
            yield return new(_value, offset, s);
            (offset, length) = (offset + s + 1, length - s - 1);
            idx = _value.IndexOfAny(seps, offset, length);
        }
        yield return new(_value, offset, _length - offset);
    }

    public IEnumerable<StringSpan> SplitAny(string[] separators) {
        var offset = _offset;
        var length = _length;
        var (idx, separatorLength) = IndexOf(_value);
        while (idx != -1) {
            var s = idx - offset;
            yield return new(_value, offset, s);
            (offset, length) = (offset + s + separatorLength, length - s - separatorLength);
            (idx, separatorLength) = IndexOf(_value);
        }
        yield return new(_value, offset, _length - offset);

        (int, int) IndexOf(string value) {
            var idx = -1;
            var separatorLength = 0;
            foreach (var separator in separators) {
                var newIdx = value.IndexOf(separator, offset, length);
                if (idx == -1 || (newIdx != -1 && newIdx < idx)) {
                    idx = newIdx;
                    separatorLength = separator.Length;
                }
            }
            return (idx, separatorLength);
        }
    }

    public override string ToString()
        => _value[_offset..(_offset + _length)];

    public IEnumerator<char> GetEnumerator() {
        for (int index = 0; index < _length; index += 1) {
            yield return _value[_offset + index];
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
}
