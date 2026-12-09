# About the Project

A small and fast tool to find a search term in text, PDF or Microsoft Office files. Created with Rider/Visual Studio and .NET 10.

![main.png](images/mainwindow.png)

## Features

* Search in several folders at once (one row per path, with a history per row)
* Results grouped by file, collapsible, with the line, page, sheet or cell of every hit
* Sort the results (path, size, hits, file name) and filter them with a second search term
* Filters: file size, modified date and excluded folders (excluded folders are never entered, which keeps big trees fast)
* Preview of the selected file at the hit
* List of skipped files with the reason (binary file, unsupported format, locked or damaged file)
* Every file type is handled by a plugin: text files, PDF, LibreOffice, Microsoft Office (docx, xlsx, pptx and their macro/template variants)

Legacy binary formats like `.doc`, `.xls` and `.ppt` are not supported. They show up in the list of skipped files.

To avoid for example opening big files in the preview window or searching just a limited range of files there are some settings:

![settings.png](images/settings.png)

## Download

Just download the zip file and extract it somewhere. There is no setup file yet.

Download (version 2025.05.26.12, newer builds are planned): [FindInFiles-2025.05.26.12.zip](https://github.com/lukas-adrian/FindInFiles/releases/download/2025.05.26.12/FindInFiles-2025.05.26.12.zip)

The application needs the .NET 10 Desktop Runtime.

## Additional libraries

All libraries links are listed in the plugin folders in the README

## PlugIns

See: [FindInFiles.PlugIns](https://github.com/lukas-adrian/FindInFiles.PlugIns)

To create a plugin just reference PlugInBase and implement `ISearchInFolderPlugIn`.
You can use my plugin SearchInTextFilesKMP as a template.

```csharp
public Task<List<FileSearchEventArgs>> SearchInFolder(
   List<String> lstAllFiles,
   String searchTerm,
   bool matchCase,
   bool wholeWord,
   IProgress<Int32> progress,
   CancellationToken cancellationToken);
```

* lstAllFiles, the files the plugin has to search in (the application collects them, including the file size filter and the excluded folders)
* searchTerm, the text to look for
* matchCase, match case only
* wholeWord, match whole words only
* progress, reports the percentage for the waiting bar
* cancellationToken, for cancelling

Results and skipped files are returned with the event `FileSearchCompleted`:

* `ResultList`, the files with their hits
* `SkippedFiles` (optional), files that could not be searched with the reason

Every plugin has its own `ID` (GUID) and lists its file extensions. An extension may belong to only one plugin, a plugin can handle several extensions. The plugin dll is named `*.fif.dll` and sits in its own folder below `PlugIns`.

## Ideas/ToDo's

* ~~(todo) add more PlugIns like PDF, Office Documents, etc~~
* ~~(todo) PlugIns including PreViewWindow like TextFiles + TextPreViewWindow, PDF + PDF PreViewWindow~~
* ~~(todo) add optional page number and not only row number for PDFs~~
* ~~(todo) searching in multiple folders~~
* ~~(idea) treeview, add some columns for filesize and amount of results~~
* ~~(todo) expand the tree is too slow if there are a lot of nodes~~
* ~~(idea) Tabs (I don't like that idea anymore)~~
* ~~(idea) optional profiles for the history (dropped)~~
* ~~(todo) dark theme and a better design~~
* (todo) setup file
* (idea) export of the results (csv, clipboard)
* (idea) archives (zip) and e-mails (eml, msg) as plugins
* (idea) show the hits while the search is still running

## License

This project is licensed under the MIT License. See the [LICENSE](LICENSE.md) file for more details.
