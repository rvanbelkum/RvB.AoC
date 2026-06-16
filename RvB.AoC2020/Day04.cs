namespace RvB.AoC2020;

enum Fields {
    byr = 1,
    iyr = 2,
    eyr = 4,
    hgt = 8,
    hcl = 16,
    ecl = 32,
    pid = 64,
    cid = 128
}

class Day04 : AoCDay {
    public override object Part1(PuzzleInput input) {
        int valid = 0;
        foreach (var section in input.AsSections()) {
            int fieldBits = 0;
            foreach (var part in section.GetLines()) {
                foreach (var fieldValue in part.Split(' ')) {
                    var (field, value) = fieldValue.Split(':');
                    var bit = Enum.Parse<Fields>(field, true);
                    switch (bit) {
                        case Fields.byr:
                            fieldBits |= (int)bit;
                            break;
                        case Fields.iyr:
                            fieldBits |= (int)bit;
                            break;
                        case Fields.eyr:
                            fieldBits |= (int)bit;
                            break;
                        case Fields.hgt:
                            fieldBits |= (int)bit;
                            break;
                        case Fields.hcl:
                            fieldBits |= (int)bit;
                            break;
                        case Fields.ecl:
                            fieldBits |= (int)bit;
                            break;
                        case Fields.pid:
                            fieldBits |= (int)bit;
                            break;
                        case Fields.cid:
                            fieldBits |= (int)bit;
                            break;
                    }
                }
            }
            if (fieldBits == 127 || fieldBits == 255) {
                valid += 1;
            }
        }
        return valid;
    }

    public override object Part2(PuzzleInput input) {
        int valid = 0;
        foreach (var section in input.AsSections()) {
            int fieldBits = 0;
            foreach (var part in section.GetLines()) {
                foreach (var fieldValue in part.Split(' ')) {
                    var (field, value) = fieldValue.Split(':');
                    var bit = Enum.Parse<Fields>(field);
                    switch (bit) {
                        case Fields.byr: {
                            if (value.Length == 4) {
                                if (int.TryParse(value, out var y) && y >= 1920 && y <= 2002) {
                                    fieldBits |= (int)bit;
                                }
                            }
                        }
                        break;
                        case Fields.iyr: {
                            if (value.Length == 4) {
                                if (int.TryParse(value, out var y) && y >= 2010 && y <= 2020) {
                                    fieldBits |= (int)bit;
                                }
                            }
                        }
                        break;
                        case Fields.eyr: {
                            if (value.Length == 4) {
                                if (int.TryParse(value, out var y) && y >= 2020 && y <= 2030) {
                                    fieldBits |= (int)bit;
                                }
                            }
                        }
                        break;
                        case Fields.hgt: {
                            if (value[^2..].AsSpan().Equals("in".AsSpan(), StringComparison.Ordinal) && int.TryParse(value[..^2], out var h) && h >= 59 && h <= 76) {
                                fieldBits |= (int)bit;
                            }
                            if (value[^2..].AsSpan().Equals("cm".AsSpan(), StringComparison.Ordinal) && int.TryParse(value[..^2], out h) && h >= 150 && h <= 193) {
                                fieldBits |= (int)bit;
                            }
                        }
                        break;
                        case Fields.hcl: {
                            if (value[0] == '#' && int.TryParse(value.Slice(1), System.Globalization.NumberStyles.HexNumber, null, out var c)) {
                                fieldBits |= (int)bit;
                            }
                        }
                        break;
                        case Fields.ecl: {
                            if ((new string[] { "amb", "blu", "brn", "gry", "grn", "hzl", "oth" }).Contains(value.ToString())) {
                                fieldBits |= (int)bit;
                            }
                        }
                        break;
                        case Fields.pid: {
                            if (value.Length == 9 && int.TryParse(value, out var p)) {
                                fieldBits |= (int)bit;
                            }
                        }
                        break;
                        case Fields.cid: {
                            fieldBits |= (int)bit;
                        }
                        break;
                    }
                }
            }
            if (fieldBits == 127 || fieldBits == 255) {
                valid += 1;
            }
        }
        return valid;
    }
}
