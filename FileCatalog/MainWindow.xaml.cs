using System.IO;
using System.Windows;
using System.Windows.Controls;
using FileCatalog.Models;
using FileCatalog.Services;
using Microsoft.Win32;

namespace FileCatalog;

public partial class MainWindow : Window
{
    private readonly DirectoryScanFacade _facade = new();
    private ScanResult? _lastResult;

    public MainWindow()
    {
        InitializeComponent();
    }

    private void Browse_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new OpenFolderDialog
        {
            Title = "Выберите папку для сканирования"
        };

        if (dialog.ShowDialog() == true)
            PathBox.Text = dialog.FolderName;
    }

    private void Scan_Click(object sender, RoutedEventArgs e)
    {
        Tree.Items.Clear();
        _lastResult = null;
        SelectedInfoText.Text = string.Empty;
        ErrorsText.Text = string.Empty;
        SummaryText.Text = "Сканирование не выполнено.";

        var path = PathBox.Text.Trim();

        if (string.IsNullOrWhiteSpace(path))
        {
            MessageBox.Show(this, "Укажите путь к папке.", "Ошибка ввода",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (!int.TryParse(DepthBox.Text.Trim(), out int depth) || depth < 0)
        {
            MessageBox.Show(this, "Глубина должна быть целым неотрицательным числом.",
                "Ошибка ввода", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            _lastResult = _facade.Scan(path, depth);
        }
        catch (DirectoryNotFoundException ex)
        {
            MessageBox.Show(this, ex.Message, "Папка не найдена",
                MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(this, ex.Message, "Ошибка ввода",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"Непредвиденная ошибка: {ex.Message}", "Ошибка",
                MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }

        BuildTree(_lastResult.Root);

        SummaryText.Text =
            $"Папка: {_lastResult.Root.FullPath}\n" +
            $"Суммарный размер: {FormatSize(_lastResult.TotalSize)} " +
            $"({_lastResult.TotalSize:N0} байт)\n" +
            $"Файлов: {_lastResult.FileCount}, папок: {_lastResult.FolderCount}" +
            (_lastResult.DepthLimitReached ? "  ⚠ достигнут лимит глубины" : "");

        if (_lastResult.Errors.Count > 0)
            ErrorsText.Text = "Предупреждения:\n" + string.Join("\n", _lastResult.Errors);

        StatusText.Text = "Сканирование завершено.";
    }

    private void BuildTree(IFileSystemItem root)
    {
        Tree.Items.Add(CreateNode(root));
    }

    private TreeViewItem CreateNode(IFileSystemItem item)
    {
        var node = new TreeViewItem
        {
            Header = $"{item.Name}  [{FormatSize(item.GetSize())}]",
            Tag = item
        };

        foreach (var child in item.Children)
            node.Items.Add(CreateNode(child));

        return node;
    }

    private void Tree_SelectedItemChanged(object sender, RoutedPropertyChangedEventArgs<object> e)
    {
        if (e.NewValue is TreeViewItem { Tag: IFileSystemItem item })
        {
            var kind = item is FolderItem ? "Папка" : "Файл";
            SelectedInfoText.Text =
                $"{kind}: {item.FullPath}\n" +
                $"Размер: {FormatSize(item.GetSize())} ({item.GetSize():N0} байт)" +
                (item is FolderItem
                    ? $", вложенных элементов: {item.Children.Count}"
                    : "");
        }
    }

    private static string FormatSize(long bytes)
    {
        string[] units = { "Б", "КБ", "МБ", "ГБ", "ТБ" };
        double value = bytes;
        int idx = 0;
        while (value >= 1024 && idx < units.Length - 1)
        {
            value /= 1024;
            idx++;
        }
        return idx == 0 ? $"{bytes} Б" : $"{value:F2} {units[idx]}";
    }
}