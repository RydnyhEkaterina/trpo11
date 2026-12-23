namespace FileCatalog.Models;


public class FolderItem : IFileSystemItem
{
    private readonly List<IFileSystemItem> _children = new();

    public FolderItem(string name, string fullPath)
    {
        Name = name;
        FullPath = fullPath;
    }

    public string Name { get; }
    public string FullPath { get; }

    public IReadOnlyList<IFileSystemItem> Children => _children;

    public void Add(IFileSystemItem item) => _children.Add(item);


    public long GetSize()
    {
        long total = 0;
        foreach (var child in _children)
            total += child.GetSize();
        return total;
    }
}