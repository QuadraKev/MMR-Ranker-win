using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using EloRankingSystem.Managers;
using EloRankingSystem.Views;
using Microsoft.Win32;

namespace EloRankingSystem
{
    public partial class MainWindow : Window
    {
        private readonly DatasetManager datasetManager;
        private readonly SettingsManager settingsManager;
        private readonly EloManager eloManager;
        private ImageManager? imageManager;

        private MatchupControl? matchupControl;
        private RankingsControl? rankingsControl;
        private ConsoleControl? consoleControl;

        public MainWindow()
        {
            InitializeComponent();

            datasetManager = new DatasetManager();
            settingsManager = new SettingsManager();
            eloManager = new EloManager();

            InitializeControls();
            ApplyTheme(settingsManager.Settings.Theme);

            // Restore window size
            Width = settingsManager.Settings.WindowWidth;
            Height = settingsManager.Settings.WindowHeight;
            if (settingsManager.Settings.WindowMaximized)
            {
                WindowState = WindowState.Maximized;
            }

            Closing += MainWindow_Closing;
        }

        private void InitializeControls()
        {
            // Initialize Matchup Control
            matchupControl = new MatchupControl(eloManager, this);
            MatchupGrid.Children.Add(matchupControl);

            // Initialize Rankings Control
            rankingsControl = new RankingsControl(eloManager);
            RankingsGrid.Children.Add(rankingsControl);

            // Initialize Console Control
            consoleControl = new ConsoleControl();
            ConsoleGrid.Children.Add(consoleControl);

            // Redirect console output
            Console.SetOut(new ConsoleWriter(consoleControl));
        }

        private void MainWindow_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            // Save window state
            settingsManager.Settings.WindowWidth = RestoreBounds.Width;
            settingsManager.Settings.WindowHeight = RestoreBounds.Height;
            settingsManager.Settings.WindowMaximized = WindowState == WindowState.Maximized;
            settingsManager.SaveSettings();
        }

        private void NewDataset_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new DatasetDialog();
            if (dialog.ShowDialog() == true)
            {
                string datasetName = dialog.DatasetName;
                string? csvFile = dialog.CsvFile;

                if (datasetManager.CreateDataset(datasetName, csvFile))
                {
                    LoadDatasetInternal(datasetName);
                    StatusText.Text = $"Created dataset: {datasetName}";
                }
                else
                {
                    MessageBox.Show($"Failed to create dataset '{datasetName}'", "Error", 
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void LoadDataset_Click(object sender, RoutedEventArgs e)
        {
            var datasets = datasetManager.GetAvailableDatasets();

            if (datasets.Count == 0)
            {
                MessageBox.Show("No datasets available. Create a new dataset first.", "No Datasets", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var dialog = new DatasetSelectionDialog(datasets);
            if (dialog.ShowDialog() == true && !string.IsNullOrEmpty(dialog.SelectedDataset))
            {
                LoadDatasetInternal(dialog.SelectedDataset);
            }
        }

        private void LoadDatasetInternal(string datasetName)
        {
            if (!datasetManager.LoadDataset(datasetName))
            {
                MessageBox.Show($"Failed to load dataset '{datasetName}'", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            string csvPath = datasetManager.GetCsvPath();
            if (!eloManager.LoadFromCsv(csvPath))
            {
                MessageBox.Show("Failed to load CSV file", "Error", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            // Initialize image manager
            imageManager = new ImageManager(datasetManager.CurrentDatasetPath ?? "");
            
            // Update controls
            matchupControl?.SetImageManager(imageManager, 
                datasetManager.CurrentSettings.Keyword,
                settingsManager.Settings.GoogleApiKey,
                settingsManager.Settings.GoogleCxId);
            
            matchupControl?.SetTargetMatches(
                datasetManager.CurrentSettings.TargetMatches ?? eloManager.CalculateRequiredMatches());
            
            rankingsControl?.RefreshRankings();

            DatasetText.Text = $"Dataset: {datasetName}";
            StatusText.Text = $"Loaded {eloManager.GetObjects().Count} items";
        }

        private void DeleteDataset_Click(object sender, RoutedEventArgs e)
        {
            var datasets = datasetManager.GetAvailableDatasets();

            if (datasets.Count == 0)
            {
                MessageBox.Show("No datasets available to delete.", "No Datasets", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var dialog = new DatasetSelectionDialog(datasets);
            if (dialog.ShowDialog() == true && !string.IsNullOrEmpty(dialog.SelectedDataset))
            {
                var result = MessageBox.Show(
                    $"Are you sure you want to delete dataset '{dialog.SelectedDataset}'?\nThis cannot be undone.", 
                    "Confirm Delete", 
                    MessageBoxButton.YesNo, 
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    if (datasetManager.DeleteDataset(dialog.SelectedDataset))
                    {
                        StatusText.Text = $"Deleted dataset: {dialog.SelectedDataset}";
                    }
                }
            }
        }

        private void ApiSettings_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new ApiSettingsDialog(
                settingsManager.Settings.GoogleApiKey,
                settingsManager.Settings.GoogleCxId);

            if (dialog.ShowDialog() == true)
            {
                settingsManager.Settings.GoogleApiKey = dialog.ApiKey;
                settingsManager.Settings.GoogleCxId = dialog.CxId;
                settingsManager.SaveSettings();

                StatusText.Text = "API settings updated";
            }
        }

        private void ThemeDark_Click(object sender, RoutedEventArgs e)
        {
            ApplyTheme("Dark");
            settingsManager.Settings.Theme = "Dark";
            settingsManager.SaveSettings();
        }

        private void ThemeLight_Click(object sender, RoutedEventArgs e)
        {
            ApplyTheme("Light");
            settingsManager.Settings.Theme = "Light";
            settingsManager.SaveSettings();
        }

        private void ThemeOled_Click(object sender, RoutedEventArgs e)
        {
            ApplyTheme("OLED");
            settingsManager.Settings.Theme = "OLED";
            settingsManager.SaveSettings();
        }

        private void ApplyTheme(string theme)
        {
            if (theme == "Light")
            {
                // Light theme
                Resources["BackgroundBrush"] = new SolidColorBrush(Color.FromRgb(240, 240, 240));
                Resources["PanelBrush"] = new SolidColorBrush(Color.FromRgb(255, 255, 255));
                Resources["BorderBrush"] = new SolidColorBrush(Color.FromRgb(200, 200, 200));
                Resources["TextBrush"] = new SolidColorBrush(Color.FromRgb(0, 0, 0));
                Resources["ButtonBrush"] = new SolidColorBrush(Color.FromRgb(225, 225, 225));
                Resources["ButtonHoverBrush"] = new SolidColorBrush(Color.FromRgb(210, 210, 210));
                Resources["MenuHighlightBrush"] = new SolidColorBrush(Color.FromRgb(230, 230, 230));
            }
            else if (theme == "OLED")
            {
                // OLED pure black theme
                Resources["BackgroundBrush"] = new SolidColorBrush(Color.FromRgb(0, 0, 0));
                Resources["PanelBrush"] = new SolidColorBrush(Color.FromRgb(18, 18, 18));
                Resources["BorderBrush"] = new SolidColorBrush(Color.FromRgb(40, 40, 40));
                Resources["TextBrush"] = new SolidColorBrush(Color.FromRgb(255, 255, 255));
                Resources["ButtonBrush"] = new SolidColorBrush(Color.FromRgb(32, 32, 32));
                Resources["ButtonHoverBrush"] = new SolidColorBrush(Color.FromRgb(50, 50, 50));
                Resources["MenuHighlightBrush"] = new SolidColorBrush(Color.FromRgb(40, 40, 40));
            }
            else // Dark (default)
            {
                // Standard dark theme
                Resources["BackgroundBrush"] = new SolidColorBrush(Color.FromRgb(30, 30, 30));
                Resources["PanelBrush"] = new SolidColorBrush(Color.FromRgb(45, 45, 48));
                Resources["BorderBrush"] = new SolidColorBrush(Color.FromRgb(63, 63, 70));
                Resources["TextBrush"] = new SolidColorBrush(Color.FromRgb(255, 255, 255));
                Resources["ButtonBrush"] = new SolidColorBrush(Color.FromRgb(62, 62, 66));
                Resources["ButtonHoverBrush"] = new SolidColorBrush(Color.FromRgb(80, 80, 80));
                Resources["MenuHighlightBrush"] = new SolidColorBrush(Color.FromRgb(62, 62, 64));
            }

            // Force update of all child controls
            matchupControl?.UpdateTheme();
            rankingsControl?.UpdateTheme();
            consoleControl?.UpdateTheme();
        }

        private void About_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "Elo Ranking System v1.0\n\n" +
                "A fast-convergence rating system that achieves accurate rankings within 5 matches.\n\n" +
                "Built with C# and WPF",
                "About",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        public void UpdateStatus(string message)
        {
            StatusText.Text = message;
        }

        public void SaveCurrentDataset()
        {
            eloManager.UpdateCsvWithRankings(normalize: true);
            datasetManager.SaveCurrentSettings();
            rankingsControl?.RefreshRankings();
        }
    }

    // Console output redirector
    public class ConsoleWriter : System.IO.TextWriter
    {
        private readonly ConsoleControl consoleControl;

        public ConsoleWriter(ConsoleControl control)
        {
            consoleControl = control;
        }

        public override System.Text.Encoding Encoding => System.Text.Encoding.UTF8;

        public override void WriteLine(string? value)
        {
            consoleControl.AppendText(value + "\n");
        }

        public override void Write(string? value)
        {
            consoleControl.AppendText(value);
        }
    }
}
