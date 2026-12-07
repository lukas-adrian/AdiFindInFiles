using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using FindInFiles.Classes;
using FindInFiles.Extensions;
using FindInFiles.Model;
using FindInFiles.ProgressBarWindow;
using FindInFiles.View;
using FindInFiles.ViewModel;
using PlugInBase;
using Serilog;

namespace FindInFiles
{
   public partial class MainWindow : Window
   {
      private static readonly ILogger Log = Serilog.Log.ForContext<MainWindow>();
      private readonly GridLength _gLengthOptionsHeight = new(60);
      private ProgressWindow _pgWindow;

      private const UInt32 ONE_MB = 1048576;
      private string _sLastPreviewFile = "";

      /// <summary>
      /// 
      /// </summary>
      public MainWindow()
      {
         InitializeComponent();
         
         Assembly currentAssembly = Assembly.GetEntryAssembly();
         if (currentAssembly == null)
         {
            currentAssembly = Assembly.GetCallingAssembly();
         }

         object[] companyAttributes = currentAssembly.GetCustomAttributes(typeof(AssemblyCompanyAttribute), false);
         string sCompanyName = ((AssemblyCompanyAttribute)companyAttributes[0]).Company;

         object[] productAttributes = currentAssembly.GetCustomAttributes(typeof(AssemblyProductAttribute), false);
         string sProductName = ((AssemblyProductAttribute)productAttributes[0]).Product;

         Log.Information("Loading application JSON settings");

         string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
         string sHistoryFilePath = Path.Combine(appDataPath, sCompanyName, sProductName, "searchHistory.json");
         string sSettingsFilePath = Path.Combine(appDataPath, sCompanyName, sProductName, "settings.json");
         vmSearch vm = new(sSettingsFilePath, sHistoryFilePath);

         DataContext = vm;

         Version? ver = currentAssembly.GetName().Version;
         String sVersNo = "unkown Version";
         if (ver != null)
            sVersNo = ver.ToString();

         vm.Title = $"{currentAssembly.GetName().Name} ({sVersNo})";

         vm.LoadSettings();
         vm.LoadHistory();

         SplitterColumn.Width = new GridLength(0);
         PreviewColumn.Width = new GridLength(0);

         WarmUpGrid(vm);
         
         vm.ProgressChanged += Vm_ProgressChanged;
         vm.ProgressCompleted += Vm_ProgressCompleted;
      }

      private void WarmUpGrid(vmSearch vm)
      {
         // Dummy file, only needed so the grid can measure one row
         SearchResultFile dummyFile = new SearchResultFile { FilePath = "x" };
         GroupState dummyState = new GroupState { IsExpanded = true, SourceFile = dummyFile };

         List<ResultRow> rows = new()
         {
            new ResultRow(dummyFile, new FoundItem { Result = "x" }, dummyState)
         };

         ICollectionView view = CollectionViewSource.GetDefaultView(rows);
         view.GroupDescriptions.Add(new PropertyGroupDescription(nameof(ResultRow.State)));

         vm.ResultView = view;
         dgResult.UpdateLayout();

         // Set the saved width only after measuring
         dgResult.Columns[0].Width = new DataGridLength(vm.LocColWidth);

         vm.ResultView = null;
      }
      
      #region private Functions

      /// <summary>
      /// 
      /// </summary>
      private void ShowCurrentFileInPrewView(SearchResultFile searchResult, int? Page, int? LineNumberSelectIn)
      {
         Log.Information("ExpandTree");
#if DEBUG
         Log.Debug("PreviewColumn.Width.Value = {Width}", PreviewColumn.Width.Value);
#endif         
         if (PreviewColumn.Width.Value == 0)
            return;

         if (searchResult == null) return;

         vmSearch vm = DataContext as vmSearch;

         string sFilePath = searchResult.FilePath;
#if DEBUG
         Log.Debug("sFilePath = {sFilePath}", sFilePath);
#endif
         if (string.Compare(_sLastPreviewFile, sFilePath, StringComparison.OrdinalIgnoreCase) != 0)
         {
            _sLastPreviewFile = sFilePath;

            if (vm.dicLineNumbers.TryGetValue(sFilePath, out UInt64 outByteLength))
            {
               if (outByteLength > (ONE_MB * vm.MaxPreviewFileSizeMB))
               {
                  StringBuilder sbText = new StringBuilder();
                  sbText.AppendLine($"File {Path.GetFileName(sFilePath)} is bigger than {vm.MaxPreviewFileSizeMB} MB");
                  sbText.AppendLine($"Current File size is {((double)outByteLength / (double)ONE_MB).ToString("0.00", CultureInfo.CurrentUICulture)} MB");

                  Log.Information("File size is too big");
                  return;
               }
            }
         }
         
         IPreviewPlugIn previewPlugin = null;
         if (vm._dicPrewviewPlugin.TryGetValue(Path.GetExtension(sFilePath).ToUpper(), out previewPlugin))
         {
#if DEBUG
            Log.Debug("Plugin '{name}' found for = {ext}", previewPlugin.Name, Path.GetExtension(sFilePath).ToUpper());
#endif
            Log.Information("Preview Plugin found");
         }
         else
         {//no preview maybe

            if (Classes.Helper.IsTextFile(sFilePath))
            {
#if DEBUG
               Log.Debug("File '{name}' was recognized as some textfile", Path.GetFileName(sFilePath).ToUpper());
#endif
               if (vm._dicPrewviewPlugin.TryGetValue("", out previewPlugin))
               {
                  Log.Information("get the default Preview Plugin");
               }
            }
            else
            {
               TextBlock noPreviewText = new TextBlock
               {
                  Text = "No Preview Available", // More descriptive text
                  HorizontalAlignment = System.Windows.HorizontalAlignment.Center,
                  VerticalAlignment = System.Windows.VerticalAlignment.Center,
                  FontSize = 18, // Make it bigger
                  FontWeight = System.Windows.FontWeights.SemiBold, // Make it bolder
                  Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.Gray), // Softer color
                  TextWrapping = System.Windows.TextWrapping.Wrap, // Allow text to wrap if the space is small
                  TextAlignment = System.Windows.TextAlignment.Center // Center text within the TextBlock
               };

               PreviewHost.Content = noPreviewText;
               return;
            }


         }
         
         ParameterHelper param = new()
         {
            LineNumber = LineNumberSelectIn,
            PageNumber = Page
         };
         
         Log.Information("set plugin to control");
         Control previewControl = previewPlugin.GetPreviewControl(sFilePath);
         PreviewHost.Content = previewControl;
         
         Log.Information("scroll and select text");
         previewPlugin.GoTo(param);
      }


      #endregion private Functions

      #region Events

      /// <summary>
      /// 
      /// </summary>
      /// <param name="sender"></param>
      /// <param name="e"></param>
      private void PreViewSplitter_OnDragCompleted(Object sender, DragCompletedEventArgs e)
      {
         vmSearch vm = DataContext as vmSearch;
         vm.MaxPreviewWidth = PreviewColumn.Width.Value;
      }

      // /// <summary>
      // /// 
      // /// </summary>
      // /// <param name="sender"></param>
      // /// <param name="e"></param>
      // private void CbSearchPath_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
      // {
      //    vmSearch vm = DataContext as vmSearch;
      //    vm.AddItemToPath(cbSearchPath.SelectedItem?.ToString());
      // }

      /// <summary>
      /// 
      /// </summary>
      /// <param name="sender"></param>
      /// <param name="e"></param>
      private void CbSearchText_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
      {
         vmSearch vm = DataContext as vmSearch;
         vm.AddItemToText(cbSearchText.SelectedItem?.ToString());
      }

      /// <summary>
      /// 
      /// </summary>
      /// <param name="sender"></param>
      /// <param name="e"></param>
      private void CbSearchExt_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
      {
         vmSearch vm = DataContext as vmSearch;
         vm.AddItemToExt(cbSearchExt.SelectedItem?.ToString());
      }

      /// <summary>
      /// 
      /// </summary>
      /// <param name="sender"></param>
      /// <param name="e"></param>
      private void ButPreview_Click(Object sender, RoutedEventArgs e)
      {
         vmSearch vm = DataContext as vmSearch;

         if (PreviewColumn.Width.Value == 0)
         {
            SplitterColumn.Width = new GridLength(4);
            PreviewColumn.Width = new GridLength(vm.MaxPreviewWidth);
            butPreview.Content = "<<<";

            // Tuple<SearchResultFile, FoundItem?>? foundItems = Helper.GetCurrentTreeViewItem(tvResult, tvResult.SelectedItem);
            // if (foundItems is { Item2: not null })
            //    ShowCurrentFileInPrewView(
            //       foundItems.Item1,
            //       Page: foundItems.Item2.Page,
            //       LineNumberSelectIn: foundItems.Item2.LineNumber);
         }
         else
         {
            PreviewColumn.Width = new GridLength(0); // Hide panel
            SplitterColumn.Width = new GridLength(0);
            butPreview.Content = ">>>";
         }
      }

      /// <summary>
      /// 
      /// </summary>
      /// <param name="sender"></param>
      /// <param name="e"></param>
      private void ButOptions_Click(Object sender, RoutedEventArgs e)
      {
         SettingsWindow dlg = new() { Owner = this, DataContext = DataContext };
         dlg.ShowDialog();
      }

      // /// <summary>
      // /// 
      // /// </summary>
      // /// <param name="sender"></param>
      // /// <param name="e"></param>
      // private void ButPath_Click(object sender, RoutedEventArgs e)
      // {
      //    var openFolderDialog = new Microsoft.Win32.OpenFolderDialog
      //    {
      //       Title = "Select a Directory",
      //       DefaultDirectory = @"C:\"
      //    };
      //
      //    if (openFolderDialog.ShowDialog() == true)
      //    {
      //       string selectedPath = openFolderDialog.FolderName;
      //
      //       vmSearch vm = DataContext as vmSearch;
      //
      //       if (vm.SearchPaths.All(path => string.Compare(path, selectedPath, StringComparison.OrdinalIgnoreCase) != 0))
      //          vm.SearchPaths.Add(selectedPath);
      //
      //       cbSearchPath.SelectedItem = selectedPath; // Set selected path
      //       vm.AddItemToPath(cbSearchPath.Text);
      //    }
      // }

      /// <summary>
      /// 
      /// </summary>
      /// <param name="sender"></param>
      /// <param name="percent"></param>
      private void Vm_ProgressChanged(object sender, int percent)
      {
         _pgWindow.UpdateProgress(percent); // Update progress bar in ProgressWindow
      }

      /// <summary>
      /// 
      /// </summary>
      /// <param name="sender"></param>
      /// <param name="e"></param>
      private void Vm_ProgressCompleted(object sender, EventArgs e)
      {
         Log.Information("search is complete");
         _pgWindow.Close(); // Close ProgressWindow on completion
         gSearch.IsEnabled = true;

         vmSearch vm = DataContext as vmSearch;

         if (vm.FilesCountAll == 1)
            tbStatusBar.Text = $"in {vm.SearchResultList.Count} of {vm.FilesCountAll} file found";
         else
            tbStatusBar.Text = $"in {vm.SearchResultList.Count} of {vm.FilesCountAll} files found";
         
         if (vm.SkippedFiles.Count > 0)
         {
            tbSkipped.Text = $"{vm.SkippedFiles.Count} skipped";
            tbSkipped.Visibility = Visibility.Visible;
         }
         else
            tbSkipped.Visibility = Visibility.Collapsed;

         Dispatcher.BeginInvoke(new Action(() =>
         {
            // Nur die erste Gruppe kurz aufklappen, damit eine Datenzeile gemessen wird
            CollectionViewGroup? firstGroup = dgResult.Items.Groups?.OfType<CollectionViewGroup>().FirstOrDefault();
            if (firstGroup?.Items.FirstOrDefault() is not ResultRow firstRow) return;

            firstRow.State.IsExpanded = true;
            dgResult.UpdateLayout();
            firstRow.State.IsExpanded = false;
         }), System.Windows.Threading.DispatcherPriority.Loaded);
      }

      private void cbSearchText_KeyDown(object sender, KeyEventArgs e)
      {
         if (e.Key == Key.Enter)
         {
            // Prevent the 'Ding' sound and the newline character
            e.Handled = true; 
        
            // Trigger your existing search logic
            ButSearch_Click(sender, e);
         }
      }
      
      private void ButPathAdd_Click(object sender, RoutedEventArgs e)
      {
         (DataContext as vmSearch)?.PathItems.Add(new PathItem());
      }

      private void ButPathRemove_Click(object sender, RoutedEventArgs e)
      {
         if (DataContext is not vmSearch vm) return;
         if (((FrameworkElement)sender).DataContext is not PathItem item) return;

         vm.PathItems.Remove(item);

         // Always keep one row
         if (vm.PathItems.Count == 0) vm.PathItems.Add(new PathItem());
      }

      private void ButPathRow_Click(object sender, RoutedEventArgs e)
      {
         if (((FrameworkElement)sender).DataContext is not PathItem item) return;

         // Folder dialog as in ButPath_Click, the result goes to item.Value
      }
      
      /// <summary>
      /// 
      /// </summary>
      /// <param name="sender"></param>
      /// <param name="e"></param>
      private async void ButSearch_Click(object sender, RoutedEventArgs e)
      {
         Log.Information("Start to search");
         vmSearch vm = DataContext as vmSearch;

         // All paths come from the path list
         List<string> lstPaths = vm.Path.Split(';', StringSplitOptions.RemoveEmptyEntries).ToList();
         if (lstPaths.Count == 0)
         {
            MessageBox.Show("No folder given", "SearchInFiles", MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            return;
         }

         List<string> lstMissing = lstPaths.Where(p => !Directory.Exists(p)).ToList();
         if (lstMissing.Count > 0)
         {
#if DEBUG
            Log.Debug("Folders {folders} don't exist", string.Join(";", lstMissing));
#endif
            MessageBox.Show("Folder does not exist:\n" + string.Join("\n", lstMissing), "SearchInFiles", MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            return;
         }

         string searchTerm = cbSearchText.Text; // Get search term from ComboBox
         if (string.IsNullOrEmpty(searchTerm))
         {
#if DEBUG
            Log.Debug("Search term is empty");
#endif
            MessageBox.Show("Search term is empty", "SearchInFiles", MessageBoxButton.OK, MessageBoxImage.Stop, MessageBoxResult.OK);
            return;
         }

         vm.CancellationTokenSource = new CancellationTokenSource();
         _pgWindow = new ProgressWindow(vm.CancellationTokenSource);
         _pgWindow.Owner = this;
         _pgWindow.WindowStartupLocation = WindowStartupLocation.CenterOwner;
         _pgWindow.Show();
         _pgWindow.SetCollecting();

         (DataContext as vmSearch)?.SearchCommand.Execute(null);

         gSearch.IsEnabled = false;

         vm.AddItemsSearchHistory(cbSearchText.Text, vm.Path, cbSearchExt.Text);
         
         // Every path goes into the history on its own, reversed so the first row ends up on top
         foreach (string sPath in Enumerable.Reverse(lstPaths))
            vm.AddItemToPath(sPath);
      }

      /// <summary>
      /// 
      /// </summary>
      /// <param name="sender"></param>
      /// <param name="e"></param>
      private void OpenFile_Click(object sender, RoutedEventArgs e)
      {
         Tuple<SearchResultFile, FoundItem?>? foundItems = GetSelectedRow();
         //Tuple<SearchResultFile, FoundItem?>? foundItems = Helper.GetCurrentTreeViewItem(tvResult, tvResult.SelectedItem);

         if (foundItems != null && File.Exists(foundItems?.Item1.FilePath))
         {
            try
            {
               System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(foundItems?.Item1.FilePath) { UseShellExecute = true });
            }
            catch (System.ComponentModel.Win32Exception ex)
            {
               if (ex.NativeErrorCode == 193)
               {
                  MessageBox.Show("The file is not a valid executable. The system will try to open it with the associated application.");
                  try
                  {
                     System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo("explorer.exe", "/select," + foundItems?.Item1.FilePath) { UseShellExecute = true });
                  }
                  catch (Exception innerEx)
                  {
                     MessageBox.Show($"Error opening file {foundItems?.Item1.FilePath}: {innerEx.Message}");
                  }
               }
               else
               {
                  MessageBox.Show($"Error opening file {foundItems?.Item1.FilePath}: {ex.Message}");
               }
            }
         }
         else
         {
            MessageBox.Show("File not found.");
         }
      }

      /// <summary>
      /// 
      /// </summary>
      /// <param name="sender"></param>
      /// <param name="e"></param>
      private void ShowInExplorer_Click(object sender, RoutedEventArgs e)
      {
         Tuple<SearchResultFile, FoundItem?>? foundItems = GetSelectedRow();
         //Tuple<SearchResultFile, FoundItem?>? foundItems = Helper.GetCurrentTreeViewItem(tvResult, tvResult.SelectedItem);

         if (File.Exists(foundItems?.Item1.FilePath))
         {
            string arguments = $"/select, \"{foundItems?.Item1.FilePath}\"";
            Process.Start("explorer.exe", arguments);
         }
         else
         {
            MessageBox.Show("File not found.");
         }
      }

      /// <summary>
      /// 
      /// </summary>
      /// <param name="sender"></param>
      /// <param name="e"></param>
      private void ClearSearchResults_Click(Object sender, RoutedEventArgs e)
      {
         vmSearch vm = DataContext as vmSearch;
         vm.SearchResultList.Clear();
      }

      /// <summary>
      /// 
      /// </summary>
      /// <param name="sender"></param>
      /// <param name="e"></param>
      private void MainWindow_OnClosing(Object? sender, CancelEventArgs e)
      {
         vmSearch vm = DataContext as vmSearch;
         vm.SaveHistory();
         
         if (dgResult.Columns[0].ActualWidth > dgResult.MinColumnWidth)
            vm.LocColWidth = (int)dgResult.Columns[0].ActualWidth;
         if (dgResult.Columns[1].ActualWidth > dgResult.MinColumnWidth)
            vm.ResColWidth = (int)dgResult.Columns[1].ActualWidth;
         vm.SaveSettings();
      }

      /// <summary>
      /// 
      /// </summary>
      /// <param name="sender"></param>
      /// <param name="e"></param>
      private void RemoveButton_Click(object sender, RoutedEventArgs e)
      {
         var button = sender as Button;
         vmSearch vm = DataContext as vmSearch;

         // Path history entries sit in the rows' ComboBoxes, so the path is in Tag
         if (button?.Tag is string sPath)
         {
            vm.RemoveItemPath(sPath);
            return;
         }

         if (button?.CommandParameter is Object[] objParameters)
         {
            if (objParameters[0] == cbSearchText)
               vm.RemoveItemText(objParameters[1].ToString());
            else if (objParameters[0] == cbSearchExt)
               vm.RemoveItemExt(objParameters[1].ToString());
         }
      }


      /// <summary>
      /// 
      /// </summary>
      /// <param name="sender"></param>
      /// <param name="e"></param>
      private void TbMinMax_PreviewTextInput(object sender, TextCompositionEventArgs e)
      {
         if (!char.IsDigit(e.Text, 0) && e.Text != ".")
         {
            e.Handled = true;
         }

         if ((e.Text == ".") && ((sender as TextBox).Text.IndexOf('.') > -1))
         {
            e.Handled = true;
         }
      }

      /// <summary>
      /// 
      /// </summary>
      /// <param name="sender"></param>
      /// <param name="e"></param>
      private void TbNumberic_Pasting(object sender, DataObjectPastingEventArgs e)
      {
         string clipboardText = e.DataObject.GetData(typeof(string)) as string;
         if (clipboardText != null && !clipboardText.IsNumeric())
         {
            e.CancelCommand(); // Prevent the paste operation
         }
      }

      #endregion Events
      
      
      private Tuple<SearchResultFile, FoundItem?>? GetSelectedRow()
      {
         if (dgResult.SelectedItem is not ResultRow row) return null;
         return Tuple.Create(row.ParentFile, (FoundItem?)row.Item);
      }

      private void DgResult_OnSelectionChanged(object sender, SelectionChangedEventArgs e)
      {
         if (dgResult.SelectedItem is ResultRow row)
            ShowCurrentFileInPrewView(
               row.ParentFile,
               Page: row.Item.Page,
               LineNumberSelectIn: row.Item.LineNumber);
      }

      private void CtrlExpandTree_Click(object sender, RoutedEventArgs e)
      {
         SetAllGroupsExpanded(true);
      }

      private void CtrlCollapseTree_Click(object sender, RoutedEventArgs e)
      {
         SetAllGroupsExpanded(false);
      }

      private void SetAllGroupsExpanded(bool expanded)
      {
         if (dgResult.Items.Groups == null) return;

         foreach (CollectionViewGroup group in dgResult.Items.Groups.OfType<CollectionViewGroup>())
         {
            if (group.Name is GroupState state)
               state.IsExpanded = expanded;
         }
      }

      private void TbSkipped_Click(Object sender, MouseButtonEventArgs e)
      {
         new SkippedFilesWindow { Owner = this, DataContext = DataContext }.Show();
      }
   }

}