// Blackout: a tray app that blacks out every monitor and keeps the PC awake while it does.
// Written in C# 5 so it builds with the csc.exe that ships with every copy of Windows (see build.cmd).
// Copyright (c) 2026 TheScootyBooty. MIT License, see LICENSE.
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using Microsoft.Win32;

// Shown in the exe's Properties > Details. Keep the version in step with CHANGELOG.md.
[assembly: AssemblyTitle("Blackout")]
[assembly: AssemblyProduct("Blackout")]
[assembly: AssemblyDescription("Blacks out every monitor and keeps the PC awake.")]
[assembly: AssemblyCopyright("Copyright (c) 2026 TheScootyBooty. MIT License.")]
[assembly: AssemblyVersion("0.1.0.0")]
[assembly: AssemblyFileVersion("0.1.0.0")]
[assembly: AssemblyInformationalVersion("0.1.0")]

static class Program
{
    [STAThread]
    static void Main()
    {
        bool isNew;
        using (var mutex = new Mutex(true, "Local\\BlackoutTrayApp", out isNew))
        {
            if (!isNew)
            {
                MessageBox.Show("Blackout is already running. Look for it in the system tray.", "Blackout");
                return;
            }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new TrayContext());
        }
    }
}

static class Native
{
    public const uint ES_CONTINUOUS = 0x80000000;
    public const uint ES_SYSTEM_REQUIRED = 0x00000001;
    public const uint ES_DISPLAY_REQUIRED = 0x00000002;
    public const uint ES_AWAYMODE_REQUIRED = 0x00000040;

    public const int WM_HOTKEY = 0x0312;
    public const uint MOD_ALT = 0x1;
    public const uint MOD_CONTROL = 0x2;
    public const uint MOD_NOREPEAT = 0x4000;

    [DllImport("kernel32.dll")]
    public static extern uint SetThreadExecutionState(uint esFlags);

    [DllImport("user32.dll", SetLastError = true)]
    public static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);

    [DllImport("user32.dll")]
    public static extern bool UnregisterHotKey(IntPtr hWnd, int id);

    [DllImport("user32.dll")]
    public static extern bool DestroyIcon(IntPtr handle);
}

// Invisible window that receives the global hotkey (Ctrl+Alt+B).
class HotkeyWindow : NativeWindow, IDisposable
{
    const int HotkeyId = 0xB1AC;
    public event EventHandler Pressed;
    public bool Registered { get; private set; }

    public HotkeyWindow()
    {
        CreateHandle(new CreateParams());
        Registered = Native.RegisterHotKey(Handle, HotkeyId,
            Native.MOD_CONTROL | Native.MOD_ALT | Native.MOD_NOREPEAT, (uint)Keys.B);
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == Native.WM_HOTKEY && m.WParam.ToInt32() == HotkeyId && Pressed != null)
            Pressed(this, EventArgs.Empty);
        base.WndProc(ref m);
    }

    public void Dispose()
    {
        if (Registered) Native.UnregisterHotKey(Handle, HotkeyId);
        DestroyHandle();
    }
}

// One borderless black window covering a single monitor.
class OverlayForm : Form
{
    public event EventHandler DismissRequested;
    bool cursorHidden;

    public OverlayForm(Screen screen)
    {
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.Manual;
        Bounds = screen.Bounds;
        BackColor = Color.Black;
        ShowInTaskbar = false;
        TopMost = true;
        KeyPreview = true;
        Text = "Blackout";
    }

    protected override CreateParams CreateParams
    {
        get
        {
            var cp = base.CreateParams;
            cp.ExStyle |= 0x80; // WS_EX_TOOLWINDOW: keep it out of Alt+Tab
            return cp;
        }
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Escape && DismissRequested != null)
            DismissRequested(this, EventArgs.Empty);
        base.OnKeyDown(e);
    }

    protected override void OnDoubleClick(EventArgs e)
    {
        if (DismissRequested != null) DismissRequested(this, EventArgs.Empty);
        base.OnDoubleClick(e);
    }

    // Hide the mouse pointer while it is over the black screen.
    protected override void OnMouseEnter(EventArgs e)
    {
        if (!cursorHidden) { Cursor.Hide(); cursorHidden = true; }
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        if (cursorHidden) { Cursor.Show(); cursorHidden = false; }
        base.OnMouseLeave(e);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        if (cursorHidden) { Cursor.Show(); cursorHidden = false; }
        base.OnFormClosed(e);
    }
}

class TrayContext : ApplicationContext
{
    const string RunKey = @"Software\Microsoft\Windows\CurrentVersion\Run";
    const string RunValue = "Blackout";

    readonly NotifyIcon tray;
    readonly ToolStripMenuItem blackoutItem;
    readonly ToolStripMenuItem awakeItem;
    readonly ToolStripMenuItem startupItem;
    readonly Icon iconOff;
    readonly Icon iconOn;
    readonly Icon iconAwake;
    readonly HotkeyWindow hotkey;
    readonly System.Windows.Forms.Timer awakeTimer;
    readonly List<OverlayForm> overlays = new List<OverlayForm>();

    bool blackedOut;
    bool keepAwakeOnly;

    public TrayContext()
    {
        iconOff = MakeIcon(Color.FromArgb(120, 120, 120), false);
        iconOn = MakeIcon(Color.FromArgb(40, 200, 90), false);
        iconAwake = MakeIcon(Color.FromArgb(240, 180, 40), true);

        blackoutItem = new ToolStripMenuItem("Black out screens", null, delegate { ToggleBlackout(); });
        blackoutItem.Font = new Font(blackoutItem.Font, FontStyle.Bold);
        blackoutItem.ShortcutKeyDisplayString = "Ctrl+Alt+B";
        awakeItem = new ToolStripMenuItem("Keep awake (screens stay visible)", null, delegate { ToggleKeepAwakeOnly(); });
        startupItem = new ToolStripMenuItem("Start with Windows", null, delegate { ToggleStartup(); });
        EnableStartupOnFirstRun();
        startupItem.Checked = IsStartupEnabled();

        var menu = new ContextMenuStrip();
        menu.Items.Add(blackoutItem);
        menu.Items.Add(awakeItem);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(startupItem);
        menu.Items.Add(new ToolStripSeparator());
        menu.Items.Add(new ToolStripMenuItem("Exit", null, delegate { ExitThread(); }));

        tray = new NotifyIcon();
        tray.ContextMenuStrip = menu;
        tray.Visible = true;
        tray.MouseClick += delegate(object s, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left) ToggleBlackout();
        };

        hotkey = new HotkeyWindow();
        hotkey.Pressed += delegate { ToggleBlackout(); };

        // Re-assert the keep-awake request every 30s in case anything else cleared it.
        awakeTimer = new System.Windows.Forms.Timer();
        awakeTimer.Interval = 30000;
        awakeTimer.Tick += delegate { ApplyPowerState(); };

        SystemEvents.DisplaySettingsChanged += OnDisplaySettingsChanged;

        UpdateUi();
        if (!hotkey.Registered)
            tray.ShowBalloonTip(4000, "Blackout",
                "Ctrl+Alt+B is already used by another app, so the hotkey is off. Click the tray icon instead.",
                ToolTipIcon.Warning);
    }

    void ToggleBlackout()
    {
        if (blackedOut) HideOverlays(); else ShowOverlays();
        blackedOut = !blackedOut;
        ApplyPowerState();
        UpdateUi();
    }

    void ToggleKeepAwakeOnly()
    {
        keepAwakeOnly = !keepAwakeOnly;
        ApplyPowerState();
        UpdateUi();
    }

    void ShowOverlays()
    {
        foreach (var screen in Screen.AllScreens)
        {
            var f = new OverlayForm(screen);
            f.DismissRequested += delegate { if (blackedOut) ToggleBlackout(); };
            overlays.Add(f);
            f.Show();
        }
        if (overlays.Count > 0) overlays[0].Activate();
    }

    void HideOverlays()
    {
        foreach (var f in overlays) f.Close();
        overlays.Clear();
    }

    void OnDisplaySettingsChanged(object sender, EventArgs e)
    {
        // A monitor was added, removed or resized: rebuild the overlays to match.
        if (!blackedOut) return;
        HideOverlays();
        ShowOverlays();
    }

    void ApplyPowerState()
    {
        if (blackedOut || keepAwakeOnly)
        {
            // Keep the system from idle-sleeping and the displays from idle-turning off.
            Native.SetThreadExecutionState(Native.ES_CONTINUOUS | Native.ES_SYSTEM_REQUIRED | Native.ES_DISPLAY_REQUIRED);
            awakeTimer.Start();
        }
        else
        {
            Native.SetThreadExecutionState(Native.ES_CONTINUOUS);
            awakeTimer.Stop();
        }
    }

    void UpdateUi()
    {
        blackoutItem.Checked = blackedOut;
        awakeItem.Checked = keepAwakeOnly;
        if (blackedOut)
        {
            tray.Icon = iconOn;
            tray.Text = "Blackout: ON, PC kept awake (click or Esc to turn off)";
        }
        else if (keepAwakeOnly)
        {
            tray.Icon = iconAwake;
            tray.Text = "Blackout: off, PC kept awake";
        }
        else
        {
            tray.Icon = iconOff;
            tray.Text = "Blackout: off (click to black out)";
        }
    }

    static bool IsStartupEnabled()
    {
        using (var key = Registry.CurrentUser.OpenSubKey(RunKey))
            return key != null && key.GetValue(RunValue) != null;
    }

    // Turn on "Start with Windows" the first time the app runs, but respect it if the user later turns it off.
    static void EnableStartupOnFirstRun()
    {
        using (var settings = Registry.CurrentUser.CreateSubKey(@"Software\Blackout"))
        {
            if (settings.GetValue("StartupInitialized") != null) return;
            using (var key = Registry.CurrentUser.CreateSubKey(RunKey))
                key.SetValue(RunValue, "\"" + Application.ExecutablePath + "\"");
            settings.SetValue("StartupInitialized", 1);
        }
    }

    void ToggleStartup()
    {
        using (var key = Registry.CurrentUser.CreateSubKey(RunKey))
        {
            if (IsStartupEnabled()) key.DeleteValue(RunValue, false);
            else key.SetValue(RunValue, "\"" + Application.ExecutablePath + "\"");
        }
        startupItem.Checked = IsStartupEnabled();
    }

    // Draws a small monitor glyph so the app needs no .ico file.
    static Icon MakeIcon(Color light, bool hollow)
    {
        using (var bmp = new Bitmap(32, 32))
        {
            using (var g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                using (var frame = new SolidBrush(Color.FromArgb(230, 230, 230)))
                using (var black = new SolidBrush(Color.Black))
                using (var dot = new SolidBrush(light))
                {
                    g.FillRectangle(frame, 2, 4, 28, 19);
                    g.FillRectangle(black, 4, 6, 24, 15);
                    g.FillRectangle(frame, 13, 23, 6, 3);
                    g.FillRectangle(frame, 8, 26, 16, 3);
                    if (hollow)
                        using (var pen = new Pen(light, 2)) g.DrawEllipse(pen, 11, 8, 10, 10);
                    else
                        g.FillEllipse(dot, 11, 8, 10, 10);
                }
            }
            IntPtr h = bmp.GetHicon();
            var icon = (Icon)Icon.FromHandle(h).Clone();
            Native.DestroyIcon(h);
            return icon;
        }
    }

    protected override void ExitThreadCore()
    {
        SystemEvents.DisplaySettingsChanged -= OnDisplaySettingsChanged;
        HideOverlays();
        blackedOut = false;
        keepAwakeOnly = false;
        ApplyPowerState();
        hotkey.Dispose();
        tray.Visible = false;
        tray.Dispose();
        base.ExitThreadCore();
    }
}
