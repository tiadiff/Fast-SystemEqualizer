using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace SystemEqualizer
{
    public partial class MainWindow : Window
    {
        private sealed record Preset(string Name, double[] Gains);

        // Same peak and 1 kHz reference for the two opposing tonal curves.
        // Emphasize 125–250 Hz and 2–8 kHz, not just the limits of the spectrum.
        private static readonly Preset[] Presets =
        [
            //                 32  64 125 250 500  1k  2k  4k  8k 16k
            new("Neutro", [    0,  0,  0,  0,  0,  0,  0,  0,  0,  0 ]),
            new("Bassi",  [    6,  7,  7,  5,  1,  0, -4, -6, -7, -7 ]),
            new("Voce",   [   -9, -8, -5, -2,  1,  4,  6,  4, -1, -5 ]),
            new("Alti",   [   -7, -7, -7, -5, -2,  0,  4,  6,  7,  6 ])
        ];

        private const double HeadroomDb = 0.5;
        public ObservableCollection<EqBand> Bands { get; }
        private readonly string apoConfigDir;
        private readonly string apoConfigPath;
        private bool isUpdating = false;

        public MainWindow() : this(@"C:\Program Files\EqualizerAPO\config") { }

        internal MainWindow(string configDirectory)
        {
            InitializeComponent();
            
            // Set dynamic equalizer icon
            TrayIcon.Icon = CreateEqualizerIcon();
            
            apoConfigDir = configDirectory;
            apoConfigPath = Path.Combine(apoConfigDir, "eq_settings.txt");
            
            Bands = new ObservableCollection<EqBand>
            {
                new EqBand { Frequency = 32, Label = "32" },
                new EqBand { Frequency = 64, Label = "64" },
                new EqBand { Frequency = 125, Label = "125" },
                new EqBand { Frequency = 250, Label = "250" },
                new EqBand { Frequency = 500, Label = "500" },
                new EqBand { Frequency = 1000, Label = "1k" },
                new EqBand { Frequency = 2000, Label = "2k" },
                new EqBand { Frequency = 4000, Label = "4k" },
                new EqBand { Frequency = 8000, Label = "8k" },
                new EqBand { Frequency = 16000, Label = "16k" }
            };

            var menu = TrayIcon.ContextMenu;
            int position = menu.Items.IndexOf(PresetEnd);
            foreach (var preset in Presets)
            {
                var item = new MenuItem { Header = preset.Name, Tag = preset, IsCheckable = true };
                item.Click += (_, _) => ApplyPreset(preset);
                menu.Items.Insert(position++, item);
            }
            PresetList.ItemsSource = Presets;
            LoadApoConfig();

            foreach (var band in Bands)
            {
                band.PropertyChanged += Band_PropertyChanged;
            }

            SlidersControl.ItemsSource = Bands;
            
            // Hide window at startup
            this.Loaded += (s, e) => this.Hide();
            
            PositionWindow();
        }

        private void PositionWindow()
        {
            var desktopWorkingArea = SystemParameters.WorkArea;
            this.Left = desktopWorkingArea.Right - this.Width - 10;
            this.Top = desktopWorkingArea.Bottom - this.Height - 10;
        }

        private System.Drawing.Icon CreateEqualizerIcon()
        {
            int size = 32;
            using (var bitmap = new System.Drawing.Bitmap(size, size))
            {
                using (var graphics = System.Drawing.Graphics.FromImage(bitmap))
                {
                    graphics.Clear(System.Drawing.Color.Transparent);
                    
                    // Windows 11 Accent Color #0078D4
                    using (var brush = new System.Drawing.SolidBrush(System.Drawing.Color.FromArgb(255, 0, 120, 212)))
                    {
                        // Draw 4 bars of an equalizer
                        int barWidth = 4;
                        int gap = 3;
                        int startX = 3;
                        
                        // Heights for the bars
                        int[] heights = { 12, 22, 16, 26 };
                        
                        for (int i = 0; i < heights.Length; i++)
                        {
                            int h = heights[i];
                            int y = size - h - 3;
                            int x = startX + i * (barWidth + gap);
                            
                            graphics.FillRectangle(brush, x, y, barWidth, h);
                        }
                    }
                }
                
                return System.Drawing.Icon.FromHandle(bitmap.GetHicon());
            }
        }



        private void Band_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(EqBand.Value) && !isUpdating)
            {
                UpdateApoConfig();
            }
        }

        // Restore the UI without rewriting an existing user curve on startup.
        private void LoadApoConfig()
        {
            if (!File.Exists(apoConfigPath))
            {
                ShowPreset(0);
                return;
            }

            try
            {
                string[] lines = File.ReadAllLines(apoConfigPath);
                string? eq = lines.LastOrDefault(line => line.StartsWith("GraphicEQ:", StringComparison.OrdinalIgnoreCase));
                string[] entries = eq?["GraphicEQ:".Length..].Split(';', StringSplitOptions.TrimEntries) ?? [];
                if (entries.Length != Bands.Count)
                    return;

                var gains = new double[Bands.Count];
                for (int i = 0; i < Bands.Count; i++)
                {
                    string[] pair = entries[i].Split(' ', StringSplitOptions.RemoveEmptyEntries);
                    if (pair.Length != 2 || pair[0] != Bands[i].Frequency.ToString(CultureInfo.InvariantCulture)
                        || !double.TryParse(pair[1], NumberStyles.Float, CultureInfo.InvariantCulture, out gains[i])
                        || !double.IsFinite(gains[i]) || gains[i] is < -15 or > 15)
                        return;
                }

                string? preampLine = lines.LastOrDefault(line => line.StartsWith("Preamp:", StringComparison.OrdinalIgnoreCase));
                double.TryParse(preampLine?.Split(' ', StringSplitOptions.RemoveEmptyEntries).ElementAtOrDefault(1),
                    NumberStyles.Float, CultureInfo.InvariantCulture, out double preamp);

                for (int i = 0; i < Bands.Count; i++)
                    Bands[i].Value = gains[i];
                ShowPreset(preamp);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                ShowConfigError(ex);
            }
        }

        private void UpdateApoConfig()
        {
            double peak = Bands.Max(b => b.Value);
            double preamp = peak > 0 ? -peak - HeadroomDb : 0;
            string curve = string.Join("; ", Bands.Select(b => FormattableString.Invariant($"{b.Frequency:0} {b.Value:F1}")));
            string config = FormattableString.Invariant($"Preamp: {preamp:F1} dB{Environment.NewLine}GraphicEQ: {curve}");

            try
            {
                File.WriteAllText(apoConfigPath, config);
                string mainConfigPath = Path.Combine(apoConfigDir, "config.txt");
                const string include = "Include: eq_settings.txt";
                if (File.Exists(mainConfigPath) && !File.ReadLines(mainConfigPath).Any(
                    line => line.Trim().Equals(include, StringComparison.OrdinalIgnoreCase)))
                {
                    File.AppendAllText(mainConfigPath, Environment.NewLine + include + Environment.NewLine);
                }
                ShowPreset(preamp);
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                ShowConfigError(ex);
            }
        }

        private void ShowConfigError(Exception error)
        {
            GainStatus.Text = "Errore Equalizer APO";
            GainStatus.ToolTip = error.Message;
            TrayIcon.ToolTipText = "System Equalizer — Errore Equalizer APO";
        }

        private bool Matches(Preset preset) => Bands.Select(b => b.Value).SequenceEqual(preset.Gains);

        private void ShowPreset(double preamp)
        {
            Preset? selected = Presets.FirstOrDefault(Matches);
            PresetList.SelectedItem = selected;
            foreach (var item in TrayIcon.ContextMenu.Items.OfType<MenuItem>())
            {
                if (item.Tag is Preset preset)
                    item.IsChecked = preset == selected;
            }
            string name = selected?.Name ?? "Manuale";
            GainStatus.Text = $"{name}  ·  Preamp {preamp:0.#} dB";
            GainStatus.ToolTip = "Compensazione automatica dei picchi dell'equalizzatore";
            TrayIcon.ToolTipText = $"System Equalizer — {name}";
        }

        private void TrayIcon_TrayMouseDoubleClick(object sender, RoutedEventArgs e)
        {
            ToggleWindow();
        }

        private void MenuItem_Show_Click(object sender, RoutedEventArgs e)
        {
            ToggleWindow();
        }

        private void ToggleWindow()
        {
            if (this.IsVisible)
            {
                this.Hide();
            }
            else
            {
                PositionWindow();
                this.Show();
                this.Activate();
            }
        }

        private void PresetList_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (PresetList.SelectedItem is Preset preset && !Matches(preset))
                ApplyPreset(preset);
        }

        private void ApplyPreset(Preset preset)
        {
            isUpdating = true;
            try
            {
                for (int i = 0; i < Bands.Count; i++)
                    Bands[i].Value = preset.Gains[i];
            }
            finally
            {
                isUpdating = false;
            }
            UpdateApoConfig();
        }

        private void MenuItem_Exit_Click(object sender, RoutedEventArgs e)
        {
            TrayIcon.Dispose();
            Application.Current.Shutdown();
        }

        private void CloseButton_Click(object sender, RoutedEventArgs e)
        {
            this.Hide();
        }

        protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonDown(e);
        }

        private void Window_Deactivated(object sender, EventArgs e)
        {
            this.Hide();
        }
    }

    public class EqBand : INotifyPropertyChanged
    {
        public double Frequency { get; set; }
        public string Label { get; set; } = string.Empty;

        private double _value;
        public double Value
        {
            get => _value;
            set
            {
                if (_value != value)
                {
                    _value = value;
                    OnPropertyChanged(nameof(Value));
                }
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string name)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
