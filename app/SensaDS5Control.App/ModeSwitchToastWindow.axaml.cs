using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Threading;

namespace SensaDS5Control.App;

public partial class ModeSwitchToastWindow : Window
{
    private readonly DispatcherTimer _animTimer;
    private long _shownAtMs;
    private bool _allowingClose;

    private static readonly IBrush XboxCircleBrush = new SolidColorBrush(Color.Parse("#107C10"));
    private static readonly IBrush XboxBorderBrush = new SolidColorBrush(Color.Parse("#22C55E"));
    private static readonly IBrush Ds5CircleBrush = new SolidColorBrush(Color.Parse("#2563EB"));
    private static readonly IBrush Ds5BorderBrush = new SolidColorBrush(Color.Parse("#38BDF8"));

    public ModeSwitchToastWindow()
    {
        InitializeComponent();
        _animTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(20) };
        _animTimer.Tick += OnAnimTick;
    }

    public void ShowToast(string title, string subtitle, bool isXboxMode)
    {
        TitleTxt.Text = title;
        SubTxt.Text = subtitle;
        IconCircle.Background = isXboxMode ? XboxCircleBrush : Ds5CircleBrush;
        RootCard.BorderBrush = isXboxMode ? XboxBorderBrush : Ds5BorderBrush;
        XboxGlyph.IsVisible = isXboxMode;
        DualSenseGlyph.IsVisible = !isXboxMode;

        PositionTopRight();
        RootCard.Opacity = 1.0;
        _shownAtMs = Environment.TickCount64;
        if (!IsVisible)
            Show();
        _animTimer.Start();
    }

    private void PositionTopRight()
    {
        try
        {
            var screen = Screens.Primary ?? Screens.All.FirstOrDefault();
            if (screen != null)
            {
                var work = screen.WorkingArea;
                double scale = screen.Scaling > 0 ? screen.Scaling : 1.0;
                int pxW = (int)Math.Round(Width * scale);
                int x = work.Right - pxW - (int)Math.Round(24 * scale);
                int y = work.Y + (int)Math.Round(24 * scale);
                Position = new PixelPoint(x, y);
            }
        }
        catch { }
    }

    private void OnAnimTick(object? sender, EventArgs e)
    {
        long elapsed = Environment.TickCount64 - _shownAtMs;
        if (elapsed < 2000)
        {
            RootCard.Opacity = 1.0;
            return;
        }

        double fade = 1.0 - ((elapsed - 2000) / 420.0);
        if (fade <= 0.0)
        {
            _animTimer.Stop();
            RootCard.Opacity = 0.0;
            Hide();
            return;
        }
        RootCard.Opacity = fade;
    }

    public void ForceClose()
    {
        _allowingClose = true;
        _animTimer.Stop();
        Close();
    }

    protected override void OnClosing(WindowClosingEventArgs e)
    {
        if (!_allowingClose)
        {
            e.Cancel = true;
            _animTimer.Stop();
            Hide();
            return;
        }
        base.OnClosing(e);
    }
}
