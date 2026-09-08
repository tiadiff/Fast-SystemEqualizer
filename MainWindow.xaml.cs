using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace SystemEqualizer
{
    public partial class MainWindow : Window
    {
        public ObservableCollection<EqBand> Bands { get; set; }
        private readonly string apoConfigDir = @"C:\Program Files\EqualizerAPO\config";
        private readonly string apoConfigPath;
        private bool isUpdating = false;

        public MainWindow()
        {
            InitializeComponent();
            
            // Set dynamic equalizer icon
            TrayIcon.Icon = CreateEqualizerIcon();
            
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

        private void UpdateApoConfig()
        {
            // GraphicEQ: 32 -4.5; 64 2.5; ...
            var eqString = "GraphicEQ: " + string.Join("; ", Bands.Select(b => $"{b.Frequency} {b.Value.ToString("F1", System.Globalization.CultureInfo.InvariantCulture)}"));
            
            try
            {
                string targetPath = "eq_settings.txt";
                if (Directory.Exists(apoConfigDir))
                {
                    targetPath = apoConfigPath;
                }
                File.WriteAllText(targetPath, eqString);
                
                if (Directory.Exists(apoConfigDir))
                {
                    string mainConfigPath = Path.Combine(apoConfigDir, "config.txt");
                    if (File.Exists(mainConfigPath))
                    {
                        string mainConfig = File.ReadAllText(mainConfigPath);
                        if (!mainConfig.Contains("Include: eq_settings.txt"))
                        {
                            File.AppendAllText(mainConfigPath, Environment.NewLine + "Include: eq_settings.txt" + Environment.NewLine);
                        }
                    }
                }
            }
            catch (Exception)
            {
                // Ignored in tray app
            }
        }

        private void Slider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            // The PropertyChanged event already handles it, but just in case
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

        private void MenuItem_Reset_Click(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.MenuItem clickedItem)
            {
                if (clickedItem.Parent is System.Windows.Controls.ContextMenu menu)
                {
                    foreach (var item in menu.Items)
                    {
                        if (item is System.Windows.Controls.MenuItem mi && mi.IsCheckable)
                        {
                            mi.IsChecked = false;
                        }
                    }
                }
            }
            ApplyPreset(new double[] { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 });
        }
        
        private void MenuItem_Preset_Click(object sender, RoutedEventArgs e)
        {
            if (sender is System.Windows.Controls.MenuItem clickedItem)
            {
                if (clickedItem.Parent is System.Windows.Controls.ContextMenu menu)
                {
                    foreach (var item in menu.Items)
                    {
                        if (item is System.Windows.Controls.MenuItem mi && mi != clickedItem && mi.IsCheckable)
                        {
                            mi.IsChecked = false;
                        }
                    }
                }
                
                clickedItem.IsChecked = true;

                string header = clickedItem.Header?.ToString() ?? string.Empty;
                switch (header)
                {
                    case "Acoustic": ApplyPreset(new double[] { 5, 4, 3, 1, 1, 1, 3, 4, 3, 2 }); break;
                    case "Bass Booster": ApplyPreset(new double[] { 8, 6, 4, 2, 0, 0, 0, 0, 0, 0 }); break;
                    case "Classical": ApplyPreset(new double[] { 5, 4, 3, 2, -1, -1, 0, 3, 4, 5 }); break;
                    case "Electronic": ApplyPreset(new double[] { 6, 5, 2, 0, -2, 1, 1, 2, 5, 6 }); break;
                    case "Hip-Hop": ApplyPreset(new double[] { 6, 5, 2, 3, -1, -1, 1, -1, 2, 3 }); break;
                    case "Jazz": ApplyPreset(new double[] { 5, 3, 1, 2, -1, -1, 0, 2, 3, 4 }); break;
                    case "Pop": ApplyPreset(new double[] { -1, 2, 4, 5, 3, 0, -1, -1, 2, 1 }); break;
                    case "Rock": ApplyPreset(new double[] { 6, 4, 2, -1, -2, -1, 1, 3, 5, 6 }); break;
                    case "Spoken Word": ApplyPreset(new double[] { -4, -1, 0, 2, 5, 5, 4, 2, -1, -4 }); break;
                    case "Treble Booster": ApplyPreset(new double[] { 0, 0, 0, 0, 0, 1, 3, 5, 7, 8 }); break;
                }
            }
        }

        private void ApplyPreset(double[] values)
        {
            isUpdating = true;
            for (int i = 0; i < Bands.Count && i < values.Length; i++)
            {
                Bands[i].Value = values[i];
            }
            isUpdating = false;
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