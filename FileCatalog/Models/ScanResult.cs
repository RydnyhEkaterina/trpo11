namespace FileCatalog.Models;

public class ScanResult
{
    public IFileSystemItem Root { get; init; } = null!;
    public long TotalSize => Root.GetSize();
    public int FileCount { get; init; }
    public int FolderCount { get; init; }
    public List<string> Errors { get; init; } = new();
    public bool DepthLimitReached { get; init; }
}