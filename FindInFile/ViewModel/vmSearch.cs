using System.Collections.Concurrent;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.IO.Enumeration;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
using FindInFiles.Classes;
using FindInFiles.Classes.PlugInLoader;
using FindInFiles.Extensions;
using FindInFiles.Model;
using Newtonsoft.Json;
using PlugInBase;
using Serilog;

namespace FindInFiles.ViewModel
{
   public class vmSearch : INotifyPropertyChanged 
   {
      
      #region Properties



      public string SearchText
      {
         get { return _model.SearchText; }
         set
         {
            if (_model.SearchText != value)
            {
               _model.SearchText = value;
               OnPropertyChanged();
            }
         }
      }

      public string Extension
      {
         get { return _model.Extension; }
         set
         {
            if (_model.Extension != value)
            {
               _model.Extension = value;
               OnPropertyChanged();
            }
         }
      }

      public ObservableCollection<PathItem> PathItems { get; } = new();

      public string Path
      {
         get { return string.Join(";", PathItems.Select(p => p.Value.Trim()).Where(p => p.Length > 0)); }
         set
         {
            PathItems.Clear();
            foreach (string p in (value ?? "").Split(';', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
               PathItems.Add(new PathItem { Value = p });

            // Always keep one empty row
            if (PathItems.Count == 0) PathItems.Add(new PathItem());
            OnPropertyChanged();
         }
      }

      public bool SubDirs
      {
         get { return _model.SubDirs; }
         set
         {
            if (_model.SubDirs != value)
            {
               _model.SubDirs = value;
               OnPropertyChanged();
            }
         }
      }
      
      public bool WholeWord
      {
         get { return _model.WholeWord; }
         set
         {
            if (_model.WholeWord != value)
            {
               _model.WholeWord = value;
               OnPropertyChanged();
            }
         }
      }
      
      public bool MatchCase
      {
         get { return _model.MatchCase; }
         set
         {
            if (_model.MatchCase != value)
            {
               _model.MatchCase = value;
               OnPropertyChanged();
            }
         }
      }
      public UInt32 MaxPreviewFileSizeMB
      {
         get { return _model.MaxPreViewSize; }
         set
         {
            if (_model.MaxPreViewSize != value)
            {
               _model.MaxPreViewSize = value;
               OnPropertyChanged();
            }
         }
      }
      
      public ObservableCollection<string> SearchExtensions
      {
         get { return _model.SearchExtensions; }
         set
         {
            if (_model.SearchExtensions != value)
            {
               _model.SearchExtensions = value;
               OnPropertyChanged();
            }
         }
      }
      
      public ObservableCollection<string> SearchPaths
      {
         get { return _model.SearchPaths; }
         set
         {
            if (_model.SearchPaths != value)
            {
               _model.SearchPaths = value;
               OnPropertyChanged();
            }
         }
      }
      
      public ObservableCollection<string> SearchTexts
      {
         get { return _model.SearchTexts; }
         set
         {
            if (_model.SearchTexts != value)
            {
               _model.SearchTexts = value;
               OnPropertyChanged();
            }
         }
      }
      
      public ObservableCollection<PlugInBase.SearchResultFile> SearchResultList
      {
         get { return _model.SearchResultList; }
         set
         {
            if (_model.SearchResultList != value)
            {
               _model.SearchResultList = value;
               OnPropertyChanged();
            }
         }
      }
      
            
      public Int32 SearchMinMB
      {
         get { return _model.SearchMinMB; }
         set
         {
            if (_model.SearchMinMB != value)
            {
               try
               {
                  checked
                  {
                     _model.SearchMinMB = value < 0 ? 0 : value;
                  }
               }
               catch (OverflowException ex)
               {
                  // Handle the overflow exception here
                  _model.SearchMinMB = 0;
               }
               OnPropertyChanged();
               OnPropertyChanged(nameof(FilterSummary));
            }
         }
      }
      
      public Int32 SearchMaxMB
      {
         get { return _model.SearchMaxMB; }
         set
         {
            try
            {
               checked
               {
                  _model.SearchMaxMB = value < 0 ? 0 : value;
               }
            }
            catch (OverflowException ex)
            {
               // Handle the overflow exception here
               _model.SearchMaxMB = 0;
            }
            OnPropertyChanged();
            OnPropertyChanged(nameof(FilterSummary));
         }
      }

      public Int32 MaxHistoryItems
      {
         get { return _model.MaxHistoryItems; }
         set
         {
            try
            {
               checked
               {
                  _model.MaxHistoryItems = value < 0 ? 0 : value;
               }
            }
            catch (OverflowException ex)
            {
               // Handle the overflow exception here
               _model.MaxHistoryItems = 0;
            }
            OnPropertyChanged();
         }
      }

      public Int32 WindowHeight
      {
         get { return _model.WindowHeight; }
         set
         {
            if (_model.WindowHeight != value)
            {
               _model.WindowHeight = value;
               OnPropertyChanged();
            }
         }
      }
      
      public Int32 WindowWidth
      {
         get { return _model.WindowWidth; }
         set
         {
            if (_model.WindowWidth != value)
            {
               _model.WindowWidth = value;
               OnPropertyChanged();
            }
         }
      }

      public int LocColWidth
      {
         get { return _model.LocColWidth; }
         set
         {
            if (_model.LocColWidth != value)
            {
               _model.LocColWidth = value;
               OnPropertyChanged();
            }
         }
      }

      public int ResColWidth
      {
         get { return _model.ResColWidth; }
         set
         {
            if (_model.ResColWidth != value)
            {
               _model.ResColWidth = value;
               OnPropertyChanged();
            }
         }
      }
      
      private string _excludeFolders = "";
      public string ExcludeFolders
      {
         get { return _excludeFolders; }
         set
         {
            if (_excludeFolders == value) return;
            _excludeFolders = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(FilterSummary));
         }
      }

      private DateTime? _modifiedFrom;
      public DateTime? ModifiedFrom
      {
         get { return _modifiedFrom; }
         set
         {
            if (_modifiedFrom == value) return;
            _modifiedFrom = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(FilterSummary));
         }
      }

      private DateTime? _modifiedTo;
      public DateTime? ModifiedTo
      {
         get { return _modifiedTo; }
         set
         {
            if (_modifiedTo == value) return;
            _modifiedTo = value;
            OnPropertyChanged();
            OnPropertyChanged(nameof(FilterSummary));
         }
      }
      
      private int _sortMode;
      public int SortMode
      {
         get { return _sortMode; }
         set
         {
            if (_sortMode == value) return;
            _sortMode = value;
            OnPropertyChanged();
            ApplyResultView(ResultView);
         }
      }

      private string _resultFilter = "";
      public string ResultFilter
      {
         get { return _resultFilter; }
         set
         {
            if (_resultFilter == value) return;
            _resultFilter = value;
            OnPropertyChanged();
            ApplyResultView(ResultView);
         }
      }
      
      private ConcurrentBag<SkippedFile> SkippedFilesTmp = new();

      private ObservableCollection<SkippedFile> _skippedFiles = new();
      public ObservableCollection<SkippedFile> SkippedFiles
      {
         get { return _skippedFiles; }
         private set
         {
            _skippedFiles = value;
            OnPropertyChanged();
         }
      }

      public string Title { get; set; }
      public double MaxPreviewWidth { get; set; }
      public CancellationTokenSource CancellationTokenSource { get; set; }

      public int FilesCountAll { get; private set; }

      #endregion Properties

      private ILogger Log = Serilog.Log.ForContext<vmSearch>();
      
      public event PropertyChangedEventHandler PropertyChanged;
      public ICommand SearchCommand { get; private set; }
      public Dictionary<string, UInt64> dicLineNumbers = new();


      private readonly modelSearch _model;
      private readonly string SettingsFilePath;
      private readonly string HistoryFilePath;
      private SearchHistory SearchHistory;
      private readonly Dictionary<String, ISearchInFolderPlugIn> _dicExtensionPlugin;
      public Dictionary<String, IPreviewPlugIn> _dicPrewviewPlugin { get; set; }
      private ConcurrentBag<PlugInBase.SearchResultFile> SearchResultListTmp;
      private readonly object _lock = new object();
      
      private ICollectionView _resultView;
      public ICollectionView ResultView
      {
         get { return _resultView; }
         set
         {
            _resultView = value;
            OnPropertyChanged();
         }
      }
      
      public string FilterSummary
      {
         get
         {
            List<string> parts = new();
            if (SearchMinMB > 0 || SearchMaxMB > 0)
               parts.Add(SearchMaxMB > 0 ? $"size {SearchMinMB}–{SearchMaxMB} MB" : $"size ≥ {SearchMinMB} MB");
            if (ModifiedFrom != null || ModifiedTo != null) parts.Add("date");
            if (!string.IsNullOrWhiteSpace(ExcludeFolders)) parts.Add("excluded folders");
            return parts.Count == 0 ? "no filters" : string.Join(", ", parts);
         }
      }

      /// <summary>
      /// 
      /// </summary>
      public vmSearch(string sSettingsFilePathIn, string sHistoryFilePathIn)
      {
         Log.Information("Init Search Class");
         
         _model = new modelSearch();
         SearchCommand = new RelayCommand(Execute, CanExecute);
         SettingsFilePath = sSettingsFilePathIn;
         HistoryFilePath = sHistoryFilePathIn;

         _dicExtensionPlugin = new Dictionary<String, ISearchInFolderPlugIn>();
         _dicPrewviewPlugin = new Dictionary<String, IPreviewPlugIn>();

         string sPlugInFolder = System.IO.Path.Combine(Directory.GetCurrentDirectory(), "PlugIns");
         
         (List<ISearchInFolderPlugIn> search, List<IPreviewPlugIn> preview) PlugIns = PluginLoader.LoadPlugins(sPlugInFolder);
 
         Log.Information("prepare plugins");
         foreach (ISearchInFolderPlugIn plugIn in PlugIns.search)
         {
            List<string> lstExt = plugIn.Extensions;
            plugIn.FileSearchCompleted += PlugInOnFileSearchCompleted;
            plugIn.DebugOutput += PlugInOnDebugOutput;

            if (lstExt.Count == 0)
            {//default
               _dicExtensionPlugin.Add("", plugIn);
            }
            else
            {
               foreach (String sExt in lstExt)
               {
                  if (_dicExtensionPlugin.TryGetValue(sExt.ToUpper(), out ISearchInFolderPlugIn plugInOut))
                  {
#if DEBUG
                     Log.Debug("Extension {ext} exists already in '{plugin}' (ISearchInFolderPlugIn)", sExt, plugInOut.Name);
#endif
                  }
                  else
                  {
                     _dicExtensionPlugin.Add(sExt.ToUpper(), plugIn);
                  }
               }
            }
         }
         
         foreach (IPreviewPlugIn preveiw in PlugIns.preview)
         {
            List<string> lstExt = preveiw.Extensions;

            if (lstExt.Count == 0)
            {//default
               _dicPrewviewPlugin.Add("", preveiw);
            }
            else
            {
               foreach (String sExt in lstExt)
               {
                  if (_dicPrewviewPlugin.TryGetValue(sExt.ToUpper(), out IPreviewPlugIn plugInOut))
                  {
#if DEBUG
                     Log.Debug("Extension {ext} exists already in '{plugin}' (IPreviewPlugIn)", sExt, plugInOut.Name);
#endif
                  }
                  else
                  {
                     _dicPrewviewPlugin.Add(sExt.ToUpper(), preveiw);
                  }
               }
            }
         }
      }

      /// <summary>
      /// 
      /// </summary>
      private void PlugInOnDebugOutput(Object? sender, String e)
      {
#if DEBUG
         Log.Verbose("DebugOutput = {e}", e);
#endif
      }
      
      private void PlugInOnFileSearchCompleted(Object? sender, FileSearchEventArgs e)
      {
         Log.Information("search complete");
         lock (_lock)
         {
            if (e.SkippedFiles != null)
               foreach (SkippedFile sf in e.SkippedFiles)
                  SkippedFilesTmp.Add(sf);

            // A crashed plugin must not disappear silently
            if (e.EventStatus == FileSearchEventArgs.Status.Error)
               SkippedFilesTmp.Add(new SkippedFile
               {
                  FilePath = (sender as ISearchInFolderPlugIn)?.Name ?? "plugin",
                  Reason = e.Value ?? "error"
               });
            
            if (e.EventStatus == FileSearchEventArgs.Status.Completed)
            {
               List<PlugInBase.SearchResultFile> results = e.ResultList;
               FilesCountAll += e.totalFilesAllOut.Value;

               foreach (PlugInBase.SearchResultFile result in results)
               {
                  SearchResultListTmp.Add(result);
               }
            }
         }
      }

      /// <summary>
      /// 
      /// </summary>
      /// <param name="propertyName"></param>
      protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
      {
         PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
      }
      
      private static IEnumerable<FileInfo> EnumerateFilesFiltered(string sPath, string sPattern, bool bRecurse, HashSet<string> setExcluded)
      {
         EnumerationOptions options = new()
         {
            RecurseSubdirectories = bRecurse,
            IgnoreInaccessible = true,
            // Same as before: hidden and system files are included
            AttributesToSkip = 0
         };

         return new FileSystemEnumerable<FileInfo>(
            sPath,
            (ref FileSystemEntry entry) => (FileInfo)entry.ToFileSystemInfo(),
            options)
         {
            ShouldIncludePredicate = (ref FileSystemEntry entry) =>
               !entry.IsDirectory && FileSystemName.MatchesSimpleExpression(sPattern, entry.FileName),
            // Excluded folders are not entered at all
            ShouldRecursePredicate = (ref FileSystemEntry entry) =>
               !setExcluded.Contains(entry.FileName.ToString())
         };
      }

      private static bool ValidateFileDate(FileInfo fi, DateTime? dtFrom, DateTime? dtTo)
      {
         if (dtFrom != null && fi.LastWriteTime < dtFrom.Value.Date) return false;
         if (dtTo != null && fi.LastWriteTime >= dtTo.Value.Date.AddDays(1)) return false;
         return true;
      }
      
      
      private void ApplyResultView(ICollectionView? view)
      {
         if (view == null) return;

         view.SortDescriptions.Clear();
         switch (SortMode)
         {
            case 1: view.SortDescriptions.Add(new SortDescription(nameof(ResultRow.FileSizeBytes), ListSortDirection.Descending)); break;
            case 2: view.SortDescriptions.Add(new SortDescription(nameof(ResultRow.HitCount), ListSortDirection.Descending)); break;
            case 3: view.SortDescriptions.Add(new SortDescription(nameof(ResultRow.FileName), ListSortDirection.Ascending)); break;
         }

         // Keeps the hits of one file together and in order
         view.SortDescriptions.Add(new SortDescription(nameof(ResultRow.FilePath), ListSortDirection.Ascending));
         view.SortDescriptions.Add(new SortDescription(nameof(ResultRow.SortKey), ListSortDirection.Ascending));

         string sFilter = ResultFilter.Trim();
         view.Filter = sFilter.Length == 0
            ? null
            : o => o is ResultRow r &&
                   ((r.Result ?? "").Contains(sFilter, StringComparison.OrdinalIgnoreCase) ||
                    r.FilePath.Contains(sFilter, StringComparison.OrdinalIgnoreCase));
      }
      
      #region ICommand
            
      public event EventHandler<int> ProgressChanged;
      public event EventHandler ProgressCompleted;

      /// <summary>
      /// 
      /// </summary>
      public async void Execute(object? parameter)
      {
         Log.Information("start search");
         
         SearchResultListTmp = new ConcurrentBag<SearchResultFile>();
         SearchResultList = new ObservableCollection<SearchResultFile>();
         SkippedFilesTmp = new ConcurrentBag<SkippedFile>();
         SkippedFiles = new ObservableCollection<SkippedFile>();
         ResultView = null;
         ResultFilter = "";
         FilesCountAll = 0;

         var progress = new Progress<int>(percent => 
         {
            ProgressChanged?.Invoke(this, percent); // Update progress bar in ProgressWindow
         });

         if (SearchMinMB > SearchMaxMB)
            SearchMinMB = 0;
         
         try
         {
            Log.Debug("getting extensions");
            var lstExtensionPairs = Extension
               .Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries)
               .Select(p => p.Trim())
               .Select(p =>
               {
                  string pattern = p;
                  string ext = "";

                  if (string.IsNullOrWhiteSpace(p)) return (pattern, ext);

                  if (p.StartsWith("*.")) ext = p.Substring(1);                  // "*.txt" -> ".txt"
                  else if (p.StartsWith(".")) ext = p;                           // ".pdf" -> ".pdf"
                  else if (p.Contains('.') && !p.Contains('*'))
                     ext = "." + p.Split('.').Last();                           // "myFile.txt" -> ".txt"
                  else ext = "";                                                 // e.g., "README", "data*", "*.*"

                  return (pattern, ext);
               })
               .Distinct()
               .ToList();


            List<Task> tasks = new();

#if DEBUG
            Log.Debug("seraching for search plugins");
#endif
            Dictionary<Guid, (ISearchInFolderPlugIn, List<String>)> dicPlugInSearch = new();
            // Values are read once, the loop below runs on a background thread
            string[] arrSearchPaths = Path.Split(';', StringSplitOptions.RemoveEmptyEntries);
            SearchOption searchOption = SubDirs ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
            int iMinMB = SearchMinMB;
            int iMaxMB = SearchMaxMB;
            CancellationToken token = CancellationTokenSource.Token;
            HashSet<string> setExcluded = new(
               ExcludeFolders.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries),
               StringComparer.OrdinalIgnoreCase);
            DateTime? dtFrom = ModifiedFrom;
            DateTime? dtTo = ModifiedTo;
            
            await Task.Run(() =>
            {
               foreach (var (sPattern, sExt) in lstExtensionPairs)
               {
                  List<string> lstFilesChecked = new();

                  foreach (string sSearchPath in arrSearchPaths)
                  {
                     foreach (FileInfo fi in EnumerateFilesFiltered(sSearchPath, sPattern, searchOption == SearchOption.AllDirectories, setExcluded))
                     {
                        // Patterns like *.doc also return .docx, so the extension is checked exactly
                        if (sExt.Length > 0 && !sExt.Contains('*') && !fi.Extension.Equals(sExt, StringComparison.OrdinalIgnoreCase))
                           continue;
                        
                        token.ThrowIfCancellationRequested();

                        if (ValidateFileSize(fi, iMinMB, iMaxMB) && ValidateFileDate(fi, dtFrom, dtTo))
                           lstFilesChecked.Add(fi.FullName);
                     }
                  }

                  ISearchInFolderPlugIn plugIn;
                  if (!_dicExtensionPlugin.TryGetValue(sExt.ToUpper(), out plugIn) &&
                      !_dicExtensionPlugin.TryGetValue("", out plugIn))
                  {
                     throw new NotImplementedException($"no PlugIn loaeded | 20241120-112231");
                  }

                  // Mehrere Muster desselben Plugins: Dateilisten zusammenführen
                  if (dicPlugInSearch.TryGetValue(plugIn.ID, out var existing))
                     existing.Item2.AddRange(lstFilesChecked);
                  else
                     dicPlugInSearch.Add(plugIn.ID, (plugIn, lstFilesChecked));
               }
            }, token);

            foreach (KeyValuePair<Guid, (ISearchInFolderPlugIn plugIn, List<String> Files)> kvp in dicPlugInSearch)
            {
               tasks.Add(Task.Run(() => kvp.Value.plugIn.SearchInFolder(
                  kvp.Value.Files.Distinct().ToList(),
                  SearchText,
                  MatchCase,
                  WholeWord,
                  progress,
                  CancellationTokenSource.Token), CancellationTokenSource.Token));
            }

            await Task.WhenAll(tasks);
            
            SkippedFiles = new ObservableCollection<SkippedFile>(SkippedFilesTmp.OrderBy(s => s.FilePath));
            var results = SearchResultListTmp.ToList();
            SearchResultList = new ObservableCollection<SearchResultFile>(results);
            
            // Flache Zeilenliste für das DataGrid, gruppiert nach Datei
            List<ResultRow> rows = new();
            foreach (SearchResultFile file in results)
            {
               // Ein Zustand pro Datei, standardmäßig zugeklappt
               GroupState state = new() { SourceFile = file };
               foreach (FoundItem item in file.FoundItems)
                  rows.Add(new ResultRow(file, item, state));
            }

            ICollectionView view = CollectionViewSource.GetDefaultView(rows);
            view.GroupDescriptions.Add(new PropertyGroupDescription(nameof(ResultRow.State)));
            ApplyResultView(view);
            ResultView = view;
         }
         catch (OperationCanceledException)
         {
            ProgressCompleted?.Invoke(this, EventArgs.Empty);
         }
         catch (Exception ex)
         {
            MessageBox.Show($"Error searching in folder: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            ProgressCompleted?.Invoke(this, EventArgs.Empty);
         }
         finally
         {
            ProgressCompleted?.Invoke(this, EventArgs.Empty);
         }
      }
      
      
      /// <summary>
      /// 
      /// </summary>
      /// <param name="fileInfo"></param>
      /// <param name="minFileSizeMBIn"></param>
      /// <param name="maxFileSizeMBIn"></param>
      /// <returns></returns>
      private bool ValidateFileSize(
         FileInfo fileInfo,
         Int32 minFileSizeMBIn = 0,
         Int32 maxFileSizeMBIn = 0)
      {
         if (minFileSizeMBIn == 0 && maxFileSizeMBIn == 0)
            return true;

         int fileSizeMB = Convert.ToInt32(fileInfo.Length / (1024.0 * 1024.0));

         if (!(minFileSizeMBIn == 0 && maxFileSizeMBIn == 0) &&
             (fileSizeMB < minFileSizeMBIn || fileSizeMB > maxFileSizeMBIn))
         {
#if DEBUG
            Log.Verbose("File in ValidateFileSize ignored {file}", fileInfo.Name);
#endif
            return false;
         }

         return true;
      }
      
      /// <summary>
      /// 
      /// </summary>
      /// <param name="parameter"></param>
      /// <returns></returns>
      public  bool CanExecute(object parameter)
      {
         // Logic to determine if command can execute
         return true; // Example condition
      }

      #endregion ICommand

      #region Add/Remove Search Items
      
      /// <summary>
      /// 
      /// </summary>
      public void AddItemsSearchHistory(string text = "", string path = "", string extension = "")
      {
         Log.Information("adding an item into the history");
         if (!string.IsNullOrEmpty(text))
         {
            SearchHistory.Text.Remove(text);
            SearchHistory.Text.Insert(0, text);
            while (SearchHistory.Text.Count > MaxHistoryItems)
            {
               SearchHistory.Text.RemoveAt(MaxHistoryItems);
            }

            SearchTexts = new ObservableCollection<String>(SearchHistory.Text);
         }
         if (!string.IsNullOrEmpty(extension))
         {
            SearchHistory.Extension.Remove(extension);
            SearchHistory.Extension.Insert(0, extension);
            while (SearchHistory.Extension.Count > MaxHistoryItems)
            {
               SearchHistory.Extension.RemoveAt(MaxHistoryItems);
            }
            SearchExtensions = new ObservableCollection<String>(SearchHistory.Extension);
         }
         if (!string.IsNullOrEmpty(path))
         {
            SearchHistory.Path.Remove(path);
            SearchHistory.Path.Insert(0, path);
            while (SearchHistory.Path.Count > MaxHistoryItems)
            {
               SearchHistory.Path.RemoveAt(MaxHistoryItems);
            }
            SearchPaths = new ObservableCollection<String>(SearchHistory.Path);
         }
         SaveHistory();

      }
      
      /// <summary>
      /// 
      /// </summary>
      /// <param name="item"></param>
      public void AddItemToText(string item)
      {
         AddItemsSearchHistory(text: item);
      }
      
      /// <summary>
      /// 
      /// </summary>
      /// <param name="item"></param>
      public void AddItemToExt(string item)
      {
         AddItemsSearchHistory(extension: item);
      }
      
      /// <summary>
      /// 
      /// </summary>
      /// <param name="item"></param>
      public void AddItemToPath(string item)
      {
         AddItemsSearchHistory(path: item);
      }
      
      /// <summary>
      /// 
      /// </summary>
      /// <param name="item"></param>
      public void RemoveItemText(string item)
      {
         Log.Information("removing a text item from the history");
         if (SearchHistory.Text.Contains(item))
         {
            SearchHistory.Text.Remove(item);
            SaveHistory();
            SearchTexts = new ObservableCollection<String>(SearchHistory.Text);
         }
      }
      
      /// <summary>
      /// 
      /// </summary>
      /// <param name="item"></param>
      public void RemoveItemExt(string item)
      {
         Log.Information("removing an extension item from the history");
         if (SearchHistory.Extension.Contains(item))
         {
            SearchHistory.Extension.Remove(item);
            SaveHistory();
            SearchExtensions = new ObservableCollection<String>(SearchHistory.Extension);
         }
      }
      
      /// <summary>
      /// 
      /// </summary>
      /// <param name="item"></param>
      public void RemoveItemPath(string item)
      {
         Log.Information("removing a path item from the history");
         if (SearchHistory.Path.Contains(item))
         {
            SearchHistory.Path.Remove(item);

            SaveHistory();
            
            SearchPaths = new ObservableCollection<String>(SearchHistory.Path);
         }
      }
      #endregion Add/Remove Search Items
      
      #region Save/Load/Delete user files
      
      /// <summary>
      /// 
      /// </summary>
      public void SaveHistory()
      {
         Log.Information("saving history");
         if (!File.Exists(HistoryFilePath))
         {
            Directory.CreateDirectory(System.IO.Path.GetDirectoryName(HistoryFilePath));
            SearchHistory = new SearchHistory();
         }
         
         var updatedJson = JsonConvert.SerializeObject(SearchHistory, Formatting.Indented);
         File.WriteAllText(HistoryFilePath, updatedJson); // Save to file
      }
      
      /// <summary>
      /// 
      /// </summary>
      public void LoadHistory()
      {
         Log.Information("loading history");
         // Clear existing items before loading new history
         SearchPaths.Clear();
         SearchExtensions.Clear();
         SearchTexts.Clear();

         if (File.Exists(HistoryFilePath))
         {
            var json = File.ReadAllText(HistoryFilePath);
            SearchHistory = JsonConvert.DeserializeObject<SearchHistory>(json);

            if (SearchHistory != null)
            {

               SearchPaths.AddRange(SearchHistory.Path.Distinct().ToList());
               SearchExtensions.AddRange(SearchHistory.Extension.Distinct().ToList());
               SearchTexts.AddRange(SearchHistory.Text.Distinct().ToList());
            }
         }
      }
      
      /// <summary>
      /// 
      /// </summary>
      public void LoadSettings()
      {
         Log.Information("loading settings");
         if (!File.Exists(SettingsFilePath))
         { //Default value
            MaxPreviewFileSizeMB = 5;
            SubDirs = false;
            WholeWord = false;
            MatchCase = false;
            SearchMinMB = 0;
            SearchMaxMB = 0;
            MaxPreviewWidth = 400;
            MaxHistoryItems = 10;
            SearchText = "";
            Extension = "";
            Path = "";
            LocColWidth = 140;
            ResColWidth = 400;
            ExcludeFolders = "bin, obj, .git";
         }
         else
         {
            
            string json = File.ReadAllText(SettingsFilePath);
            Settings settings = JsonConvert.DeserializeObject<Settings>(json);

            MaxPreviewFileSizeMB = settings.MaxPreviewSize;
            SubDirs = settings.SubDirs;
            WholeWord = settings.WholeWord;
            MatchCase = settings.MatchCase;
            SearchMinMB = settings.SearchMinMB;
            SearchMaxMB = settings.SearchMaxMB;
            MaxPreviewWidth = settings.MaxPreviewWidth;
            WindowHeight = settings.WindowHeight;
            WindowWidth = settings.WindowWidth;
            MaxHistoryItems = settings.MaxHistoryItems;
            SearchText = settings.SearchText;
            Extension = settings.Extension;
            Path = settings.Path;
            LocColWidth = settings.LocColWidth;
            ResColWidth = settings.ResColWitdth;
            ExcludeFolders = settings.ExcludeFolders ?? "";

         }
      }
      
      /// <summary>
      /// 
      /// </summary>
      public void SaveSettings()
      {
         Log.Information("saving settings");
         JsonSerializerSettings jsonSettings = new()
         {
            Formatting = Formatting.Indented
         };

         Settings settings = new()
         {
            MaxPreviewSize = MaxPreviewFileSizeMB,
            SubDirs = SubDirs,
            WholeWord = WholeWord,
            MatchCase = MatchCase,
            SearchMinMB = SearchMinMB,
            SearchMaxMB = SearchMaxMB,
            MaxPreviewWidth = MaxPreviewWidth,
            WindowHeight = WindowHeight,
            WindowWidth = WindowWidth,
            MaxHistoryItems = MaxHistoryItems,
            SearchText = SearchText,
            Extension = Extension,
            Path = Path,
            LocColWidth = LocColWidth,
            ResColWitdth = ResColWidth,
            ExcludeFolders = ExcludeFolders
         };

         string json = JsonConvert.SerializeObject(settings, jsonSettings);
         // Save the JSON to a file
         File.WriteAllText(SettingsFilePath, json);
      }
      
      /// <summary>
      /// 
      /// </summary>
      public void DeleteHistory()
      {  
         Log.Information("delete whole history");  
         SearchPaths.Clear();
         SearchExtensions.Clear();
         SearchTexts.Clear();
            
         File.Delete(HistoryFilePath);
      }
      
      #endregion Save/Load user files
   }
}