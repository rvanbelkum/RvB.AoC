using System.Security.Cryptography;
using System.Text;

namespace RvB.AoC2016;

public class Day14 : AoCDay {
    public override object? Part1(PuzzleInput input) {
        var salt = input.AsSpan();

        var index = 0;
        var triplets = new char[1000];
        var results = new List<int>();
        while (results.Count < 64) {
            var hash = MD5.HashData(Encoding.UTF8.GetBytes($"{salt}{index}"));
            var hexHash = Convert.ToHexString(hash);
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
        var salt = input.AsSpan();

        int[] hexChars = ['0', '1', '2', '3', '4', '5', '6', '7', '8', '9', 'a', 'b', 'c', 'd', 'e', 'f'];
        var byteToHexByte = new (byte, byte)[256];
        for (var value = 0; value < 256; value += 1) {
            var b0 = (byte)hexChars[value & 0xF];
            var b1 = (byte)hexChars[value >> 4];
            byteToHexByte[value] = (b1, b0);
        }
        var index = 0;
        var triplets = new char[1000];
        var results = new List<int>();

        Span<byte> hexBuffer = stackalloc byte[32];

        while (results.Count < 64) {
            var hexHash = $"{salt}{index}";
            var hash = MD5.HashData(Encoding.UTF8.GetBytes(hexHash));
            for (var i = 0; i < 2016; i += 1) {
                for (var j = 0; j < hash.Length; j += 1) {
                    (hexBuffer[2 * j], hexBuffer[2 * j + 1]) = byteToHexByte[hash[j]];
                }
                hash = MD5.HashData(hexBuffer);
            }
            hexHash = Convert.ToHexString(hash).ToLowerInvariant();
            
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
}
