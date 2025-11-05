using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using EloRankingSystem.Managers;

namespace EloRankingSystem.Views
{
    public class MatchupControl : Grid
    {
        private readonly EloManager eloManager;
        private readonly MainWindow mainWindow;
        
        private ImageManager? imageManager;
        private string keyword = "item";
        private string? apiKey;
        private string? cxId;
        private int targetMatches;

        private Image leftImage = new();
        private Image rightImage = new();
        private TextBlock leftName = new();
        private TextBlock rightName = new();
        private TextBlock leftStats = new();
        private TextBlock rightStats = new();
        private TextBlock matchupInfo = new();
        private Button leftButton = new();
        private Button rightButton = new();
        private Button drawButton = new();
        private Button skipButton = new();
        private ProgressBar progressBar = new();
        private TextBlock progressText = new();

        private string? currentLeft;
        private string? currentRight;

        public MatchupControl(EloManager elo, MainWindow window)
        {
            eloManager = elo;
            mainWindow = window;
            
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            // Define grid layout
            ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

            RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Info
            RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Progress
            RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) }); // Images
            RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Names
            RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Stats
            RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Buttons

            // Matchup info
            matchupInfo.Text = "Load a dataset to begin";
            matchupInfo.HorizontalAlignment = HorizontalAlignment.Center;
            matchupInfo.FontSize = 16;
            matchupInfo.Margin = new Thickness(0, 20, 0, 10);
            matchupInfo.Foreground = (Brush)Application.Current.MainWindow.FindResource("TextBrush");
            Grid.SetColumnSpan(matchupInfo, 3);
            Grid.SetRow(matchupInfo, 0);
            Children.Add(matchupInfo);

            // Progress bar
            progressBar.Height = 25;
            progressBar.Margin = new Thickness(40, 10, 40, 5);
            progressBar.Foreground = (Brush)Application.Current.MainWindow.FindResource("AccentBrush");
            Grid.SetColumnSpan(progressBar, 3);
            Grid.SetRow(progressBar, 1);
            Children.Add(progressBar);

            // Progress text
            progressText.Text = "0 / 0 matches completed";
            progressText.HorizontalAlignment = HorizontalAlignment.Center;
            progressText.Margin = new Thickness(0, 0, 0, 10);
            progressText.Foreground = (Brush)Application.Current.MainWindow.FindResource("TextBrush");
            Grid.SetColumnSpan(progressText, 3);
            Grid.SetRow(progressText, 1);
            Children.Add(progressText);

            // Left image panel
            var leftPanel = CreateImagePanel(leftImage, leftName, leftStats, true);
            Grid.SetColumn(leftPanel, 0);
            Grid.SetRow(leftPanel, 2);
            Grid.SetRowSpan(leftPanel, 3);
            Children.Add(leftPanel);

            // Divider
            var divider = new Border
            {
                Width = 2,
                Background = (Brush)Application.Current.MainWindow.FindResource("BorderBrush"),
                Margin = new Thickness(20, 40, 20, 40)
            };
            Grid.SetColumn(divider, 1);
            Grid.SetRow(divider, 2);
            Grid.SetRowSpan(divider, 3);
            Children.Add(divider);

            // Right image panel
            var rightPanel = CreateImagePanel(rightImage, rightName, rightStats, false);
            Grid.SetColumn(rightPanel, 2);
            Grid.SetRow(rightPanel, 2);
            Grid.SetRowSpan(rightPanel, 3);
            Children.Add(rightPanel);

            // Button panel
            var buttonPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Center,
                Margin = new Thickness(0, 20, 0, 20)
            };

            leftButton.Content = "← Left Wins";
            leftButton.Click += LeftButton_Click;
            leftButton.Margin = new Thickness(5);
            leftButton.Padding = new Thickness(20, 10, 20, 10);
            leftButton.FontSize = 16;
            leftButton.Style = (Style)Application.Current.MainWindow.FindResource("PrimaryButton");
            buttonPanel.Children.Add(leftButton);

            drawButton.Content = "Draw / Tie";
            drawButton.Click += DrawButton_Click;
            drawButton.Margin = new Thickness(5);
            drawButton.Padding = new Thickness(20, 10, 20, 10);
            drawButton.FontSize = 16;
            drawButton.Style = (Style)Application.Current.MainWindow.FindResource("ModernButton");
            buttonPanel.Children.Add(drawButton);

            rightButton.Content = "Right Wins →";
            rightButton.Click += RightButton_Click;
            rightButton.Margin = new Thickness(5);
            rightButton.Padding = new Thickness(20, 10, 20, 10);
            rightButton.FontSize = 16;
            rightButton.Style = (Style)Application.Current.MainWindow.FindResource("PrimaryButton");
            buttonPanel.Children.Add(rightButton);

            skipButton.Content = "Skip";
            skipButton.Click += SkipButton_Click;
            skipButton.Margin = new Thickness(20, 5, 5, 5);
            skipButton.Padding = new Thickness(20, 10, 20, 10);
            skipButton.FontSize = 16;
            skipButton.Style = (Style)Application.Current.MainWindow.FindResource("ModernButton");
            buttonPanel.Children.Add(skipButton);

            Grid.SetColumnSpan(buttonPanel, 3);
            Grid.SetRow(buttonPanel, 5);
            Children.Add(buttonPanel);
        }

        private Grid CreateImagePanel(Image image, TextBlock name, TextBlock stats, bool isLeft)
        {
            var panel = new Grid();
            panel.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            panel.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            panel.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            // Image
            image.Stretch = Stretch.Uniform;
            image.Margin = new Thickness(40, 20, 40, 10);
            Grid.SetRow(image, 0);
            panel.Children.Add(image);

            // Name
            name.FontSize = 20;
            name.FontWeight = FontWeights.Bold;
            name.HorizontalAlignment = HorizontalAlignment.Center;
            name.Margin = new Thickness(10, 10, 10, 5);
            name.Foreground = (Brush)Application.Current.MainWindow.FindResource("TextBrush");
            name.TextWrapping = TextWrapping.Wrap;
            Grid.SetRow(name, 1);
            panel.Children.Add(name);

            // Stats
            stats.FontSize = 14;
            stats.HorizontalAlignment = HorizontalAlignment.Center;
            stats.Margin = new Thickness(10, 0, 10, 10);
            stats.Foreground = (Brush)Application.Current.MainWindow.FindResource("TextBrush");
            stats.Opacity = 0.7;
            Grid.SetRow(stats, 2);
            panel.Children.Add(stats);

            return panel;
        }

        public void SetImageManager(ImageManager? manager, string kw, string? key, string? cx)
        {
            imageManager = manager;
            keyword = kw;
            apiKey = key;
            cxId = cx;
        }

        public void SetTargetMatches(int target)
        {
            targetMatches = target;
            UpdateProgress();
            LoadNextMatchup();
        }

        private async void LoadNextMatchup()
        {
            if (eloManager.GetObjects().Count < 2)
            {
                matchupInfo.Text = "Need at least 2 items to create matchups";
                return;
            }

            try
            {
                var (obj1, obj2) = eloManager.GenerateMatchup(targetMatches);
                currentLeft = obj1;
                currentRight = obj2;

                var objects = eloManager.GetObjects();
                var leftData = objects[obj1];
                var rightData = objects[obj2];

                // Update names
                leftName.Text = obj1;
                rightName.Text = obj2;

                // Update stats
                leftStats.Text = $"Rating: {leftData.Rating:F0} | Matches: {leftData.Matches} | W/L/D: {leftData.Wins}/{leftData.Losses}/{leftData.Draws}";
                rightStats.Text = $"Rating: {rightData.Rating:F0} | Matches: {rightData.Matches} | W/L/D: {rightData.Wins}/{rightData.Losses}/{rightData.Draws}";

                // Update matchup info
                matchupInfo.Text = $"Which is better? ({eloManager.GetObjects().Count} items)";

                // Load images if available
                if (imageManager != null)
                {
                    var leftImageTask = imageManager.GetImageAsync(obj1, keyword, apiKey, cxId);
                    var rightImageTask = imageManager.GetImageAsync(obj2, keyword, apiKey, cxId);

                    var leftImg = await leftImageTask;
                    var rightImg = await rightImageTask;

                    leftImage.Source = leftImg;
                    rightImage.Source = rightImg;
                }
                else
                {
                    leftImage.Source = null;
                    rightImage.Source = null;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading matchup: {ex.Message}", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void UpdateProgress()
        {
            var objects = eloManager.GetObjects();
            int totalMatches = objects.Values.Sum(o => o.Matches);
            int totalRequired = objects.Count * targetMatches;

            progressBar.Maximum = totalRequired;
            progressBar.Value = totalMatches;
            progressText.Text = $"{totalMatches} / {totalRequired} matches completed ({(totalMatches * 100.0 / totalRequired):F1}%)";
        }

        private void LeftButton_Click(object sender, RoutedEventArgs e)
        {
            if (currentLeft != null && currentRight != null)
            {
                eloManager.UpdateRatings(currentLeft, currentRight, 1.0);
                mainWindow.SaveCurrentDataset();
                UpdateProgress();
                LoadNextMatchup();
            }
        }

        private void RightButton_Click(object sender, RoutedEventArgs e)
        {
            if (currentLeft != null && currentRight != null)
            {
                eloManager.UpdateRatings(currentLeft, currentRight, 0.0);
                mainWindow.SaveCurrentDataset();
                UpdateProgress();
                LoadNextMatchup();
            }
        }

        private void DrawButton_Click(object sender, RoutedEventArgs e)
        {
            if (currentLeft != null && currentRight != null)
            {
                eloManager.UpdateRatings(currentLeft, currentRight, 0.5);
                mainWindow.SaveCurrentDataset();
                UpdateProgress();
                LoadNextMatchup();
            }
        }

        private void SkipButton_Click(object sender, RoutedEventArgs e)
        {
            LoadNextMatchup();
        }

        public void UpdateTheme()
        {
            // Force refresh of brush resources
            var bgBrush = (Brush)Application.Current.MainWindow.FindResource("BackgroundBrush");
            var textBrush = (Brush)Application.Current.MainWindow.FindResource("TextBrush");
            
            Background = bgBrush;
            matchupInfo.Foreground = textBrush;
            progressText.Foreground = textBrush;
            leftName.Foreground = textBrush;
            rightName.Foreground = textBrush;
            leftStats.Foreground = textBrush;
            rightStats.Foreground = textBrush;
        }
    }
}
