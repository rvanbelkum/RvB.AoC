using RvB.Encryption;

namespace RvB.AoC2016;

public class Day14 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var salt = input.AsStringRange();

        var index = 0;
        var triplets = new char[1000];
        var results = new List<int>();
        while (results.Count < 64) {
            var hexHash = FastMD5.HashDataToString($"{salt}{index}");
            var seq = 1;
            var firstTriplet = '\0';
            for (var i = 1; i < hexHash.Length; i++) {
                if (hexHash[i] == hexHash[i - 1]) {
                    seq += 1;
                    if (seq == 3) {
                        if (firstTriplet == '\0') {
                            firstTriplet = hexHash[i];
                        }
                    } else if (seq == 5) {
                        var idx = triplets.AsSpan().IndexOf(hexHash[i]);
                        while (idx != -1) {
                            int realIndex;
                            var divIndex = index / 1000;
                            if (idx < index % 1000) {
                                realIndex = 1000 * divIndex + idx;
                            } else {
                                realIndex = 1000 * (divIndex - 1) + idx;
                            }
                            results.Add(realIndex);
                            triplets[idx] = '\0';

                            idx = triplets.AsSpan().IndexOf(hexHash[i]);
                        }
                    }
                } else {
                    seq = 1;
                }
            }
            triplets[index % 1000] = firstTriplet;
            index += 1;
        }
        return results.Order().Skip(63).First();
    }

    public override object? Part2(PuzzleInput input) {
        var salt = input.AsStringRange();

        int[] hexChars = ['0', '1', '2', '3', '4', '5', '6', '7', '8', '9', 'a', 'b', 'c', 'd', 'e', 'f'];
        var byteToHexByte = new (byte, byte)[256];
        for (var value = 0; value < 256; value += 1) {
            var b0 = (byte)hexChars[value & 0xF];
            var b1 = (byte)hexChars[value >> 4];
            byteToHexByte[value] = (b1, b0);
        }
        var offset = 0;
        Span<char> triplets = new char[1000];
        var results = new List<int>();

        Span<byte> hexBuffer = stackalloc byte[32];

        while (results.Count < 64) {
            var procs = Environment.ProcessorCount;
            var hashes = new string[procs];
            var x = Parallel.ForEach(Enumerable.Range(0, procs), idx => {
                var hexHash = FastMD5.HashDataToString($"{salt}{idx + offset}");
                for (var i = 0; i < 2016; i += 1) {
                    hexHash = FastMD5.HashDataToString(hexHash);
                }
                hashes[idx] = hexHash.ToLowerInvariant();
            });

            for (var h = 0; h < hashes.Length && results.Count < 64; h += 1) {
                var index = offset + h;
                var hexHash = hashes[h];
                var seq = 1;
                var firstTriplet = '\0';
                for (var i = 1; i < hexHash.Length; i++) {
                    if (hexHash[i] == hexHash[i - 1]) {
                        seq += 1;
                        if (seq == 3) {
                            if (firstTriplet == '\0') {
                                firstTriplet = hexHash[i];
                            }
                        } else if (seq == 5) {
                            var idx = triplets.IndexOf(hexHash[i]);
                            while (idx != -1) {
                                int realIndex;
                                var divIndex = index / 1000;
                                if (idx < index % 1000) {
                                    realIndex = 1000 * divIndex + idx;
                                } else {
                                    realIndex = 1000 * (divIndex - 1) + idx;
                                }
                                results.Add(realIndex);
                                triplets[idx] = '\0';

                                var newIdx = triplets.Slice(idx).IndexOf(hexHash[i]);
                                if (newIdx != -1) {
                                    idx += newIdx;
                                } else {
                                    idx = -1;
                                }
                            }
                        }
                    } else {
                        seq = 1;
                    }
                }
                triplets[index % 1000] = firstTriplet;
            }
            offset += procs;
        }
        return results.Order().Skip(63).First();
    }
}
