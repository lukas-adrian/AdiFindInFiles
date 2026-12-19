# AdiFindInFiles

A small, portable and fast tool to find a search term in text, PDF, Microsoft Office and LibreOffice files. Created with Rider and .NET 10 (WPF).

![main.png](images/mainwindow.png)

## Features

* Search in several folders at once (one row per path, with a history)
* Results grouped by file (collapsible), with the line, page, paragraph, sheet or cell of every hit
* Sort the results and filter them with a second search term
* Filters for file size, modification date and excluded folders (excluded folders are never entered, which keeps big trees fast)
* Preview of the selected file, jumps to the hit
* List of skipped files with the reason (binary file, unsupported format, unreadable or damaged file)
* Light and dark theme (the dark theme is experimental)
* Every file type is handled by a plugin, so new file types can be added without changing the application
* For a log file start the application with --log or create an empty file log.txt next to it. The log is written to the logs folder of the data folder.
* Start a search from the Explorer: "Search here with AdiFindInFiles" in the context menu of folders
* The preview opens directly at the selected hit

## Start options

### Search from the Explorer

*Settings → Add to Explorer menu* adds **Search here with AdiFindInFiles** to the context menu of folders (right click on a folder or on the empty area inside a folder). On Windows 11 the entry is below *Show more options*. It is written for the current user only and can be removed again in the settings.

### Parameters

* `AdiFindInFiles.exe "C:\some\folder"` starts with this folder as search path
* `AdiFindInFiles.exe --log` writes a log file (or create an empty file `log.txt` next to the exe). The log is written into the `logs` folder of the data folder and contains file paths and search terms.

### Portable

Settings and history are stored in the `Data` folder next to the application as long as the file `portable.txt` is there. Delete it to store them in `%AppData%\AdiFindInFiles` instead. If the folder is not writable, the application uses AppData.

## Supported file types

| Plugin | Files |
|---|---|
| Text files (default) | all text files, it is also used for every extension no other plugin handles |
| PDF | pdf |
| Microsoft Office | docx, xlsx, pptx and their macro/template variants |
| LibreOffice | odt, ods, odp and their templates |

Legacy binary formats like `.doc`, `.xls` and `.ppt` are not supported. They show up in the list of skipped files.

Add to Explorer menu adds Search here with AdiFindInFiles to the context menu of folders. The application also accepts a folder as parameter.

To avoid for example opening big files in the preview or searching just a limited range of files there are some settings:

![settings.png](images/settings.png)

## Download

Download the zip/7z file of the latest release, extract it somewhere and start the application. There is no setup file yet.

[Latest release](https://github.com/lukas-adrian/AdiFindInFiles/releases/latest)

The application needs the .NET 10 Desktop Runtime. Settings and history are stored in your AppData folder.

## Additional libraries

All libraries links are listed in the plugin folders in the README

## PlugIns

See: [AdiFindInFiles.PlugIns](https://github.com/lukas-adrian/AdiFindInFiles.PlugIns)

A plugin is a folder below `PlugIns` with a dll named `*.fif.dll`. To create a plugin just reference PlugInBase. You can use my plugin SearchInTextFilesKMP as a template.

Every plugin has its own `ID` (GUID) and lists its file extensions. An extension may belong to only one plugin, a plugin can handle several extensions.

### Search plugin

Implement `ISearchInFolderPlugIn`:

```csharp
public Task<List<FileSearchEventArgs>> SearchInFolder(
   List<String> lstAllFiles,
   String searchTerm,
   bool matchCase,
   bool wholeWord,
   IProgress<Int32> progress,
   CancellationToken cancellationToken);
```

* lstAllFiles, the files the plugin has to search in (the application collects them, including the size and date filter and the excluded folders)
* searchTerm, the text to look for
* matchCase, match case only
* wholeWord, match whole words only
* progress, reports the percentage for the waiting bar
* cancellationToken, for cancelling

Results are returned with the event `FileSearchCompleted`:

* `ResultList`, the files with their hits (line, page, paragraph, sheet, column or row)
* `SkippedFiles` (optional), files that could not be searched with the reason

### Preview plugin

Implement `IPreviewPlugIn`. `GetPreviewControl` returns the control for a file, `GoTo` jumps to the hit with the values of `ParameterHelper` (`LineNumber`, `PageNumber`, `Cell`, `SearchText`).

### Compatibility

`PlugInBase` is shared by the application and all plugins. Changes there are only additive (new optional properties), so existing plugins keep working.

A plugin is executable code, so only use plugins from sources you trust.

## Ideas/ToDo's

* ~~(todo) add more PlugIns like PDF, Office Documents, etc~~
* ~~(todo) PlugIns including PreViewWindow like TextFiles + TextPreViewWindow, PDF + PDF PreViewWindow~~
* ~~(todo) add optional page number and not only row number for PDFs~~
* ~~(todo) searching in multiple folders~~
* ~~(idea) treeview, add some columns for filesize and amount of results~~
* ~~(todo) expand the tree is too slow if there are a lot of nodes~~
* ~~(todo) change the design, dark theme~~
* ~~(idea) Tabs and profiles for the history (dropped)~~
* (idea) archives (zip) and e-mails (eml, msg) as plugins
* (idea) show the hits while the search is still running
* (not sure yet) finish the dark theme (date picker, check boxes)
* (not sure yet) combine with VoidTools Everything, find files with everything, search in the files with AdiFindInFiles (but optinal because it need everything in the background)

## License

This project is licensed under the MIT License. See the [LICENSE](LICENSE.md) file for more details.
