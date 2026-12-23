namespace FileCatalog.Models;


public interface IFileSystemItem
{
    string Name { get; }
    string FullPath { get; }


    long GetSize();

    IReadOnlyList<IFileSystemItem> Children { get; }
}