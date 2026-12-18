using System.IO;
using System.Windows;
using AdiFindInFiles.Classes;
using Serilog;

   
namespace AdiFindInFiles;

/// <summary>
/// Interaction logic for App.xaml
/// </summary>
public partial class App : Application
{
   public App()
   {
      // Started from the Explorer menu the working directory is the browsed folder
      Directory.SetCurrentDirectory(AppContext.BaseDirectory);
      
      // Set up the global Serilog logger
      bool bLogToFile =
         Environment.GetCommandLineArgs().Skip(1).Contains("--log", StringComparer.OrdinalIgnoreCase) ||
         File.Exists(Path.Combine(AppContext.BaseDirectory, "log.txt"));

      LoggerConfiguration config = new LoggerConfiguration()
         .MinimumLevel.Information()
         .WriteTo.Console();

      if (bLogToFile)
      {
         config = config.WriteTo.File(
            Path.Combine(AppPaths.DataFolder, "logs", "log-.txt"),
            rollingInterval: RollingInterval.Day,
            retainedFileCountLimit: 7);
      }

      Log.Logger = config.CreateLogger();

      //Application.Current.ThemeMode = ThemeMode.System;
      // You can now use Serilog.Log or Serilog.Log.ForContext<T>() anywhere in your app
   }
   
   protected override void OnExit(ExitEventArgs e)
   {
      // Last log call: writes everything that is still buffered
      Log.CloseAndFlush();
      base.OnExit(e);
   }
}