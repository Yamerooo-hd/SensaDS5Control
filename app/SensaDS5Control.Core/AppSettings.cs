using System.Text.Json;

namespace SensaDS5Control.Core;

public sealed class AppSettings
{
    public string ThemeId { get; set; } = "midnight";

    public bool LedOverride { get; set; }
    public byte LedR { get; set; } = 0;
    public byte LedG { get; set; } = 160;
    public byte LedB { get; set; } = 255;

    public byte MicLedMode { get; set; } = 0; // 0=Off, 1=Solid, 2=Pulse
    public bool SyncControllerMicButton { get; set; } = true;

    public int HapticGainPct { get; set; } = 150;

    public int ImpulseTriggerMode { get; set; } = 1; // 0=Off, 1=Always, 2=WhenPulled
    public int ImpulseTriggerStrengthPct { get; set; } = 85;
    public int StickDeadzonePct { get; set; } = 4;
    public int UsbPollRateHz { get; set; } = 1000;
    public int SpeakerVolumePct { get; set; } = 100;
    public int SpeakerGain { get; set; } = 6;

    public bool MinimizeToTray { get; set; } = true;
    public bool StartWithWindows { get; set; } = false;
    public bool DeveloperMode { get; set; } = false;

    public TriggerPresetKind LeftTriggerKind { get; set; } = TriggerPresetKind.AutoGame;
    public byte LeftStart { get; set; } = 40;
    public byte LeftEnd { get; set; } = 180;
    public byte LeftForce { get; set; } = 200;
    public byte LeftFreq { get; set; } = 20;

    public TriggerPresetKind RightTriggerKind { get; set; } = TriggerPresetKind.AutoGame;
    public byte RightStart { get; set; } = 60;
    public byte RightEnd { get; set; } = 170;
    public byte RightForce { get; set; } = 220;
    public byte RightFreq { get; set; } = 25;

    public bool TouchpadMouse { get; set; }
    public double TouchpadSens { get; set; } = 1.2;
    public bool GyroMouse { get; set; }
    public bool GyroOnlyOnL2 { get; set; } = true;
    public double GyroSens { get; set; } = 0.035;

    public string GitHubToken { get; set; } = "";

    private static string FilePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "SensaDS5Control", "settings.json");

    public static AppSettings Load()
    {
        try
        {
            if (File.Exists(FilePath))
            {
                var s = JsonSerializer.Deserialize<AppSettings>(File.ReadAllText(FilePath)) ?? new();
                s.HapticGainPct = Math.Clamp(s.HapticGainPct, 25, 255);
                s.ImpulseTriggerMode = Math.Clamp(s.ImpulseTriggerMode, 0, 2);
                s.ImpulseTriggerStrengthPct = Math.Clamp(s.ImpulseTriggerStrengthPct, 0, 100);
                s.StickDeadzonePct = Math.Clamp(s.StickDeadzonePct, 0, 25);
                if (s.UsbPollRateHz is not (250 or 500 or 1000)) s.UsbPollRateHz = 1000;
                s.SpeakerVolumePct = Math.Clamp(s.SpeakerVolumePct, 0, 100);
                s.SpeakerGain = Math.Clamp(s.SpeakerGain, 1, 7);
                s.StickCurve = Math.Clamp(s.StickCurve, 0, 2);
                s.StickOuterDzPct = Math.Clamp(s.StickOuterDzPct, 0, 15);
                s.StickAntiDzPct = Math.Clamp(s.StickAntiDzPct, 0, 20);
                s.TouchpadSens = Math.Clamp(s.TouchpadSens, 0.3, 3.5);
                s.GyroSens = Math.Clamp(s.GyroSens, 0.01, 0.15);
                s.MicLedMode = (byte)Math.Clamp((int)s.MicLedMode, 0, 2);
                if (string.IsNullOrWhiteSpace(s.ThemeId)) s.ThemeId = "midnight";
                return s;
            }
        }
        catch { }
        return new();
    }

    public int IdleSleepMin { get; set; } = 10;
    public int StickCurve { get; set; }
    public int StickOuterDzPct { get; set; }
    public int StickAntiDzPct { get; set; }
    public bool TouchpadTapToClick { get; set; }
    public bool GyroInvertY { get; set; }
    public int GyroActivationMode { get; set; }
    public bool AutoSwitchProfiles { get; set; }
    public string ActiveProfileName { get; set; } = "Default";
    public List<ControllerProfile> Profiles { get; set; } = [];

    public void Save()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
            File.WriteAllText(FilePath, JsonSerializer.Serialize(this, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch { }
    }
}
