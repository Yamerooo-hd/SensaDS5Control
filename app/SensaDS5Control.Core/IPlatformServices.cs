namespace SensaDS5Control.Core;

public enum PicoHardwareState
{
    NotConnected,
    BootselDriveReady,
    GenericPicoCom,
    SensaBridgeActive
}

public sealed record PicoHardwareProbe(
    PicoHardwareState State,
    string? ComPort,
    string? BootselDrivePath);

public sealed record DirectControllerProbe(
    string DevicePath,
    string DisplayName,
    bool IsBluetooth,
    ushort VendorId,
    ushort ProductId,
    int InputReportLength,
    int OutputReportLength);

public interface IDirectDualSenseTransport : IDisposable
{
    bool IsOpen { get; }
    bool IsBluetooth { get; }
    string DeviceName { get; }
    int InputReportLength { get; }
    int OutputReportLength { get; }
    Task<int> ReadInputAsync(byte[] buffer, CancellationToken ct);
    bool WriteOutputReport(byte[] report);
    bool GetFeatureReport(byte[] report);
}

public interface IPlatformServices
{
    IReadOnlyList<string> DiscoverPicoComPorts();
    PicoHardwareProbe ProbePicoHardware();
    IReadOnlyList<DirectControllerProbe> ProbeDirectControllers();
    IDirectDualSenseTransport? OpenDirectDualSense(DirectControllerProbe probe);
    Task<bool> TryEnterBootsel1200BaudAsync(string comPort, CancellationToken ct);
    void MoveMouseRelative(int dx, int dy);
    void MouseLeftClick(bool down);
    void MouseRightClick(bool down);
    void MouseScroll(int delta);
    bool GetSystemMicMuted();
    void SetSystemMicMuted(bool muted);
    bool GetStartWithWindows();
    void SetStartWithWindows(bool enabled, bool startMinimized = true);
    string? GetForegroundProcessName();
    void OpenSoundSettings();
    void OpenBluetoothSettings();
    Task<string> FlashUf2ToPicoAsync(byte[] uf2Bytes, string uf2FileName, Action? sendBootselCommand, IProgress<string>? status, CancellationToken ct);
}
