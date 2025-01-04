namespace RvB.AoC2022;

public class Day07 : AoCDay {
    class Folder {
        public Folder(string name, Folder? parent = null) {
            Name = name;
            Parent = parent;
        }

        public string Name { get; }
        public Folder? Parent { get; }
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

    public override object Part1(PuzzleInput input) {
        Folder root = new("/");
        Folder? currentFolder = null;
        List<Folder> folders = new() { root };
        foreach (var line in input.GetLinesAsSpans()) {
            if (line[0] == '$') {
                if (line.StartsWith("$ cd ")) {
                    if (line[5] == '/')
                        currentFolder = root;
                    else if (line[5..].SequenceEqual("..")) {
                        currentFolder = currentFolder?.Parent;
                    } else {
                        currentFolder = currentFolder?.Children[line[5..].ToString()];
                    }
                }
            } else {
                if (line.StartsWith("dir ")) {
                    var name = line[4..].ToString();
                    var newFolder = new Folder(name, currentFolder!);
                    folders.Add(newFolder);
                    currentFolder!.Children.Add(name, newFolder); ;
                } else {
                    currentFolder!.LocalSize += long.Parse(line.SplitSpan(' ').First());
                }
            }
        }
        root.CalcTotalSize();
        return folders.Where(f => f.TotalSize <= 100000).Sum(f => f.TotalSize);
    }

    public override object Part2(PuzzleInput input) {
        Folder root = new("/");
        Folder? currentFolder = null;
        List<Folder> folders = new() { root };
        foreach (var line in input.GetLinesAsSpans()) {
            if (line[0] == '$') {
                if (line.StartsWith("$ cd ")) {
                    if (line[5] == '/')
                        currentFolder = root;
                    else if (line[5..].SequenceEqual("..")) {
                        currentFolder = currentFolder?.Parent;
                    } else {
                        currentFolder = currentFolder?.Children[line[5..].ToString()];
                    }
                }
            } else {
                if (line.StartsWith("dir ")) {
                    var name = line[4..].ToString();
                    var newFolder = new Folder(name, currentFolder!);
                    folders.Add(newFolder);
                    currentFolder!.Children.Add(name, newFolder); ;
                } else {
                    currentFolder!.LocalSize += long.Parse(line.SplitSpan(' ').First());
                }
            }
        }
        root.CalcTotalSize();

        long totalSize = 70000000;
        long unused = totalSize - root.TotalSize;
        long required = 30000000 - unused;

        return folders.Where(f => f.TotalSize >= required).Min(f => f.TotalSize);
    }
}
