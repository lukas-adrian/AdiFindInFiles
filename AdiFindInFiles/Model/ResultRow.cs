using System.ComponentModel;
using PlugInBase;

namespace AdiFindInFiles.Model;

public class GroupState : INotifyPropertyChanged
{
    public SearchResultFile? SourceFile { get; set; }
    
    private bool _isExpanded;

    public bool IsExpanded
    {
        get { return _isExpanded; }
        set
        {
            if (_isExpanded == value) return;
            _isExpanded = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsExpanded)));
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}

public class ResultRow
{
    public GroupState State { get; }
    public string FileName => System.IO.Path.GetFileName(ParentFile.FilePath);
    public int HitCount => ParentFile.FoundItems.Count;
    
    public ResultRow(SearchResultFile file, FoundItem item, GroupState state)
    {
        State = state;
        ParentFile = file;
        Item = item;

        List<string> parts = new();
        if (item.LineNumber != null) parts.Add($"Line: {item.LineNumber}");
        if (item.Page != null) parts.Add($"Page: {item.Page}");
        if (item.ParagraphNumber != null) parts.Add($"Paragraph: {item.ParagraphNumber}");
        if (!string.IsNullOrEmpty(item.Sheet)) parts.Add($"Sheet: {item.Sheet}");
        if (!string.IsNullOrEmpty(item.Column)) parts.Add($"Col: {item.Column}");
        if (item.Row != null) parts.Add($"Row: {item.Row}");
        Location = string.Join(", ", parts);

        // Numerischer Schlüssel, damit "Line: 9" vor "Line: 10" sortiert wird
        SortKey = item.LineNumber ?? item.Page ?? item.ParagraphNumber ?? item.Row ?? 0;
    }

    public SearchResultFile ParentFile { get; }
    public FoundItem Item { get; }
    public string FilePath => ParentFile.FilePath;
    public string FileSize => ParentFile.FileSize;
    public UInt64 FileSizeBytes => ParentFile.FileSizeBytes;
    public string Location { get; }
    public int SortKey { get; }
    public string Result => Item.Result;
}