using System.Threading;
using System.Windows.Threading;

namespace Trackvite.Windows;

public partial class App : Application
{
    private Mutex? instance;
    private bool ownsMutex;
    internal static string DataFolder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Trackvite");
    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        var smoke = e.Args.Length == 2 && e.Args[0] == "--smoke-test";
        if (smoke) DataFolder = Path.GetFullPath(e.Args[1]);
        else
        {
            instance = new Mutex(true, "Local\\Trackvite.Windows.Alpha", out ownsMutex);
            if (!ownsMutex) { MessageBox.Show("Trackvite is already running. Open it from the system tray.", "Trackvite"); Shutdown(); return; }
        }
        DispatcherUnhandledException += OnUnhandled;
        var window = new MainWindow(new StateStore(Path.Combine(DataFolder, "state.json")), smoke);
        MainWindow = window;
        if (smoke) window.Loaded += async (_, _) => await SmokeChecks.Run(window, DataFolder);
        window.Show();
    }
    private void OnUnhandled(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        // Avoid including executable names, task titles or saved activity in diagnostic logs.
        try { Directory.CreateDirectory(DataFolder); File.WriteAllText(Path.Combine(DataFolder, "crash.txt"), $"Trackvite 0.1.0-alpha.1\n{DateTimeOffset.UtcNow:O}\n{e.Exception.GetType().FullName}\n{e.Exception.StackTrace}"); } catch (IOException) { } catch (UnauthorizedAccessException) { }
        e.Handled = true;
        if (Environment.GetCommandLineArgs().Contains("--smoke-test")) { Shutdown(1); return; }
        MessageBox.Show("Trackvite stopped after an unexpected error. The last saved data is preserved. A diagnostic crash.txt is in the local data folder.", "Trackvite", MessageBoxButton.OK, MessageBoxImage.Error);
        Shutdown(1);
    }
    protected override void OnExit(ExitEventArgs e) { if (ownsMutex) instance?.ReleaseMutex(); instance?.Dispose(); base.OnExit(e); }
}
