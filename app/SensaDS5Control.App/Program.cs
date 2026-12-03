using Avalonia;

namespace SensaDS5Control.App;

internal static class Program
{
    private static Mutex? _singleInstanceMutex;
    private static EventWaitHandle? _showEvent;

    public static event Action? RestoreRequested;

    [STAThread]
    public static void Main(string[] args)
    {
        _singleInstanceMutex = new Mutex(true, @"Local\SensaDS5Control_SingleInstance", out bool createdNew);
        if (!createdNew)
        {
            try
            {
                using var ev = EventWaitHandle.OpenExisting(@"Local\SensaDS5Control_ShowEvent");
                ev.Set();
            }
            catch { }
            return;
        }

        _showEvent = new EventWaitHandle(false, EventResetMode.AutoReset, @"Local\SensaDS5Control_ShowEvent");
        var waitHandle = ThreadPool.RegisterWaitForSingleObject(
            _showEvent,
            (_, _) => RestoreRequested?.Invoke(),
            null,
            Timeout.Infinite,
            executeOnlyOnce: false);

        try
        {
            BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
        }
        finally
        {
            waitHandle.Unregister(null);
            _showEvent?.Dispose();
            _singleInstanceMutex?.ReleaseMutex();
            _singleInstanceMutex?.Dispose();
        }
    }

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .LogToTrace();
}
