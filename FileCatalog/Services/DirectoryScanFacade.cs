using System.IO;
using FileCatalog.Models;

namespace FileCatalog.Services;

public class DirectoryScanFacade
{

 
    public ScanResult Scan(string rootPath, int maxDepth)
    {
        if (string.IsNullOrWhiteSpace(rootPath))
            throw new ArgumentException("Путь к папке не задан.");

        if (!Directory.Exists(rootPath))
            throw new DirectoryNotFoundException($"Папка не найдена: {rootPath}");

        if (maxDepth < 0)
            throw new ArgumentOutOfRangeException(nameof(maxDepth), "Глубина не может быть отрицательной.");

        var errors = new List<string>();
        bool depthLimitReached = false;

        var rootInfo = new DirectoryInfo(rootPath);
        var root = BuildFolder(rootInfo, 0, maxDepth, errors, ref depthLimitReached);

        return new ScanResult
        {
            Root = root,
            FileCount = CountFiles(root),
            FolderCount = CountFolders(root) - 1,
            Errors = errors,
            DepthLimitReached = depthLimitReached
        };
    }

    private FolderItem BuildFolder(
        DirectoryInfo dir,
        int currentDepth,
        int maxDepth,
        List<string> errors,
        ref bool depthLimitReached)
    {
        var folder = new FolderItem(dir.Name, dir.FullName);

        if (currentDepth >= maxDepth)
        {
            
            try
            {
                if (dir.EnumerateFileSystemInfos().Any())
                    depthLimitReached = true;
            }
            catch (Exception ex)
            {
                errors.Add($"Не удалось проверить содержимое «{dir.FullName}»: {ex.Message}");
            }
            return folder;
        }

        try
        {
            foreach (var file in dir.EnumerateFiles())
            {
                try
                {
                    folder.Add(new FileItem(file.Name, file.FullName, file.Length));
                }
                catch (Exception ex)
                {
                    errors.Add($"Файл «{file.FullName}»: {ex.Message}");
                }
            }
        }
        catch (UnauthorizedAccessException)
        {
            errors.Add($"Нет доступа к файлам папки «{dir.FullName}».");
        }
        catch (Exception ex)
        {
            errors.Add($"Ошибка чтения файлов «{dir.FullName}»: {ex.Message}");
        }

        try
        {
            foreach (var sub in dir.EnumerateDirectories())
            {
                try
                {
                    folder.Add(BuildFolder(sub, currentDepth + 1, maxDepth, errors, ref depthLimitReached));
                }
                catch (Exception ex)
                {
                    errors.Add($"Папка «{sub.FullName}»: {ex.Message}");
                }
            }
        }
        catch (UnauthorizedAccessException)
        {
            errors.Add($"Нет доступа к подпапкам «{dir.FullName}».");
        }
        catch (Exception ex)
        {
            errors.Add($"Ошибка чтения подпапок «{dir.FullName}»: {ex.Message}");
        }

        return folder;
    }

    private static int CountFiles(IFileSystemItem item)
    {
        int count = item is FileItem ? 1 : 0;
        foreach (var child in item.Children)
            count += CountFiles(child);
        return count;
    }

    private static int CountFolders(IFileSystemItem item)
    {
        int count = item is FolderItem ? 1 : 0;
        foreach (var child in item.Children)
            count += CountFolders(child);
        return count;
    }
}