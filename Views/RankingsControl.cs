using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using EloRankingSystem.Managers;
using EloRankingSystem.Models;

namespace EloRankingSystem.Views
{
    public class RankingsControl : Grid
    {
        private readonly EloManager eloManager;
        private DataGrid rankingsGrid = new();
        private TextBlock infoText = new();

        public RankingsControl(EloManager elo)
        {
            eloManager = elo;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });

            // Info text
            infoText.Text = "Load a dataset to view rankings";
            infoText.HorizontalAlignment = HorizontalAlignment.Center;
            infoText.FontSize = 18;
            infoText.Margin = new Thickness(0, 20, 0, 10);
            infoText.Foreground = (Brush)Application.Current.MainWindow.FindResource("TextBrush");
            Grid.SetRow(infoText, 0);
            Children.Add(infoText);

            // Rankings grid
            rankingsGrid.AutoGenerateColumns = false;
            rankingsGrid.IsReadOnly = true;
            rankingsGrid.AlternationCount = 2;
            rankingsGrid.CanUserResizeColumns = true;
            rankingsGrid.CanUserSortColumns = true;
            rankingsGrid.GridLinesVisibility = DataGridGridLinesVisibility.Horizontal;
            rankingsGrid.Background = (Brush)Application.Current.MainWindow.FindResource("BackgroundBrush");
            rankingsGrid.RowBackground = (Brush)Application.Current.MainWindow.FindResource("PanelBrush");
            rankingsGrid.AlternatingRowBackground = (Brush)Application.Current.MainWindow.FindResource("BackgroundBrush");
            rankingsGrid.Foreground = (Brush)Application.Current.MainWindow.FindResource("TextBrush");
            rankingsGrid.BorderBrush = (Brush)Application.Current.MainWindow.FindResource("BorderBrush");
            rankingsGrid.HorizontalGridLinesBrush = (Brush)Application.Current.MainWindow.FindResource("BorderBrush");
            rankingsGrid.VerticalGridLinesBrush = (Brush)Application.Current.MainWindow.FindResource("BorderBrush");
            rankingsGrid.Margin = new Thickness(20);

            // Define columns
            rankingsGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Rank",
                Binding = new Binding("Rank"),
                Width = new DataGridLength(60)
            });

            rankingsGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Name",
                Binding = new Binding("Name"),
                Width = new DataGridLength(1, DataGridLengthUnitType.Star)
            });

            rankingsGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Score (1-10)",
                Binding = new Binding("NormalizedRating") { StringFormat = "F2" },
                Width = new DataGridLength(100)
            });

            rankingsGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Elo Rating",
                Binding = new Binding("Rating") { StringFormat = "F0" },
                Width = new DataGridLength(100)
            });

            rankingsGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Matches",
                Binding = new Binding("Matches"),
                Width = new DataGridLength(80)
            });

            rankingsGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Wins",
                Binding = new Binding("Wins"),
                Width = new DataGridLength(60)
            });

            rankingsGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Losses",
                Binding = new Binding("Losses"),
                Width = new DataGridLength(60)
            });

            rankingsGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Draws",
                Binding = new Binding("Draws"),
                Width = new DataGridLength(60)
            });

            rankingsGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Win Rate %",
                Binding = new Binding("WinRate") { StringFormat = "F1" },
                Width = new DataGridLength(90)
            });

            rankingsGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "Uncertainty",
                Binding = new Binding("UncertaintyLevel"),
                Width = new DataGridLength(90)
            });

            Grid.SetRow(rankingsGrid, 1);
            Children.Add(rankingsGrid);

            RefreshRankings();
        }

        public void RefreshRankings()
        {
            var objects = eloManager.GetObjects();

            if (objects.Count == 0)
            {
                infoText.Text = "Load a dataset to view rankings";
                infoText.Visibility = Visibility.Visible;
                rankingsGrid.ItemsSource = null;
                return;
            }

            infoText.Visibility = Visibility.Collapsed;

            eloManager.NormalizeRatings();
            var ranked = eloManager.GetRankedList();

            rankingsGrid.ItemsSource = ranked;

            // Style the header
            rankingsGrid.UpdateLayout();
        }

        public void UpdateTheme()
        {
            // Force refresh of brush resources
            var bgBrush = (Brush)Application.Current.MainWindow.FindResource("BackgroundBrush");
            var panelBrush = (Brush)Application.Current.MainWindow.FindResource("PanelBrush");
            var textBrush = (Brush)Application.Current.MainWindow.FindResource("TextBrush");
            var borderBrush = (Brush)Application.Current.MainWindow.FindResource("BorderBrush");
            
            Background = bgBrush;
            infoText.Foreground = textBrush;
            rankingsGrid.Background = bgBrush;
            rankingsGrid.RowBackground = panelBrush;
            rankingsGrid.AlternatingRowBackground = bgBrush;
            rankingsGrid.Foreground = textBrush;
            rankingsGrid.BorderBrush = borderBrush;
            rankingsGrid.HorizontalGridLinesBrush = borderBrush;
            rankingsGrid.VerticalGridLinesBrush = borderBrush;
        }
    }
}
