using System;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using System.Security.Permissions;
using System.Diagnostics;
using System.ComponentModel;
using System.Net;
using Microsoft.Web.WebView2.Core;
using Microsoft.Web.WebView2.WinForms;
using System.Text;
[assembly: AssemblyTitle("rb- FlipClock V01")]
[assembly: AssemblyProduct("rb- FlipClock V01")]
[assembly: AssemblyCopyright("© 2026 RECEP BOYDAK")]


namespace FlipClockScreensaver
{
    [PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
    [ComVisible(true)]
    public class ScriptInterface
    {
        private Form parentForm;

        public ScriptInterface(Form form)
        {
            parentForm = form;
        }

        public void ExitScreensaver()
        {
            if (parentForm != null && parentForm.InvokeRequired)
            {
                parentForm.Invoke(new Action(() => Application.Exit()));
            }
            else
            {
                Application.Exit();
            }
        }
    }

    // Helper class to provide embedded resources
    public static class EmbeddedResources
    {
        public static string GetHtmlContent()
        {
            try
            {
                // First try to load from file (if it exists for backward compatibility)
                string exePath = Assembly.GetExecutingAssembly().Location;
                string exeDir = Path.GetDirectoryName(exePath);
                string htmlPath = Path.Combine(exeDir, "rb-FlipClock.html");
                if (File.Exists(htmlPath))
                    return File.ReadAllText(htmlPath);
                
                htmlPath = Path.Combine(exeDir, "js", "rb-FlipClock.html");
                if (File.Exists(htmlPath))
                    return File.ReadAllText(htmlPath);
            }
            catch { }
            
            // Fallback: minimal embedded version (should not reach here if deployment is correct)
            return @"<!DOCTYPE html><html><head><meta charset='UTF-8'><title>Clock</title><style>body{margin:0;background:#000;color:#fff;display:flex;justify-content:center;align-items:center;height:100vh;font-family:Arial;font-size:120px;}</style></head><body><div id='t'>00:00</div><script>setInterval(function(){var d=new Date(),h=d.getHours()%12||12,m=d.getMinutes();document.getElementById('t').textContent=(h<10?'0'+h:h)+':'+(m<10?'0'+m:m);},1000);</script></body></html>";
        }

        public static string GetRainSoundPath()
        {
            try
            {
                string exePath = Assembly.GetExecutingAssembly().Location;
                string exeDir = Path.GetDirectoryName(exePath);
                string soundPath = Path.Combine(exeDir, "rb-FlipClock-rain.mp3");
                if (!File.Exists(soundPath))
                    soundPath = Path.Combine(exeDir, "js", "rb-FlipClock-rain.mp3");
                
                if (File.Exists(soundPath))
                    return soundPath;
            }
            catch { }
            
            return null;
        }
    }

    public class ScreensaverSettings
    {
        private const string RegPath = @"Software\FlipClockScreensaver";

        public bool RainEnabled { get; set; }
        public bool RainEffectEnabled { get; set; }
        public bool EffectEnabled { get; set; }
        public bool Use24HourFormat { get; set; }
        public bool SnowEffectEnabled { get; set; }
        public bool SnowMusicEnabled { get; set; }
        public int SnowVolume { get; set; }
        public bool ColonBlinkEnabled { get; set; }
        public int RainVolume { get; set; }
        public int RainDensity { get; set; }
        public bool RainBackgroundEnabled { get; set; }
        public int RainScene { get; set; }
        public int RainShineStrength { get; set; }
        public int RainShadowStrength { get; set; }
        public int RainRefractionStrength { get; set; }
        public bool ClockInFrontOfRain { get; set; }
        public string EffectName { get; set; }
        public int BackgroundBrightness { get; set; }
        public int ClockSize { get; set; }

        public static ScreensaverSettings Defaults()
        {
            return new ScreensaverSettings
            {
                RainEnabled = true,
                RainEffectEnabled = true,
                EffectEnabled = true,
                Use24HourFormat = false,
                SnowEffectEnabled = true,
                SnowMusicEnabled = true,
                SnowVolume = 30,
                ColonBlinkEnabled = true,
                RainVolume = 30,
                RainDensity = 70,
                RainBackgroundEnabled = true,
                RainScene = 0,
                RainShineStrength = 0,
                RainShadowStrength = 0,
                RainRefractionStrength = 100,
                ClockInFrontOfRain = true,
                EffectName = "rain",
                BackgroundBrightness = 100,
                ClockSize = 100
            };
        }

        public static ScreensaverSettings Load()
        {
            var settings = Defaults();

            try
            {
                using (var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(RegPath))
                {
                    if (key != null)
                    {
                        object enabled = key.GetValue("RainEnabled");
                        object effectEnabled = key.GetValue("RainEffectEnabled");
                        object unifiedEffectEnabled = key.GetValue("EffectEnabled");
                        object use24HourFormat = key.GetValue("Use24HourFormat");
                        object snowEffectEnabled = key.GetValue("SnowEffectEnabled");
                        object snowMusicEnabled = key.GetValue("SnowMusicEnabled");
                        object snowVolume = key.GetValue("SnowVolume");
                        object colonBlinkEnabled = key.GetValue("ColonBlinkEnabled");
                        object volume = key.GetValue("RainVolume");
                        object rainDensity = key.GetValue("RainDensity");
                        object rainBackground = key.GetValue("RainBackgroundEnabled");
                        object rainScene = key.GetValue("RainScene");
                        object rainShine = key.GetValue("RainShineStrength");
                        object rainShadow = key.GetValue("RainShadowStrength");
                        object oldRainShadow = key.GetValue("RainShadowEnabled");
                        object rainRefraction = key.GetValue("RainRefractionStrength");
                        object clockInFront = key.GetValue("ClockInFrontOfRain");
                        object effectName = key.GetValue("EffectName");
                        object brightness = key.GetValue("BackgroundBrightness");
                        object clockSize = key.GetValue("ClockSize");
                        if (enabled != null)
                        {
                            settings.RainEnabled = enabled.ToString() == "1";
                        }
                        if (effectEnabled != null)
                        {
                            settings.RainEffectEnabled = effectEnabled.ToString() == "1";
                        }
                        if (use24HourFormat != null)
                        {
                            settings.Use24HourFormat = use24HourFormat.ToString() == "1";
                        }
                        if (snowEffectEnabled != null)
                            settings.SnowEffectEnabled = snowEffectEnabled.ToString() == "1";
                        if (snowMusicEnabled != null)
                            settings.SnowMusicEnabled = snowMusicEnabled.ToString() == "1";
                        int savedSnowVolume;
                        if (snowVolume != null && int.TryParse(snowVolume.ToString(), out savedSnowVolume))
                            settings.SnowVolume = Math.Max(0, Math.Min(100, savedSnowVolume));
                        if (colonBlinkEnabled != null)
                            settings.ColonBlinkEnabled = colonBlinkEnabled.ToString() == "1";
                        if (volume != null)
                        {
                            int v;
                            if (int.TryParse(volume.ToString(), out v))
                            {
                                settings.RainVolume = Math.Max(0, Math.Min(100, v));
                            }
                        }
                        if (effectName != null)
                        {
                            var name = effectName.ToString().Trim();
                            settings.EffectName = name == "snow" ? "snow" : "rain";
                        }
                        int savedBrightness;
                        if (brightness != null && int.TryParse(brightness.ToString(), out savedBrightness))
                            settings.BackgroundBrightness = Math.Max(0, Math.Min(100, savedBrightness));
                        int savedClockSize;
                        if (clockSize != null && int.TryParse(clockSize.ToString(), out savedClockSize))
                            settings.ClockSize = Math.Max(50, Math.Min(120, savedClockSize));
                        int savedRainDensity;
                        if (rainDensity != null && int.TryParse(rainDensity.ToString(), out savedRainDensity))
                            settings.RainDensity = Math.Max(25, Math.Min(200, savedRainDensity));
                        if (rainBackground != null)
                            settings.RainBackgroundEnabled = rainBackground.ToString() == "1";
                        int savedRainScene;
                        if (rainScene != null && int.TryParse(rainScene.ToString(), out savedRainScene))
                            settings.RainScene = Math.Max(0, Math.Min(7, savedRainScene));
                        int savedShine;
                        if (rainShine != null && int.TryParse(rainShine.ToString(), out savedShine))
                            settings.RainShineStrength = Math.Max(0, Math.Min(100, savedShine));
                        int savedShadow;
                        if (rainShadow != null && int.TryParse(rainShadow.ToString(), out savedShadow))
                            settings.RainShadowStrength = Math.Max(0, Math.Min(40, savedShadow));
                        else if (oldRainShadow != null)
                            settings.RainShadowStrength = oldRainShadow.ToString() == "1" ? 20 : 0;
                        int savedRefraction;
                        if (rainRefraction != null && int.TryParse(rainRefraction.ToString(), out savedRefraction))
                            settings.RainRefractionStrength = Math.Max(50, Math.Min(200, savedRefraction));
                        if (clockInFront != null)
                            settings.ClockInFrontOfRain = clockInFront.ToString() == "1";
                        settings.EffectEnabled = unifiedEffectEnabled != null
                            ? unifiedEffectEnabled.ToString() == "1"
                            : (settings.RainEffectEnabled || settings.SnowEffectEnabled);
                    }
                }
            }
            catch { }

            settings.RainEffectEnabled = settings.EffectEnabled;
            settings.SnowEffectEnabled = settings.EffectEnabled;
            settings.RainBackgroundEnabled = true;
            settings.ClockInFrontOfRain = true;

            return settings;
        }

        public void Save()
        {
            try
            {
                using (var key = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(RegPath))
                {
                    if (key == null) return;
                    key.SetValue("RainEnabled", RainEnabled ? "1" : "0");
                    key.SetValue("RainEffectEnabled", EffectEnabled ? "1" : "0");
                    key.SetValue("EffectEnabled", EffectEnabled ? "1" : "0");
                    key.SetValue("Use24HourFormat", Use24HourFormat ? "1" : "0");
                    key.SetValue("SnowEffectEnabled", EffectEnabled ? "1" : "0");
                    key.SetValue("SnowMusicEnabled", SnowMusicEnabled ? "1" : "0");
                    key.SetValue("SnowVolume", Math.Max(0, Math.Min(100, SnowVolume)).ToString());
                    key.SetValue("ColonBlinkEnabled", ColonBlinkEnabled ? "1" : "0");
                    key.SetValue("RainVolume", Math.Max(0, Math.Min(100, RainVolume)).ToString());
                    key.SetValue("RainDensity", Math.Max(25, Math.Min(200, RainDensity)).ToString());
                    key.SetValue("RainBackgroundEnabled", RainBackgroundEnabled ? "1" : "0");
                    key.SetValue("RainScene", Math.Max(0, Math.Min(7, RainScene)).ToString());
                    key.SetValue("RainShineStrength", Math.Max(0, Math.Min(100, RainShineStrength)).ToString());
                    key.SetValue("RainShadowStrength", Math.Max(0, Math.Min(40, RainShadowStrength)).ToString());
                    key.SetValue("RainRefractionStrength", Math.Max(50, Math.Min(200, RainRefractionStrength)).ToString());
                    key.SetValue("ClockInFrontOfRain", ClockInFrontOfRain ? "1" : "0");
                    key.SetValue("EffectName", string.IsNullOrEmpty(EffectName) ? "rain" : EffectName);
                    key.SetValue("BackgroundBrightness", Math.Max(0, Math.Min(100, BackgroundBrightness)).ToString());
                    key.SetValue("ClockSize", Math.Max(50, Math.Min(120, ClockSize)).ToString());
                }
            }
            catch { }
        }
    }

    public class SettingsForm : Form
    {
        private CheckBox rainEnabledCheck;
        private CheckBox effectEnabledCheck;
        private CheckBox snowMusicCheck;
        private CheckBox blinkCheck;
        private ComboBox effectSelect;
        private TrackBar volumeBar;
        private Label volumeLabel;
        private Label volumeTitle;
        private TrackBar snowVolumeBar;
        private Label snowVolumeLabel;
        private Label snowVolumeTitle;
        private Button rainPreviewButton;
        private Button snowPreviewButton;
        private string activePreviewEffect;
        private ComboBox hourFormatSelect;
        private Label hourFormatLabel;
        private Label clockIcon;
        private Label effectIcon;
        private Label creatorLabel;
        private GroupBox soundGroup;
        private GroupBox effectGroup;
        private GroupBox clockGroup;
        private GroupBox snowSoundGroup;
        private Button okButton;
        private Button cancelButton;
        private Button resetButton;
        private WebView2 previewBrowser;
        private Button photoButton;
        private byte[] pendingPhoto;
        internal static readonly string PhotoPath = Path.Combine(Environment.GetFolderPath(
            Environment.SpecialFolder.LocalApplicationData), "FlipClock", "background.jpg");

        internal static string PhotoScript(byte[] photo)
        {
            if (photo == null && File.Exists(PhotoPath)) photo = File.ReadAllBytes(PhotoPath);
            return photo == null ? "void 0" : "window.setCustomRainPhoto('data:image/jpeg;base64," +
                Convert.ToBase64String(photo) + "')";
        }

        private void ChoosePhoto()
        {
            using (var picker = new OpenFileDialog { Filter = "Images|*.jpg;*.jpeg;*.png;*.bmp" })
            {
                if (picker.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    using (var source = Image.FromFile(picker.FileName))
                    {
                        double scale = Math.Min(1, 1920.0 / Math.Max(source.Width, source.Height));
                        using (var bitmap = new Bitmap(source, Math.Max(1,(int)(source.Width*scale)),
                            Math.Max(1,(int)(source.Height*scale))))
                        using (var stream = new MemoryStream())
                        {
                            bitmap.Save(stream, System.Drawing.Imaging.ImageFormat.Jpeg);
                            pendingPhoto = stream.ToArray();
                        }
                    }
                    rainSceneSelect.SelectedIndex = 3;
                    RefreshPreview();
                }
                catch (Exception ex) { MessageBox.Show(this, ex.Message, "Could not open image"); }
            }
        }

        private async void PreviewScript(string name, params int[] values)
        {
            try {
                if (previewBrowser.CoreWebView2 != null)
                    await previewBrowser.ExecuteScriptAsync("window." + name + "(" + string.Join(",", values) + ")");
            } catch (ObjectDisposedException) { }
              catch (InvalidOperationException) { }
              catch (COMException) { }
        }
        private Panel previewLoadingCover;
        private TrackBar brightnessBar;
        private Label brightnessValue;
        private TrackBar clockSizeBar;
        private Label clockSizeValue;
        private TrackBar rainDensityBar;
        private Label rainDensityTitle;
        private Label rainDensityValue;
        private Label rainSceneTitle;
        private ComboBox rainSceneSelect;
        private GroupBox previewGroup;
        private ScreensaverSettings settings;
        private int rainShineStrength;
        private int rainShadowStrength;
        private int rainRefractionStrength;

        [DllImport("winmm.dll", CharSet = CharSet.Unicode)]
        private static extern int mciSendString(string command, StringBuilder response, uint responseLength, IntPtr callback);

        public SettingsForm()
        {
            settings = ScreensaverSettings.Load();
            rainShineStrength = settings.RainShineStrength;
            rainShadowStrength = settings.RainShadowStrength;
            rainRefractionStrength = settings.RainRefractionStrength;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            this.Text = "rb-FlipClock V01 · Settings";
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ClientSize = new Size(750, 440);
            this.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            this.BackColor = Color.FromArgb(245, 247, 251);

            var effectLabel = new Label();
            effectLabel.Text = "Effect type";
            effectLabel.AutoSize = true;
            effectLabel.Location = new Point(52, 68);

            effectSelect = new ComboBox();
            effectSelect.DropDownStyle = ComboBoxStyle.DropDownList;
            effectSelect.Items.Add("Rain");
            effectSelect.Items.Add("Snow");
            effectSelect.SelectedIndex = settings.EffectName == "snow" ? 1 : 0;
            effectSelect.Location = new Point(130, 64);
            effectSelect.Size = new Size(205, 24);
            effectSelect.SelectedIndexChanged += (s, e) => UpdateEffectUi();

            soundGroup = new GroupBox();
            soundGroup.Text = "♫ Rain sound";
            soundGroup.Location = new Point(14, 137);
            soundGroup.Size = new Size(350, 120);

            var soundIcon = new Label();
            soundIcon.Text = "♫";
            soundIcon.Font = new Font("Segoe UI Symbol", 16F);
            soundIcon.Location = new Point(16, 24);
            soundIcon.Size = new Size(30, 30);

            rainEnabledCheck = new CheckBox();
            rainEnabledCheck.Text = "Play rain sound";
            rainEnabledCheck.AutoSize = true;
            rainEnabledCheck.Location = new Point(52, 29);
            rainEnabledCheck.Checked = settings.RainEnabled;
            rainEnabledCheck.CheckedChanged += (s, e) => UpdateSoundUi();

            rainPreviewButton = new Button();
            rainPreviewButton.Text = "▶ Play";
            rainPreviewButton.Location = new Point(258, 25);
            rainPreviewButton.Size = new Size(76, 27);
            rainPreviewButton.Click += (s, e) => TogglePreview("rain", volumeBar.Value);

            volumeTitle = new Label();
            volumeTitle.Text = "Volume";
            volumeTitle.AutoSize = true;
            volumeTitle.Location = new Point(16, 58);

            volumeBar = new TrackBar();
            volumeBar.Minimum = 0;
            volumeBar.Maximum = 100;
            volumeBar.TickFrequency = 10;
            volumeBar.SmallChange = 5;
            volumeBar.LargeChange = 10;
            volumeBar.Value = Math.Max(0, Math.Min(100, settings.RainVolume));
            volumeBar.Location = new Point(12, 74);
            volumeBar.Size = new Size(260, 40);
            volumeBar.ValueChanged += (s, e) => UpdateVolumeLabel();

            volumeLabel = new Label();
            volumeLabel.AutoSize = true;
            volumeLabel.Location = new Point(278, 82);

            soundGroup.Controls.Add(soundIcon);
            soundGroup.Controls.Add(rainEnabledCheck);
            soundGroup.Controls.Add(rainPreviewButton);
            soundGroup.Controls.Add(volumeTitle);
            soundGroup.Controls.Add(volumeBar);
            soundGroup.Controls.Add(volumeLabel);

            effectGroup = new GroupBox();
            effectGroup.Text = "✦ Visual effect";
            effectGroup.Location = new Point(14, 12);
            effectGroup.Size = new Size(350, 112);

            effectIcon = new Label();
            effectIcon.Text = effectSelect.SelectedIndex == 1 ? "❄" : "☂";
            effectIcon.Font = new Font("Segoe UI Symbol", 16F);
            effectIcon.Location = new Point(16, 24);
            effectIcon.Size = new Size(30, 30);

            effectEnabledCheck = new CheckBox();
            effectEnabledCheck.Text = "Enable effect";
            effectEnabledCheck.AutoSize = true;
            effectEnabledCheck.Location = new Point(52, 29);
            effectEnabledCheck.Checked = settings.EffectEnabled;
            effectEnabledCheck.CheckedChanged += (s, e) => UpdateEffectUi();

            effectGroup.Controls.Add(effectIcon);
            effectGroup.Controls.Add(effectEnabledCheck);
            effectGroup.Controls.Add(effectLabel);
            effectGroup.Controls.Add(effectSelect);

            snowSoundGroup = new GroupBox();
            snowSoundGroup.Text = "♫ Winter music";
            snowSoundGroup.Location = new Point(14, 137);
            snowSoundGroup.Size = new Size(350, 120);

            var musicIcon = new Label();
            musicIcon.Text = "♫";
            musicIcon.Font = new Font("Segoe UI Symbol", 16F);
            musicIcon.Location = new Point(16, 24);
            musicIcon.Size = new Size(30, 30);

            snowMusicCheck = new CheckBox();
            snowMusicCheck.Text = "Play music";
            snowMusicCheck.AutoSize = true;
            snowMusicCheck.Location = new Point(52, 29);
            snowMusicCheck.Checked = settings.SnowMusicEnabled;
            snowMusicCheck.CheckedChanged += (s, e) => UpdateSnowSoundUi();

            snowPreviewButton = new Button();
            snowPreviewButton.Text = "▶ Play";
            snowPreviewButton.Location = new Point(258, 25);
            snowPreviewButton.Size = new Size(76, 27);
            snowPreviewButton.Click += (s, e) => TogglePreview("snow", snowVolumeBar.Value);

            snowVolumeTitle = new Label();
            snowVolumeTitle.Text = "Volume";
            snowVolumeTitle.AutoSize = true;
            snowVolumeTitle.Location = new Point(16, 58);

            snowVolumeBar = new TrackBar();
            snowVolumeBar.Minimum = 0;
            snowVolumeBar.Maximum = 100;
            snowVolumeBar.TickFrequency = 10;
            snowVolumeBar.SmallChange = 5;
            snowVolumeBar.LargeChange = 10;
            snowVolumeBar.Value = Math.Max(0, Math.Min(100, settings.SnowVolume));
            snowVolumeBar.Location = new Point(12, 74);
            snowVolumeBar.Size = new Size(260, 40);
            snowVolumeBar.ValueChanged += (s, e) => UpdateSnowVolumeLabel();

            snowVolumeLabel = new Label();
            snowVolumeLabel.AutoSize = true;
            snowVolumeLabel.Location = new Point(278, 82);
            snowSoundGroup.Controls.Add(musicIcon);
            snowSoundGroup.Controls.Add(snowMusicCheck);
            snowSoundGroup.Controls.Add(snowPreviewButton);
            snowSoundGroup.Controls.Add(snowVolumeTitle);
            snowSoundGroup.Controls.Add(snowVolumeBar);
            snowSoundGroup.Controls.Add(snowVolumeLabel);

            clockGroup = new GroupBox();
            clockGroup.Text = "◷ Clock";
            clockGroup.Location = new Point(14, 275);
            clockGroup.Size = new Size(350, 92);

            clockIcon = new Label();
            clockIcon.Text = "◷";
            clockIcon.Font = new Font("Segoe UI Symbol", 16F);
            clockIcon.Location = new Point(16, 25);
            clockIcon.Size = new Size(30, 30);

            hourFormatLabel = new Label();
            hourFormatLabel.Text = "Time format";
            hourFormatLabel.AutoSize = true;
            hourFormatLabel.Location = new Point(52, 34);

            hourFormatSelect = new ComboBox();
            hourFormatSelect.DropDownStyle = ComboBoxStyle.DropDownList;
            hourFormatSelect.Items.Add("12-hour (AM/PM)");
            hourFormatSelect.Items.Add("24-hour");
            hourFormatSelect.SelectedIndex = settings.Use24HourFormat ? 1 : 0;
            hourFormatSelect.Location = new Point(130, 30);
            hourFormatSelect.Size = new Size(205, 24);
            hourFormatSelect.SelectedIndexChanged += (s, e) => RefreshPreview();

            blinkCheck = new CheckBox();
            blinkCheck.Text = "Blinking colon";
            blinkCheck.AutoSize = true;
            blinkCheck.Location = new Point(52, 62);
            blinkCheck.Checked = settings.ColonBlinkEnabled;
            blinkCheck.CheckedChanged += (s, e) => RefreshPreview();
            clockGroup.Controls.Add(clockIcon);
            clockGroup.Controls.Add(hourFormatLabel);
            clockGroup.Controls.Add(hourFormatSelect);
            clockGroup.Controls.Add(blinkCheck);

            previewGroup = new GroupBox();
            previewGroup.Text = "▣ Live preview";
            previewGroup.Location = new Point(380, 12);
            previewGroup.Size = new Size(356, 365);

            previewBrowser = new WebView2();
            previewBrowser.Location = new Point(12, 26);
            previewBrowser.Size = new Size(332, 190);
            previewBrowser.DefaultBackgroundColor = Color.Black;
            previewBrowser.CreationProperties = new CoreWebView2CreationProperties {
                BrowserExecutableFolder = Program.WebView2BrowserFolder,
                UserDataFolder = Path.Combine(Path.GetDirectoryName(PhotoPath), "WebView2-Settings")
            };
            previewBrowser.NavigationCompleted += async (s,e) => {
                if (!e.IsSuccess || IsDisposed) return;
                try {
                    if (rainSceneSelect.SelectedIndex == 3)
                        await previewBrowser.ExecuteScriptAsync(PhotoScript(pendingPhoto));
                    ApplyPreviewBrightness();
                    ApplyPreviewClockSize();
                    ApplyPreviewRainDensity();
                    ApplyPreviewRainOptions();
                    ApplyPreviewRainDropSettings();
                    previewLoadingCover.Visible = false;
                } catch (Exception ex) { Debug.WriteLine(ex); }
            };
            previewLoadingCover = new Panel();
            previewLoadingCover.Location = previewBrowser.Location;
            previewLoadingCover.Size = previewBrowser.Size;
            previewLoadingCover.BackColor = Color.Black;

            var brightnessTitle = new Label();
            brightnessTitle.Text = "☼ Background dimming";
            brightnessTitle.AutoSize = true;
            brightnessTitle.Location = new Point(12, 223);

            brightnessBar = new TrackBar();
            brightnessBar.Minimum = 0;
            brightnessBar.Maximum = 100;
            brightnessBar.TickFrequency = 10;
            brightnessBar.Value = 100 - settings.BackgroundBrightness;
            brightnessBar.Location = new Point(8, 241);
            brightnessBar.Size = new Size(273, 40);
            brightnessBar.ValueChanged += (s, e) => {
                brightnessValue.Text = "%" + brightnessBar.Value;
                ApplyPreviewBrightness();
            };

            brightnessValue = new Label();
            brightnessValue.AutoSize = true;
            brightnessValue.Location = new Point(290, 249);
            brightnessValue.Text = "%" + brightnessBar.Value;

            var clockSizeTitle = new Label();
            clockSizeTitle.Text = "↔ Saat boyutu";
            clockSizeTitle.AutoSize = true;
            clockSizeTitle.Location = new Point(12, 285);

            clockSizeBar = new TrackBar();
            clockSizeBar.Minimum = 50;
            clockSizeBar.Maximum = 120;
            clockSizeBar.TickFrequency = 10;
            clockSizeBar.Value = settings.ClockSize;
            clockSizeBar.Location = new Point(8, 303);
            clockSizeBar.Size = new Size(273, 40);
            clockSizeBar.ValueChanged += (s, e) => {
                clockSizeValue.Text = "%" + clockSizeBar.Value;
                ApplyPreviewClockSize();
            };

            clockSizeValue = new Label();
            clockSizeValue.AutoSize = true;
            clockSizeValue.Location = new Point(290, 311);
            clockSizeValue.Text = "%" + clockSizeBar.Value;

            rainDensityTitle = new Label();
            rainDensityTitle.Text = "☂ Rain density (100%: demo)";
            rainDensityTitle.AutoSize = true;
            rainDensityTitle.Location = new Point(12, 348);

            rainDensityBar = new TrackBar();
            rainDensityBar.Minimum = 25;
            rainDensityBar.Maximum = 200;
            rainDensityBar.TickFrequency = 25;
            rainDensityBar.Value = settings.RainDensity;
            rainDensityBar.Location = new Point(8, 366);
            rainDensityBar.Size = new Size(273, 40);
            rainDensityBar.ValueChanged += (s, e) => {
                rainDensityValue.Text = "%" + rainDensityBar.Value;
                ApplyPreviewRainDensity();
            };

            rainDensityValue = new Label();
            rainDensityValue.AutoSize = true;
            rainDensityValue.Location = new Point(290, 374);
            rainDensityValue.Text = "%" + rainDensityBar.Value;
            rainSceneTitle = new Label();
            rainSceneTitle.Text = "▧ Background";
            rainSceneTitle.AutoSize = true;
            rainSceneTitle.Location = new Point(12, 445);
            rainSceneSelect = new ComboBox();
            rainSceneSelect.DropDownStyle = ComboBoxStyle.DropDownList;
            rainSceneSelect.Items.AddRange(new object[] { "Istanbul", "City lights", "Mountain lake", "My photo", "Konya", "Paris", "Venice", "Tokyo" });
            rainSceneSelect.SelectedIndex = settings.RainScene;
            rainSceneSelect.Location = new Point(125, 440);
            rainSceneSelect.Size = new Size(151, 26);
            rainSceneSelect.SelectedIndexChanged += (s, e) => RefreshPreview();
            photoButton = new Button { Text = "Load your background", Location = new Point(125, 475), Size = new Size(215, 27) };
            photoButton.Click += (s,e) => ChoosePhoto();
            previewGroup.Controls.Add(photoButton);
            previewGroup.Controls.Add(previewBrowser);
            previewGroup.Controls.Add(previewLoadingCover);
            previewLoadingCover.BringToFront();
            previewGroup.Controls.Add(brightnessTitle);
            previewGroup.Controls.Add(brightnessBar);
            previewGroup.Controls.Add(brightnessValue);
            previewGroup.Controls.Add(clockSizeTitle);
            previewGroup.Controls.Add(clockSizeBar);
            previewGroup.Controls.Add(clockSizeValue);
            previewGroup.Controls.Add(rainDensityTitle);
            previewGroup.Controls.Add(rainDensityBar);
            previewGroup.Controls.Add(rainDensityValue);
            previewGroup.Controls.Add(rainSceneTitle);
            previewGroup.Controls.Add(rainSceneSelect);

            okButton = new Button();
            okButton.Text = "Save";
            okButton.Size = new Size(90, 28);
            okButton.Location = new Point(274, 370);
            okButton.Click += (s, e) => SaveAndClose();

            cancelButton = new Button();
            cancelButton.Text = "Cancel";
            cancelButton.Size = new Size(90, 28);
            cancelButton.Location = new Point(184, 370);
            cancelButton.Click += (s, e) => this.Close();

            resetButton = new Button();
            resetButton.Text = "Defaults";
            resetButton.Size = new Size(105, 28);
            resetButton.Location = new Point(14, 370);
            resetButton.Click += (s, e) => RestoreDefaults();

            creatorLabel = new Label();
            creatorLabel.Text = "Creator - RECEP BOYDAK\nrecepboydak@gmail.com\n© 2026 · Open source\nRain: Lucas Bebber\nCodrops · RainEffect";
            creatorLabel.AutoSize = true;
            creatorLabel.ForeColor = Color.DimGray;
            creatorLabel.Location = new Point(14, 411);

            UpdateVolumeLabel();
            UpdateSnowVolumeLabel();
            UpdateSoundUi();
            UpdateSnowSoundUi();
            UpdateEffectUi();

            this.FormClosed += (s, e) => StopPreview();
            this.Shown += async (s, e) => {
                try {
                    await previewBrowser.EnsureCoreWebView2Async();
                    if (IsDisposed) return;
                    previewBrowser.CoreWebView2.Settings.AreDefaultContextMenusEnabled = false;
                    previewBrowser.CoreWebView2.Settings.AreDevToolsEnabled = false;
                    RefreshPreview();
                } catch (Exception ex) {
                    if (!IsDisposed) {
                        previewLoadingCover.Controls.Add(new Label { Text = "WebView2 preview unavailable: " + ex.Message,
                            ForeColor = Color.White, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter });
                        previewLoadingCover.Visible = true;
                    }
                }
            };

            this.Controls.Add(soundGroup);
            this.Controls.Add(effectGroup);
            this.Controls.Add(snowSoundGroup);
            this.Controls.Add(clockGroup);
            this.Controls.Add(resetButton);
            this.Controls.Add(cancelButton);
            this.Controls.Add(okButton);
            this.Controls.Add(creatorLabel);
            this.Controls.Add(previewGroup);
            BuildSettingsMenu(brightnessTitle, clockSizeTitle);
        }

        private int menuPage;
        private readonly Button[] menuButtons = new Button[3];
        private Panel appearancePage, clockPage;

        private void BuildSettingsMenu(Label brightnessTitle, Label sizeTitle)
        {
            ClientSize = new Size(582, 606);
            BackColor = Color.White;
            Icon = Icon.ExtractAssociatedIcon(Assembly.GetExecutingAssembly().Location);
            var sidebar = new Panel { Bounds = new Rectangle(0, 0, 176, 606),
                BackColor = Color.FromArgb(241, 242, 246) };
            Controls.Add(sidebar);
            sidebar.Controls.Add(new Label { Text = "rb- FlipClock V01", Font = new Font(Font, FontStyle.Bold),
                Bounds = new Rectangle(46, 23, 128, 26) });
            sidebar.Controls.Add(new PictureBox { Image = Icon.ToBitmap(), SizeMode = PictureBoxSizeMode.Zoom, Bounds = new Rectangle(10, 15, 32, 32) });
            string[] names = { "Appearance", "Clock", "Sound" };
            for (int i = 0; i < names.Length; i++)
            {
                int page = i;
                var button = new Button { Text = names[i], TextAlign = ContentAlignment.MiddleLeft,
                    Padding = new Padding(10, 0, 0, 0), FlatStyle = FlatStyle.Flat,
                    Bounds = new Rectangle(10, 66 + i * 41, 156, 34) };
                button.FlatAppearance.BorderSize = 0;
                button.Click += (s,e) => { menuPage = page; UpdateMenuPage(); };
                sidebar.Controls.Add(button);
                menuButtons[i] = button;
            }
            sidebar.Controls.Add(creatorLabel);
            creatorLabel.Location = new Point(10, 490);
            previewGroup.Bounds = new Rectangle(194, 10, 370, 222);
            previewBrowser.SetBounds(12, 23, 346, 191);
            previewLoadingCover.Bounds = previewBrowser.Bounds;

            appearancePage = new Panel { Bounds = new Rectangle(194, 238, 370, 326) };
            clockPage = new Panel { Bounds = appearancePage.Bounds };
            Controls.Add(appearancePage);
            Controls.Add(clockPage);
            appearancePage.Controls.Add(effectGroup);
            effectGroup.Location = Point.Empty;
            foreach (Control item in new Control[] { brightnessTitle, brightnessBar, brightnessValue })
            {
                appearancePage.Controls.Add(item);
                item.Top -= 106;
            }
            foreach (Control item in new Control[] { rainDensityTitle, rainDensityBar, rainDensityValue })
            {
                appearancePage.Controls.Add(item);
                item.Top -= 174;
            }
            foreach (Control item in new Control[] { rainSceneTitle, rainSceneSelect, photoButton })
            {
                appearancePage.Controls.Add(item);
                item.Top -= 209;
            }
            rainSceneTitle.Location = new Point(12, 238);
            rainSceneSelect.SetBounds(120, 232, 220, 26);
            photoButton.SetBounds(120, 269, 220, 28);
            clockPage.Controls.Add(clockGroup);
            clockGroup.Location = Point.Empty;
            foreach (Control item in new Control[] { sizeTitle, clockSizeBar, clockSizeValue })
            {
                clockPage.Controls.Add(item);
                item.Top -= 180;
            }
            soundGroup.Location = snowSoundGroup.Location = appearancePage.Location;
            resetButton.Location = new Point(194, 565);
            cancelButton.Location = new Point(376, 565);
            okButton.Location = new Point(474, 565);
            okButton.FlatStyle = FlatStyle.Flat;
            okButton.FlatAppearance.BorderSize = 0;
            okButton.BackColor = Color.FromArgb(0, 103, 214);
            okButton.ForeColor = Color.White;
            UpdateMenuPage();
        }

        private void UpdateMenuPage()
        {
            if (appearancePage == null) return;
            appearancePage.Visible = menuPage == 0;
            clockPage.Visible = menuPage == 1;
            soundGroup.Visible = menuPage == 2 && effectSelect.SelectedIndex != 1;
            snowSoundGroup.Visible = menuPage == 2 && effectSelect.SelectedIndex == 1;
            for (int i = 0; i < menuButtons.Length; i++)
            {
                menuButtons[i].BackColor = menuPage == i ? Color.FromArgb(217, 229, 249) : Color.FromArgb(241, 242, 246);
                menuButtons[i].ForeColor = menuPage == i ? Color.FromArgb(20, 76, 150) : Color.FromArgb(52, 54, 60);
            }
        }

        private void RefreshPreview()
        {
            if (previewBrowser == null || previewBrowser.CoreWebView2 == null) return;
            string folder = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            string htmlPath = Path.Combine(folder, "rb-FlipClock.html");
            if (!File.Exists(htmlPath)) htmlPath = Path.Combine(folder, "js", "rb-FlipClock.html");
            if (!File.Exists(htmlPath)) return;
            bool snow = effectSelect.SelectedIndex == 1;
            string effect = effectEnabledCheck.Checked ? (snow ? "snow" : "rain") : "none";
            string query = "?preview=1&effect=" + effect
                + (hourFormatSelect.SelectedIndex == 1 ? "&format=24" : "&format=12")
                + (blinkCheck.Checked ? "&blink=1" : "&blink=0")
                + "&brightness=" + (100 - brightnessBar.Value)
                + "&size=" + clockSizeBar.Value
                + "&density=" + rainDensityBar.Value
                + "&rainbg=1"
                + "&scene=" + rainSceneSelect.SelectedIndex
                + "&shine=" + rainShineStrength
                + "&shadow=" + rainShadowStrength
                + "&refract=" + rainRefractionStrength
                + "&clockfront=1";
            previewLoadingCover.Visible = true;
            previewBrowser.CoreWebView2.Navigate(new Uri(htmlPath).AbsoluteUri + query);
        }

        private void ApplyPreviewBrightness()
        {
            try
            {
                if (previewBrowser != null && previewBrowser.CoreWebView2 != null)
                    PreviewScript("setBackgroundBrightness", 100 - brightnessBar.Value);
            }
            catch { }
        }

        private void ApplyPreviewClockSize()
        {
            try
            {
                if (previewBrowser != null && previewBrowser.CoreWebView2 != null)
                    PreviewScript("setClockSize", clockSizeBar.Value);
            }
            catch { }
        }

        private void ApplyPreviewRainDensity()
        {
            try
            {
                if (previewBrowser != null && previewBrowser.CoreWebView2 != null)
                    PreviewScript("setRainDensity", rainDensityBar.Value);
            }
            catch { }
        }

        private void ApplyPreviewRainOptions()
        {
            try
            {
                if (previewBrowser != null && previewBrowser.CoreWebView2 != null)
                {
                    PreviewScript("setRainBackground", 1);
                    PreviewScript("setRainScene", rainSceneSelect.SelectedIndex);
                    PreviewScript("setClockLayer", 1);
                }
            }
            catch { }
        }

        private void ApplyPreviewRainDropSettings()
        {
            try
            {
                if (previewBrowser != null && previewBrowser.CoreWebView2 != null)
                    PreviewScript("setRainDropSettings", rainShineStrength, rainShadowStrength, rainRefractionStrength);
            }
            catch { }
        }

        private void UpdateVolumeLabel()
        {
            volumeLabel.Text = "Level: " + volumeBar.Value.ToString();
            if (activePreviewEffect == "rain")
                mciSendString("setaudio flipclockPreview volume to " + (volumeBar.Value * 10), null, 0, IntPtr.Zero);
        }

        private void UpdateSnowVolumeLabel()
        {
            snowVolumeLabel.Text = "Level: " + snowVolumeBar.Value.ToString();
            if (activePreviewEffect == "snow")
                mciSendString("setaudio flipclockPreview volume to " + (snowVolumeBar.Value * 10), null, 0, IntPtr.Zero);
        }

        private void StopPreview()
        {
            if (activePreviewEffect == null) return;
            mciSendString("stop flipclockPreview", null, 0, IntPtr.Zero);
            mciSendString("close flipclockPreview", null, 0, IntPtr.Zero);
            activePreviewEffect = null;
            rainPreviewButton.Text = "▶ Play";
            snowPreviewButton.Text = "▶ Play";
        }

        private void TogglePreview(string effect, int volume)
        {
            if (activePreviewEffect == effect)
            {
                StopPreview();
                return;
            }

            StopPreview();
            string fileName = effect == "snow" ? "rb-FlipClock-winter.mp3" : "rb-FlipClock-rain.mp3";
            string directory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            string path = Path.Combine(directory, fileName);
            if (!File.Exists(path)) path = Path.Combine(directory, "js", fileName);
            if (!File.Exists(path))
            {
                MessageBox.Show(fileName + " was not found.", "FlipClock", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int result = mciSendString("open \"" + path + "\" type mpegvideo alias flipclockPreview",
                null, 0, IntPtr.Zero);
            if (result == 0)
            {
                mciSendString("setaudio flipclockPreview volume to " + (volume * 10), null, 0, IntPtr.Zero);
                result = mciSendString("play flipclockPreview", null, 0, IntPtr.Zero);
            }
            if (result != 0)
            {
                mciSendString("close flipclockPreview", null, 0, IntPtr.Zero);
                MessageBox.Show("Could not start audio preview.", "FlipClock",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            activePreviewEffect = effect;
            (effect == "snow" ? snowPreviewButton : rainPreviewButton).Text = "■ Stop";
        }

        private void UpdateSoundUi()
        {
            bool enabled = rainEnabledCheck.Checked;
            volumeTitle.Enabled = enabled;
            volumeBar.Enabled = enabled;
            volumeLabel.Enabled = enabled;
            rainPreviewButton.Enabled = enabled;
            if (!enabled && activePreviewEffect == "rain") StopPreview();
        }

        private void UpdateSnowSoundUi()
        {
            bool enabled = snowMusicCheck.Checked;
            snowVolumeTitle.Enabled = enabled;
            snowVolumeBar.Enabled = enabled;
            snowVolumeLabel.Enabled = enabled;
            snowPreviewButton.Enabled = enabled;
            if (!enabled && activePreviewEffect == "snow") StopPreview();
        }

        private void UpdateEffectUi()
        {
            bool snowSelected = effectSelect.SelectedIndex == 1;
            if (activePreviewEffect != null &&
                (activePreviewEffect != (snowSelected ? "snow" : "rain") ||
                !effectEnabledCheck.Checked)) StopPreview();
            effectIcon.Text = snowSelected ? "❄" : "☂";
            soundGroup.Visible = !snowSelected;
            snowSoundGroup.Visible = snowSelected;
            soundGroup.Enabled = effectEnabledCheck.Checked;
            snowSoundGroup.Enabled = effectEnabledCheck.Checked;
            bool showRainDensity = !snowSelected && effectEnabledCheck.Checked;
            rainDensityTitle.Visible = showRainDensity;
            rainDensityBar.Visible = showRainDensity;
            rainDensityValue.Visible = showRainDensity;
            rainSceneTitle.Visible = showRainDensity;
            rainSceneSelect.Visible = showRainDensity; photoButton.Visible = showRainDensity;
            UpdateMenuPage();
            RefreshPreview();
        }

        private void RestoreDefaults()
        {
            var defaults = ScreensaverSettings.Defaults();
            StopPreview();
            rainEnabledCheck.Checked = defaults.RainEnabled;
            effectEnabledCheck.Checked = defaults.EffectEnabled;
            effectSelect.SelectedIndex = defaults.EffectName == "snow" ? 1 : 0;
            snowMusicCheck.Checked = defaults.SnowMusicEnabled;
            volumeBar.Value = defaults.RainVolume;
            snowVolumeBar.Value = defaults.SnowVolume;
            hourFormatSelect.SelectedIndex = defaults.Use24HourFormat ? 1 : 0;
            blinkCheck.Checked = defaults.ColonBlinkEnabled;
            brightnessBar.Value = 100 - defaults.BackgroundBrightness;
            clockSizeBar.Value = defaults.ClockSize;
            rainDensityBar.Value = defaults.RainDensity;
            rainSceneSelect.SelectedIndex = defaults.RainScene;
            rainShineStrength = defaults.RainShineStrength;
            rainShadowStrength = defaults.RainShadowStrength;
            rainRefractionStrength = defaults.RainRefractionStrength;
            ApplyPreviewRainDropSettings();
            RefreshPreview();
        }

        private void SaveAndClose()
        {
            if (rainSceneSelect.SelectedIndex == 3 && pendingPhoto == null && !File.Exists(PhotoPath))
            { ChoosePhoto(); if (pendingPhoto == null) return; }
            if (pendingPhoto != null && rainSceneSelect.SelectedIndex == 3)
            {
                try {
                    Directory.CreateDirectory(Path.GetDirectoryName(PhotoPath));
                    File.WriteAllBytes(PhotoPath, pendingPhoto);
                } catch (IOException ex) { MessageBox.Show(this, ex.Message); return; }
            }
            settings.RainEnabled = rainEnabledCheck.Checked;
            settings.EffectEnabled = effectEnabledCheck.Checked;
            settings.RainEffectEnabled = settings.EffectEnabled;
            settings.SnowEffectEnabled = settings.EffectEnabled;
            settings.SnowMusicEnabled = snowMusicCheck.Checked;
            settings.ColonBlinkEnabled = blinkCheck.Checked;
            settings.Use24HourFormat = hourFormatSelect.SelectedIndex == 1;
            settings.RainVolume = volumeBar.Value;
            settings.RainDensity = rainDensityBar.Value;
            settings.RainBackgroundEnabled = true;
            settings.RainScene = rainSceneSelect.SelectedIndex;
            settings.RainShineStrength = rainShineStrength;
            settings.RainShadowStrength = rainShadowStrength;
            settings.RainRefractionStrength = rainRefractionStrength;
            settings.ClockInFrontOfRain = true;
            settings.SnowVolume = snowVolumeBar.Value;
            settings.EffectName = effectSelect.SelectedIndex == 1 ? "snow" : "rain";
            settings.BackgroundBrightness = 100 - brightnessBar.Value;
            settings.ClockSize = clockSizeBar.Value;
            settings.Save();
            this.Close();
        }
    }

    public class ScreensaverForm : Form
    {
        private WebBrowser webBrowser;
        private Panel loadingCover;
        private Point mouseLocation;
        private bool previewMode = false;
        private ScriptInterface scriptInterface;
        private Process mediaProcess;
        private static bool soundStarted;
        private bool ownsSound;
        private System.Windows.Forms.Timer soundFadeTimer;

        [DllImport("user32.dll")]
        static extern IntPtr SetParent(IntPtr hWndChild, IntPtr hWndNewParent);

        [DllImport("user32.dll")]
        static extern int SetWindowLong(IntPtr hWnd, int nIndex, IntPtr dwNewLong);

        [DllImport("user32.dll", SetLastError = true)]
        static extern int GetWindowLong(IntPtr hWnd, int nIndex);

        [DllImport("user32.dll")]
        static extern bool GetClientRect(IntPtr hWnd, out Rectangle lpRect);

        [DllImport("user32.dll")]
        static extern IntPtr GetWindowDpiAwarenessContext(IntPtr hwnd);

        [DllImport("user32.dll")]
        static extern IntPtr SetThreadDpiAwarenessContext(IntPtr context);

        [DllImport("user32.dll")]
        static extern bool SetWindowPos(IntPtr hwnd, IntPtr after, int x, int y,
            int width, int height, uint flags);

        [DllImport("winmm.dll")]
        private static extern long mciSendString(string lpszCommand, StringBuilder lpszReturnString, uint cchReturn, IntPtr hwndCallback);

        private void StartSoundFade(string alias, int targetVolume)
        {
            if (soundFadeTimer != null) soundFadeTimer.Dispose();
            var elapsed = Stopwatch.StartNew();
            soundFadeTimer = new System.Windows.Forms.Timer { Interval = 50 };
            soundFadeTimer.Tick += (sender, args) =>
            {
                double progress = Math.Min(1.0, elapsed.Elapsed.TotalMilliseconds / 2500.0);
                double smooth = progress * progress * (3.0 - 2.0 * progress);
                mciSendString("setaudio " + alias + " volume to " + (int)(targetVolume * smooth), null, 0, IntPtr.Zero);
                if (progress >= 1.0)
                {
                    soundFadeTimer.Stop();
                    soundFadeTimer.Dispose();
                    soundFadeTimer = null;
                }
            };
            soundFadeTimer.Start();
        }

        public ScreensaverForm()
        {
            scriptInterface = new ScriptInterface(this);
            InitializeComponent();
            
            // Set raindrop icon if available
            try
            {
                string exePath = Assembly.GetExecutingAssembly().Location;
                string exeDir = Path.GetDirectoryName(exePath);
                
                // Try to load icon from same directory first
                string iconPath = Path.Combine(exeDir, "rb-FlipClock.ico");
                if (!File.Exists(iconPath))
                    iconPath = Path.Combine(exeDir, "js", "rb-FlipClock.ico");
                
                if (File.Exists(iconPath))
                {
                    this.Icon = new Icon(iconPath);
                }
            }
            catch { }
        }

        public static ScreensaverForm CreatePreview(IntPtr previewHandle)
        {
            // Create the form and Chromium child windows in the host's pixel coordinates.
            try { SetThreadDpiAwarenessContext(GetWindowDpiAwarenessContext(previewHandle)); }
            catch (EntryPointNotFoundException) { } // Earlier Windows 10 releases.
            return new ScreensaverForm(previewHandle);
        }

        private ScreensaverForm(IntPtr previewHandle)
        {
            scriptInterface = new ScriptInterface(this);
            InitializeComponent();
            previewMode = true;
            WindowState = FormWindowState.Normal;
            TopMost = false;

            // Attach to the preview area provided by the Windows screen saver dialog.
            int style = GetWindowLong(this.Handle, -16);
            SetWindowLong(this.Handle, -16, new IntPtr((style | 0x40000000) & ~unchecked((int)0x80000000)));
            SetParent(this.Handle, previewHandle);

            // Place our window inside the parent
            Size lastSize = Size.Empty;
            Action fitPreview = () => {
                Rectangle area;
                if (!GetClientRect(previewHandle, out area) || area.Width <= 0 || area.Height <= 0)
                    return;
                if (area.Size != lastSize || ClientSize != area.Size)
                    if (SetWindowPos(Handle, IntPtr.Zero, 0, 0, area.Width, area.Height, 0x14))
                        lastSize = area.Size;
            };
            fitPreview();
            var resizeTimer = new System.Windows.Forms.Timer { Interval = 300 };
            resizeTimer.Tick += (s, e) => fitPreview();
            Shown += (s, e) => { lastSize = Size.Empty; fitPreview(); resizeTimer.Start(); };
            Disposed += (s, e) => resizeTimer.Dispose();

        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            
            // Form settings
            this.BackColor = Color.Black;
            this.FormBorderStyle = FormBorderStyle.None;
            this.Name = "ScreensaverForm";
            this.Text = "rb- FlipClock V01";
            this.StartPosition = FormStartPosition.Manual;
            this.WindowState = FormWindowState.Normal;
            this.TopMost = true;
            this.DoubleBuffered = true;

            // WebBrowser
            this.webBrowser = new WebBrowser();
            this.webBrowser.Dock = DockStyle.Fill;
            this.webBrowser.ScrollBarsEnabled = false;
            this.webBrowser.IsWebBrowserContextMenuEnabled = false;
            this.webBrowser.WebBrowserShortcutsEnabled = false;
            this.webBrowser.ScriptErrorsSuppressed = true;
            this.webBrowser.AllowNavigation = true;
            this.webBrowser.AllowWebBrowserDrop = false;
            this.webBrowser.ObjectForScripting = scriptInterface;

            // Attach navigation/document event handlers for diagnostics
            this.webBrowser.Navigated += WebBrowser_Navigated;
            this.webBrowser.DocumentCompleted += WebBrowser_DocumentCompleted;
            this.Controls.Add(this.webBrowser);
            this.loadingCover = new Panel();
            this.loadingCover.Dock = DockStyle.Fill;
            this.loadingCover.BackColor = Color.Black;
            this.Controls.Add(this.loadingCover);
            this.loadingCover.BringToFront();

            // Events
            this.Load += new EventHandler(ScreensaverForm_Load);
            this.MouseMove += new MouseEventHandler(ScreensaverForm_MouseMove);
            this.MouseClick += new MouseEventHandler(ScreensaverForm_MouseClick);
            this.KeyPress += new KeyPressEventHandler(ScreensaverForm_KeyPress);
            this.KeyDown += new KeyEventHandler(ScreensaverForm_KeyDown);
            this.FormClosing += (s, e) => { if (!previewMode) this.Hide(); };
            this.webBrowser.PreviewKeyDown += new PreviewKeyDownEventHandler(WebBrowser_PreviewKeyDown);

            this.ResumeLayout(false);
        }

        private void WebBrowser_Navigated(object sender, WebBrowserNavigatedEventArgs e)
        {
            try
            {
                DumpDiagnostics("Navigated: " + e.Url);
            }
            catch { }
        }

        private void WebBrowser_DocumentCompleted(object sender, WebBrowserDocumentCompletedEventArgs e)
        {
            try
            {
                if (e.Url != null && e.Url.Scheme == Uri.UriSchemeFile)
                    this.loadingCover.Visible = false;
                var doc = this.webBrowser.Document;
                string title = doc != null ? doc.Title : "(no document)";
                DumpDiagnostics("DocumentCompleted: " + e.Url + " Title=" + title + " ReadyState=" + this.webBrowser.ReadyState);
            }
            catch { }
        }
        private void WebBrowser_PreviewKeyDown(object sender, PreviewKeyDownEventArgs e)
        {
            if (!previewMode)
            {
                Application.Exit();
            }
        }

        private void ScreensaverForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (!previewMode)
            {
                Application.Exit();
            }
        }

        private void ScreensaverForm_Load(object sender, EventArgs e)
        {
            if (!previewMode) Cursor.Hide();
            
            // Set IE11 emulation mode for better rendering
            SetBrowserEmulationMode();

            // Dump diagnostics early to help troubleshoot Win10 rendering issues
            try { DumpDiagnostics("Screensaver Load start"); } catch { }
            
            // Play the selected effect sound once, even with multiple monitors.
            if (!previewMode && !soundStarted)
            {
                soundStarted = true;
                ownsSound = true;
                var soundSettings = ScreensaverSettings.Load();
                if (soundSettings.EffectName == "snow")
                    PlaySnowMusic(soundSettings);
                else
                    PlayRainSound();
            }
            
            // Create a temporary HTML file from embedded resources if needed
            string htmlPath = CreateOrGetHtmlFile();
            
            if (!string.IsNullOrEmpty(htmlPath))
            {
                string url = File.Exists(htmlPath) ? new Uri(htmlPath).AbsoluteUri : htmlPath;
                var settings = ScreensaverSettings.Load();
                string effect = settings.EffectName == "snow"
                    ? (settings.SnowEffectEnabled ? "snow" : "none")
                    : (settings.RainEffectEnabled ? "rain" : "none");
                string query = (previewMode ? "?preview=1&effect=" : "?screensaver=true&effect=") + effect
                    + (settings.Use24HourFormat ? "&format=24" : "&format=12")
                    + (settings.ColonBlinkEnabled ? "&blink=1" : "&blink=0")
                    + "&brightness=" + settings.BackgroundBrightness
                    + "&size=" + settings.ClockSize
                    + "&density=" + settings.RainDensity
                    + "&rainbg=" + (settings.RainBackgroundEnabled ? "1" : "0")
                    + "&scene=" + settings.RainScene
                    + "&shine=" + settings.RainShineStrength
                    + "&shadow=" + settings.RainShadowStrength
                    + "&refract=" + settings.RainRefractionStrength
                    + "&clockfront=" + (settings.ClockInFrontOfRain ? "1" : "0");
                DumpDiagnostics("Navigating to: " + url + query);
                OpenScreensaverPage(url + query);
            }
            else
            {
                MessageBox.Show("rb-FlipClock.html could not be loaded!",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
            }
        }

        private async void OpenScreensaverPage(string url)
        {
            var view = new WebView2();
            try
            {
                view.Dock = DockStyle.Fill;
                view.DefaultBackgroundColor = Color.Black;
                view.CreationProperties = new CoreWebView2CreationProperties {
                    BrowserExecutableFolder = Program.WebView2BrowserFolder,
                    UserDataFolder = Path.Combine(Environment.GetFolderPath(
                        Environment.SpecialFolder.LocalApplicationData), "FlipClock",
                        previewMode ? "WebView2-Preview" : "WebView2-Fullscreen")
                };
                Controls.Add(view);
                view.BringToFront();
                loadingCover.BringToFront();
                await view.EnsureCoreWebView2Async();
                if (IsDisposed || view.IsDisposed) return;
                var core = view.CoreWebView2;
                core.Settings.AreDefaultContextMenusEnabled = false;
                core.Settings.AreDevToolsEnabled = false;
                core.Settings.AreBrowserAcceleratorKeysEnabled = false;
                core.NewWindowRequested += (s, e) => e.Handled = true;
                core.NavigationStarting += (s, e) => e.Cancel = new Uri(e.Uri) != new Uri(url);
                if (!previewMode)
                {
                    core.WebMessageReceived += (s, e) => {
                        if (new Uri(e.Source) == new Uri(url) && e.WebMessageAsJson == "\"exit\"")
                            Application.Exit();
                    };
                    await core.AddScriptToExecuteOnDocumentCreatedAsync(
                        "window.close = function () { window.chrome.webview.postMessage('exit'); };");
                }
                if (IsDisposed || view.IsDisposed) return;
                core.NavigationCompleted += async (s, e) => {
                    if (!e.IsSuccess) { view.Dispose(); webBrowser.Navigate(url); }
                    else {
                        try {
                            if (url.Contains("&scene=3&")) await core.ExecuteScriptAsync(SettingsForm.PhotoScript(null));
                        } catch (Exception ex) { DumpDiagnostics(ex.Message); }
                        if (!IsDisposed && !view.IsDisposed) {
                            loadingCover.Visible = false;
                            if (!previewMode) view.Focus();
                        }
                    }
                };
                core.Navigate(url);
            }
            catch (Exception ex)
            {
                view.Dispose();
                if (IsDisposed || Disposing) return;
                DumpDiagnostics("WebView2 fallback: " + ex.Message);
                webBrowser.Navigate(url);
            }
        }

        private void DumpDiagnostics(string message)
        {
            try
            {
                var sb = new StringBuilder();
                sb.AppendLine("---- FlipClock Diagnostic Log ----");
                sb.AppendLine(DateTime.Now.ToString("o"));
                sb.AppendLine("Message: " + message);
                try { sb.AppendLine("Process: " + Process.GetCurrentProcess().ProcessName + " (" + Process.GetCurrentProcess().Id + ")"); } catch { }
                try { sb.AppendLine("Assembly Location: " + Assembly.GetExecutingAssembly().Location); } catch { }

                // Check HKCU and HKLM keys for browser emulation and GPU
                string appName = Path.GetFileName(Assembly.GetExecutingAssembly().Location);
                try
                {
                    object valCU = Microsoft.Win32.Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Internet Explorer\Main\FeatureControl\FEATURE_BROWSER_EMULATION", appName, null);
                    object valCUgpu = Microsoft.Win32.Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Internet Explorer\Main\FeatureControl\FEATURE_GPU_RENDERING", appName, null);
                    sb.AppendLine("HKCU FEATURE_BROWSER_EMULATION (" + appName + "): " + (valCU ?? "<null>"));
                    sb.AppendLine("HKCU FEATURE_GPU_RENDERING (" + appName + "): " + (valCUgpu ?? "<null>"));
                }
                catch (Exception ex)
                {
                    sb.AppendLine("HKCU read error: " + ex.Message);
                }

                try
                {
                    object valLM = Microsoft.Win32.Registry.GetValue(@"HKEY_LOCAL_MACHINE\Software\Microsoft\Internet Explorer\Main\FeatureControl\FEATURE_BROWSER_EMULATION", appName, null);
                    object valLMgpu = Microsoft.Win32.Registry.GetValue(@"HKEY_LOCAL_MACHINE\Software\Microsoft\Internet Explorer\Main\FeatureControl\FEATURE_GPU_RENDERING", appName, null);
                    sb.AppendLine("HKLM FEATURE_BROWSER_EMULATION (" + appName + "): " + (valLM ?? "<null>"));
                    sb.AppendLine("HKLM FEATURE_GPU_RENDERING (" + appName + "): " + (valLMgpu ?? "<null>"));
                }
                catch (Exception ex)
                {
                    sb.AppendLine("HKLM read error: " + ex.Message);
                }

                // Check resolved HTML file paths
                try
                {
                    string exePath = Assembly.GetExecutingAssembly().Location;
                    string exeDir = Path.GetDirectoryName(exePath);
                    string htmlPath1 = Path.Combine(exeDir, "rb-FlipClock.html");
                    string htmlPath2 = Path.Combine(exeDir, "js", "rb-FlipClock.html");
                    sb.AppendLine("HTML path candidate 1: " + htmlPath1 + " exists=" + File.Exists(htmlPath1));
                    sb.AppendLine("HTML path candidate 2: " + htmlPath2 + " exists=" + File.Exists(htmlPath2));
                }
                catch { }

                // Append any existing content of log (keep growth small)
                string logPath = Path.Combine(Path.GetTempPath(), "flipclock_diag.txt");
                try
                {
                    File.AppendAllText(logPath, sb.ToString() + Environment.NewLine + Environment.NewLine, Encoding.UTF8);
                }
                catch { }
            }
            catch { }
        }

        private string CreateOrGetHtmlFile()
        {
            try
            {
                // First try to find existing rb-FlipClock.html
                string exePath = Assembly.GetExecutingAssembly().Location;
                string exeDir = Path.GetDirectoryName(exePath);
                string htmlPath = Path.Combine(exeDir, "rb-FlipClock.html");

                if (File.Exists(htmlPath))
                    return htmlPath;
                
                htmlPath = Path.Combine(exeDir, "js", "rb-FlipClock.html");
                if (File.Exists(htmlPath))
                    return htmlPath;

                // If not found, get embedded content and create temp file
                string htmlContent = EmbeddedResources.GetHtmlContent();
                if (htmlContent != null && htmlContent.Length > 100)
                {
                    htmlPath = Path.Combine(Path.GetTempPath(), "flipclock_" + Guid.NewGuid().ToString() + ".html");
                    File.WriteAllText(htmlPath, htmlContent, Encoding.UTF8);
                    return htmlPath;
                }
                
                return null;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error creating HTML file: " + ex.Message);
                return null;
            }
        }

        // These methods handle exiting the screensaver on user interaction.
        private void ScreensaverForm_MouseMove(object sender, MouseEventArgs e)
        {
            if (!previewMode)
            {
                if (!mouseLocation.IsEmpty)
                {
                    // Exit if mouse moves more than a few pixels
                    if (Math.Abs(mouseLocation.X - e.X) > 5 || Math.Abs(mouseLocation.Y - e.Y) > 5)
                    {
                        Application.Exit();
                    }
                }
                // Update mouse location
                mouseLocation = e.Location;
            }
        }

        private void ScreensaverForm_MouseClick(object sender, MouseEventArgs e)
        {
            if (!previewMode)
            {
                Application.Exit();
            }
        }

        private void ScreensaverForm_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!previewMode)
            {
                Application.Exit();
            }
        }
        
        private void SetBrowserEmulationMode()
        {
            try
            {
                string appName = Path.GetFileName(Assembly.GetExecutingAssembly().Location);
                
                // Set IE11 mode
                Microsoft.Win32.RegistryKey emulationKey = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(
                    @"Software\Microsoft\Internet Explorer\Main\FeatureControl\FEATURE_BROWSER_EMULATION", true);
                
                if (emulationKey == null)
                {
                    emulationKey = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(
                        @"Software\Microsoft\Internet Explorer\Main\FeatureControl\FEATURE_BROWSER_EMULATION");
                }
                
                emulationKey.SetValue(appName, 11001, Microsoft.Win32.RegistryValueKind.DWord);
                emulationKey.Close();
                
                // Enable GPU acceleration for IE11 WebBrowser control
                Microsoft.Win32.RegistryKey gpuKey = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(
                    @"Software\Microsoft\Internet Explorer\Main\FeatureControl\FEATURE_GPU_RENDERING", true);
                
                if (gpuKey == null)
                {
                    gpuKey = Microsoft.Win32.Registry.CurrentUser.CreateSubKey(
                        @"Software\Microsoft\Internet Explorer\Main\FeatureControl\FEATURE_GPU_RENDERING");
                }
                
                gpuKey.SetValue(appName, 1, Microsoft.Win32.RegistryValueKind.DWord);
                gpuKey.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error setting browser emulation mode: " + ex.Message);
                // This is not critical, so we can continue.
            }
        }

        private void PlayRainSound()
        {
            try
            {
                var settings = ScreensaverSettings.Load();
                if (!settings.RainEffectEnabled || !settings.RainEnabled || settings.RainVolume <= 0)
                {
                    return;
                }

                string exePath = Assembly.GetExecutingAssembly().Location;
                string exeDir = Path.GetDirectoryName(exePath);
                string soundPath = Path.Combine(exeDir, "rb-FlipClock-rain.mp3");

                // Also try in js subfolder
                if (!File.Exists(soundPath))
                {
                    soundPath = Path.Combine(exeDir, "js", "rb-FlipClock-rain.mp3");
                }

                if (File.Exists(soundPath))
                {
                    // Use Windows MCI (Multimedia Control Interface) to play the sound
                    // This supports all audio formats including MP3
                    StringBuilder sb = new StringBuilder();
                    
                    // Open the file
                    string openCmd = string.Format("open \"{0}\" type mpegvideo alias rainSound", soundPath);
                    mciSendString(openCmd, sb, 0, IntPtr.Zero);
                    
                    // Set volume based on settings (0-1000 range)
                    int volumeValue = Math.Max(0, Math.Min(1000, settings.RainVolume * 10));
                    mciSendString("setaudio rainSound volume to 0", sb, 0, IntPtr.Zero);
                    
                    // Set it to loop
                    mciSendString("set rainSound loops -1", sb, 0, IntPtr.Zero);
                    
                    // Play the sound
                    mciSendString("play rainSound", sb, 0, IntPtr.Zero);
                    StartSoundFade("rainSound", volumeValue);
                }
                else
                {
                    Console.WriteLine("rb-FlipClock-rain.mp3 file not found at: " + soundPath);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error playing rain sound: " + ex.Message);
                // Sound is not critical, so we can continue without it
            }
        }

        private void PlaySnowMusic(ScreensaverSettings settings)
        {
            if (!settings.SnowEffectEnabled || !settings.SnowMusicEnabled) return;
            try
            {
                string directory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
                string path = Path.Combine(directory, "rb-FlipClock-winter.mp3");
                if (!File.Exists(path)) path = Path.Combine(directory, "js", "rb-FlipClock-winter.mp3");
                if (File.Exists(path))
                {
                    mciSendString("open \"" + path + "\" type mpegvideo alias winterMusic", null, 0, IntPtr.Zero);
                    mciSendString("setaudio winterMusic volume to 0", null, 0, IntPtr.Zero);
                    mciSendString("set winterMusic loops -1", null, 0, IntPtr.Zero);
                    mciSendString("play winterMusic", null, 0, IntPtr.Zero);
                    StartSoundFade("winterMusic", Math.Max(0, Math.Min(1000, settings.SnowVolume * 10)));
                }
            }
            catch { }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (ownsSound)
                {
                    if (soundFadeTimer != null)
                    {
                        soundFadeTimer.Stop();
                        soundFadeTimer.Dispose();
                        soundFadeTimer = null;
                    }
                    try
                    {
                        mciSendString("stop rainSound", null, 0, IntPtr.Zero);
                        mciSendString("close rainSound", null, 0, IntPtr.Zero);
                        mciSendString("stop winterMusic", null, 0, IntPtr.Zero);
                        mciSendString("close winterMusic", null, 0, IntPtr.Zero);
                    }
                    catch { }
                    soundStarted = false;
                }
            }
            base.Dispose(disposing);
        }
    }

    static class Program
    {
        internal static string WebView2BrowserFolder;
        private const uint SPI_SETSCREENSAVETIMEOUT = 0x000F;
        private const uint SPI_SETSCREENSAVEACTIVE = 0x0011;
        private const uint SPIF_UPDATEINIFILE = 0x0001;
        private const uint SPIF_SENDCHANGE = 0x0002;

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool SystemParametersInfo(uint action, uint value, IntPtr parameter, uint flags);

        private static string FindExistingWebView2Folder()
        {
            string application = Path.Combine(Environment.GetFolderPath(
                Environment.SpecialFolder.ProgramFilesX86), "Microsoft", "EdgeWebView", "Application");
            if (!Directory.Exists(application)) return null;

            Version newest = null;
            string selected = null;
            foreach (string folder in Directory.GetDirectories(application))
            {
                Version version;
                if (!Version.TryParse(Path.GetFileName(folder), out version) ||
                    !File.Exists(Path.Combine(folder, "msedgewebview2.exe"))) continue;
                try
                {
                    if (string.IsNullOrEmpty(CoreWebView2Environment.GetAvailableBrowserVersionString(folder))) continue;
                    if (newest == null || version > newest) { newest = version; selected = folder; }
                }
                catch (Exception) { }
            }
            return selected;
        }

        private static void DetectExistingWebView2Runtime()
        {
            try
            {
                if (!string.IsNullOrEmpty(CoreWebView2Environment.GetAvailableBrowserVersionString())) return;
            }
            catch (WebView2RuntimeNotFoundException) { }
            WebView2BrowserFolder = FindExistingWebView2Folder();
        }

        private static void EnsureWebView2Runtime(Action<string> report)
        {
            if (WebView2BrowserFolder != null)
            {
                report("Mevcut WebView2 Runtime bulundu; yeniden kurulmayacak.");
                return;
            }
            try
            {
                if (!string.IsNullOrEmpty(CoreWebView2Environment.GetAvailableBrowserVersionString()))
                {
                    report("WebView2 Runtime is ready.");
                    return;
                }
            }
            catch (WebView2RuntimeNotFoundException) { }

            WebView2BrowserFolder = FindExistingWebView2Folder();
            if (WebView2BrowserFolder != null)
            {
                report("Existing WebView2 Runtime found; installation skipped.");
                return;
            }

            string installer = Path.Combine(Path.GetTempPath(),
                "rb-FlipClock-WebView2-" + Guid.NewGuid().ToString("N") + ".exe");
            try
            {
                ServicePointManager.SecurityProtocol |= (SecurityProtocolType)3072; // TLS 1.2
                report("Downloading WebView2 from Microsoft...");
                using (var client = new WebClient())
                    client.DownloadFile("https://go.microsoft.com/fwlink/p/?LinkId=2124703", installer);

                report("Installing WebView2 Runtime...");
                using (var process = Process.Start(new ProcessStartInfo(installer, "/silent /install")
                {
                    UseShellExecute = false,
                    CreateNoWindow = true
                }))
                {
                    if (process == null) throw new InvalidOperationException("Could not start WebView2 setup.");
                    process.WaitForExit();
                    if (process.ExitCode != 0)
                        throw new InvalidOperationException("WebView2 setup failed (0x" + process.ExitCode.ToString("X8") + ").");
                }

                WebView2BrowserFolder = FindExistingWebView2Folder();
                if (WebView2BrowserFolder == null &&
                    string.IsNullOrEmpty(CoreWebView2Environment.GetAvailableBrowserVersionString()))
                    throw new InvalidOperationException("WebView2 setup finished, but the Runtime was not found.");
                report("WebView2 Runtime is ready.");
            }
            finally
            {
                try { if (File.Exists(installer)) File.Delete(installer); } catch (IOException) { }
            }
        }

        private static string InstallScreensaver()
        {
            string sourceDirectory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            string installDirectory = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "FlipClock");
            string[] files = { "rb-FlipClock.scr", "rb-FlipClock.html", "rb-FlipClock-rain-effect.js", "rb-FlipClock-city-scenes.js", "rb-FlipClock-rain-drop-alpha.png", "rb-FlipClock-rain-drop-color.png", "rb-FlipClock-rain-drop-shine.png", "rb-FlipClock-rain-texture-fg.png", "rb-FlipClock-rain-texture-bg.png", "rb-FlipClock-LICENSE-CODROPS.md", "rb-FlipClock-rain.mp3", "rb-FlipClock-winter.mp3", "rb-FlipClock.ico",
                "Microsoft.Web.WebView2.Core.dll", "Microsoft.Web.WebView2.WinForms.dll",
                "WebView2Loader.dll", "rb-FlipClock-LICENSE-WebView2.txt" };
            foreach (string file in files)
            {
                if (!File.Exists(Path.Combine(sourceDirectory, file)))
                    throw new FileNotFoundException("Missing setup file: " + file);
            }

            Directory.CreateDirectory(installDirectory);
            foreach (string file in files)
            {
                string source = Path.Combine(sourceDirectory, file);
                string destination = Path.Combine(installDirectory, file);
                if (!string.Equals(source, destination, StringComparison.OrdinalIgnoreCase))
                    File.Copy(source, destination, true);
            }

            string screensaverPath = Path.Combine(installDirectory, "rb-FlipClock.scr");
            using (var desktop = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(@"Control Panel\Desktop", true))
            {
                if (desktop == null)
                    throw new InvalidOperationException("Could not open Windows screen saver settings.");

                desktop.SetValue("SCRNSAVE.EXE", screensaverPath, Microsoft.Win32.RegistryValueKind.String);
                desktop.SetValue("ScreenSaveActive", "1", Microsoft.Win32.RegistryValueKind.String);

                int timeout;
                if (!int.TryParse(Convert.ToString(desktop.GetValue("ScreenSaveTimeOut")), out timeout) || timeout <= 0)
                {
                    if (!SystemParametersInfo(SPI_SETSCREENSAVETIMEOUT, 300, IntPtr.Zero,
                        SPIF_UPDATEINIFILE | SPIF_SENDCHANGE))
                        throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());
                }
            }

            if (!SystemParametersInfo(SPI_SETSCREENSAVEACTIVE, 1, IntPtr.Zero,
                SPIF_UPDATEINIFILE | SPIF_SENDCHANGE))
                throw new System.ComponentModel.Win32Exception(Marshal.GetLastWin32Error());

            return screensaverPath;
        }

        private sealed class InstallationForm : Form
        {
            private readonly Label status = new Label();
            private readonly TextBox steps = new TextBox();
            private readonly ProgressBar progress = new ProgressBar();
            private readonly Button action = new Button();
            private readonly BackgroundWorker worker = new BackgroundWorker();
            private readonly Timer launchTimer = new Timer();
            private string screensaverPath;

            public InstallationForm()
            {
                Text = "rb-FlipClock Setup";
                ClientSize = new Size(520, 260);
                StartPosition = FormStartPosition.CenterScreen;
                FormBorderStyle = FormBorderStyle.FixedDialog;
                MaximizeBox = false;
                MinimizeBox = false;
                ControlBox = false;

                var title = new Label { Text = "Installing rb-FlipClock V01", Font = new Font(Font, FontStyle.Bold),
                    Location = new Point(18, 16), Size = new Size(480, 25) };
                status.Text = "Starting setup...";
                status.Location = new Point(18, 47);
                status.Size = new Size(480, 36);
                progress.Location = new Point(18, 84);
                progress.Size = new Size(484, 15);
                progress.Style = ProgressBarStyle.Marquee;
                progress.MarqueeAnimationSpeed = 25;
                steps.Location = new Point(18, 112);
                steps.Size = new Size(484, 106);
                steps.TabStop = false;
                steps.Multiline = true;
                steps.ReadOnly = true;
                steps.ScrollBars = ScrollBars.Vertical;
                action.Text = "Close";
                action.Location = new Point(402, 226);
                action.Size = new Size(100, 28);
                action.Enabled = false;
                action.Click += (s, e) => { if (screensaverPath == null) Close(); else LaunchPreview(); };
                Controls.AddRange(new Control[] { title, status, progress, steps, action });

                worker.WorkerReportsProgress = true;
                worker.DoWork += (s, e) => {
                    worker.ReportProgress(0, "Checking WebView2 Runtime...");
                    EnsureWebView2Runtime(message => worker.ReportProgress(0, message));
                    worker.ReportProgress(0, "Copying screen saver files...");
                    e.Result = InstallScreensaver();
                };
                worker.ProgressChanged += (s, e) => {
                    string message = (string)e.UserState;
                    status.Text = message;
                    steps.AppendText(message + Environment.NewLine);
                };
                worker.RunWorkerCompleted += (s, e) => {
                    progress.Style = ProgressBarStyle.Blocks;
                    progress.Value = e.Error == null ? 100 : 0;
                    action.Enabled = true;
                    ControlBox = true;
                    if (e.Error != null)
                    {
                        status.Text = "Setup could not be completed.";
                        status.ForeColor = Color.DarkRed;
                        steps.AppendText(e.Error.Message + Environment.NewLine);
                        if (e.Error.Message.Contains("0x80040902"))
                            steps.AppendText("Windows Sandbox may be blocking WebView2 setup." + Environment.NewLine);
                        steps.AppendText("Check WebView2 Runtime and your internet connection.");
                        return;
                    }
                    screensaverPath = (string)e.Result;
                    status.Text = "Setup complete. Opening Windows settings and preview...";
                    steps.AppendText(status.Text + Environment.NewLine);
                    action.Text = "Open now";
                    launchTimer.Interval = 2000;
                    launchTimer.Tick += (sender, args) => LaunchPreview();
                    launchTimer.Start();
                };
                Shown += (s, e) => worker.RunWorkerAsync();
            }

            private void LaunchPreview()
            {
                launchTimer.Stop();
                try
                {
                    Process.Start(Path.Combine(Environment.SystemDirectory, "control.exe"),
                        "desk.cpl,screensaver,@screensaver");
                    Process.Start(screensaverPath, "/s");
                    Close();
                }
                catch (Exception ex)
                {
                    status.Text = "Setup completed, but preview could not be opened.";
                    status.ForeColor = Color.DarkRed;
                    steps.AppendText(ex.Message + Environment.NewLine);
                    action.Text = "Close";
                    screensaverPath = null;
                }
            }
        }

        // Ensure browser emulation is set before any WebBrowser control is created.
        // Called early in Main so the WebBrowser control uses the desired IE mode on Windows 10.
        private static void EnsureBrowserEmulation()
        {
            try
            {
                string appName = Path.GetFileName(Assembly.GetExecutingAssembly().Location);

                // FEATURE_BROWSER_EMULATION: use IE11 document mode (11001)
                var emulationPath = @"Software\Microsoft\Internet Explorer\Main\FeatureControl\FEATURE_BROWSER_EMULATION";
                using (var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(emulationPath, true) ??
                           Microsoft.Win32.Registry.CurrentUser.CreateSubKey(emulationPath))
                {
                    key.SetValue(appName, 11001, Microsoft.Win32.RegistryValueKind.DWord);
                }

                // FEATURE_GPU_RENDERING: enable GPU rendering for the control
                var gpuPath = @"Software\Microsoft\Internet Explorer\Main\FeatureControl\FEATURE_GPU_RENDERING";
                using (var key = Microsoft.Win32.Registry.CurrentUser.OpenSubKey(gpuPath, true) ??
                           Microsoft.Win32.Registry.CurrentUser.CreateSubKey(gpuPath))
                {
                    key.SetValue(appName, 1, Microsoft.Win32.RegistryValueKind.DWord);
                }
            }
            catch (Exception ex)
            {
                // Non-fatal: log to console for debugging
                try { Console.WriteLine("EnsureBrowserEmulation error: " + ex.Message); } catch { }
            }
        }

        [STAThread]
        static void Main(string[] args)
        {
            // Set browser emulation early so WebBrowser controls pick the correct mode on startup
            EnsureBrowserEmulation();
            DetectExistingWebView2Runtime();

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            if (args.Length > 0)
            {
                string firstArgument = args[0].ToLower().Trim();
                string secondArgument = null;

                // Handle cases where arguments are separated by colon
                if (firstArgument.Length > 2)
                {
                    secondArgument = firstArgument.Substring(3).Trim();
                    firstArgument = firstArgument.Substring(0, 2);
                }
                else if (args.Length > 1)
                {
                    secondArgument = args[1];
                }

                if (firstArgument == "/c")
                {
                    // Configuration mode
                    Application.Run(new SettingsForm());
                }
                else if (firstArgument == "/p")
                {
                    // Preview mode
                    if (secondArgument == null)
                    {
                        MessageBox.Show("Invalid preview parameter", "Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        return;
                    }

                    IntPtr previewHandle = new IntPtr(long.Parse(secondArgument));
                    Application.Run(ScreensaverForm.CreatePreview(previewHandle));
                }
                else if (firstArgument == "/s")
                {
                    // Normal screensaver mode
                    ShowScreensaver();
                    Application.Run();
                }
                else
                {
                    MessageBox.Show("Invalid command-line parameter: " + firstArgument, 
                        "rb- FlipClock V01", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
            else
            {
                if (string.Equals(Path.GetExtension(Assembly.GetExecutingAssembly().Location),
                    ".scr", StringComparison.OrdinalIgnoreCase))
                {
                    ShowScreensaver();
                    Application.Run();
                }
                else
                {
                    Application.Run(new InstallationForm());
                }
            }
        }

        static void ShowScreensaver()
        {
            // Show screensaver on all screens
            foreach (Screen screen in Screen.AllScreens)
            {
                ScreensaverForm screensaver = new ScreensaverForm();
                screensaver.Bounds = screen.Bounds;
                screensaver.Show();
            }
        }
    }
}
