namespace FileCatalog.Models;


public class FileItem : IFileSystemItem
{
    private readonly long _size;

    public FileItem(string name, string fullPath, long size)
    {
        Name = name;
        FullPath = fullPath;
        _size = size;
    }

    public string Name { get; }
    public string FullPath { get; }

    public long GetSize() => _size;

    public IReadOnlyList<IFileSystemItem> Children => Array.Empty<IFileSystemItem>();
}