using System.Runtime.CompilerServices;

namespace RvB.AoC2022;

class Folder {
    public Folder(string name, Folder parent = null) {
        Name = name;
        Parent = parent;
    }

    public string Name { get; }
    public Folder Parent { get; }
    public Dictionary<string, Folder> Children { get; } = new();
    public long LocalSize { get; set; }
    public long TotalSize { get; set; }
    public long CalcTotalSize() {
        TotalSize = LocalSize;
        foreach (var child in Children.Values) {
            TotalSize += child.CalcTotalSize();
        }
        return TotalSize;
    }
}

public class Day07 : AoCDay {
    public override object Part1(PuzzleInput input) {
        long result = 0;

        Folder root = new("/");
        Folder? currentFolder = null;
        List<Folder> folders = new() { root };
        foreach (var line in input.AsLineArray) {
            if (line[0] == '$') {
                if (line.StartsWith("$ cd ")) {
                    if (line[5] == '/')
                        currentFolder = root;
                    else if (line[5..] == "..") {
                        currentFolder = currentFolder?.Parent;
                    } else {
                        currentFolder = currentFolder?.Children[line[5..]];
                    }
                }
            } else {
                if (line.StartsWith("dir ")) {
                    var newFolder = new Folder(line[4..], currentFolder!);
                    folders.Add(newFolder);
                    currentFolder!.Children.Add(line[4..], newFolder); ;
                } else {
                    currentFolder!.LocalSize += long.Parse(line.Split(' ')[0]);
                }
            }
        }
        root.CalcTotalSize();
        result = folders.Where(f => f.TotalSize <= 100000).Sum(f => f.TotalSize);

        return result;
    }
    public override object Part2(PuzzleInput input) {
        long result = 0;

        Folder root = new("/");
        Folder? currentFolder = null;
        List<Folder> folders = new() { root };
        foreach (var line in input.AsLineArray) {
            if (line[0] == '$') {
                if (line.StartsWith("$ cd ")) {
                    if (line[5] == '/')
                        currentFolder = root;
                    else if (line[5..] == "..") {
                        currentFolder = currentFolder?.Parent;
                    } else {
                        currentFolder = currentFolder?.Children[line[5..]];
                    }
                }
            } else {
                if (line.StartsWith("dir ")) {
                    var newFolder = new Folder(line[4..], currentFolder!);
                    folders.Add(newFolder);
                    currentFolder!.Children.Add(line[4..], newFolder); ;
                } else {
                    currentFolder!.LocalSize += long.Parse(line.Split(' ')[0]);
                }
            }
        }
        root.CalcTotalSize();

        long totalSize = 70000000;
        long unused = totalSize - root.TotalSize;
        long required = 30000000 - unused;

        result = folders.Where(f => f.TotalSize >= required).Min(f => f.TotalSize);

        return result;
    }
}
