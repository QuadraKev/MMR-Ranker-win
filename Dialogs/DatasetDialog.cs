using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Microsoft.Win32;

namespace EloRankingSystem
{
    public class DatasetDialog : Window
    {
        private readonly TextBox nameTextBox = new();
        private readonly TextBox csvPathTextBox = new();
        private readonly Button browseButton = new();
        private readonly Button okButton = new();
        private readonly Button cancelButton = new();

        public string DatasetName => nameTextBox.Text;
        public string? CsvFile => string.IsNullOrWhiteSpace(csvPathTextBox.Text) ? null : csvPathTextBox.Text;

        public DatasetDialog()
        {
            Title = "Create New Dataset";
            Width = 500;
            Height = 250;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            ResizeMode = ResizeMode.NoResize;
            
            // Apply theme dynamically
            SetResourceReference(BackgroundProperty, "PanelBrush");

            var grid = new Grid { Margin = new Thickness(20) };
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            // Dataset name
            var nameLabel = new TextBlock
            {
                Text = "Dataset Name:",
                Margin = new Thickness(0, 0, 0, 5)
            };
            nameLabel.SetResourceReference(TextBlock.ForegroundProperty, "TextBrush");
            Grid.SetRow(nameLabel, 0);
            grid.Children.Add(nameLabel);

            nameTextBox.Margin = new Thickness(0, 0, 0, 15);
            Grid.SetRow(nameTextBox, 1);
            grid.Children.Add(nameTextBox);

            // CSV file (optional)
            var csvLabel = new TextBlock
            {
                Text = "CSV File (optional):",
                Margin = new Thickness(0, 0, 0, 5)
            };
            csvLabel.SetResourceReference(TextBlock.ForegroundProperty, "TextBrush");
            Grid.SetRow(csvLabel, 2);
            grid.Children.Add(csvLabel);

            var csvPanel = new DockPanel { Margin = new Thickness(0, 0, 0, 15) };
            
            browseButton.Content = "Browse...";
            browseButton.Width = 80;
            browseButton.Click += BrowseButton_Click;
            DockPanel.SetDock(browseButton, Dock.Right);
            csvPanel.Children.Add(browseButton);

            csvPathTextBox.Margin = new Thickness(0, 0, 10, 0);
            csvPanel.Children.Add(csvPathTextBox);

            Grid.SetRow(csvPanel, 3);
            grid.Children.Add(csvPanel);

            // Buttons
            var buttonPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right
            };

            okButton.Content = "Create";
            okButton.Width = 80;
            okButton.Margin = new Thickness(0, 0, 10, 0);
            okButton.Click += OkButton_Click;
            buttonPanel.Children.Add(okButton);

            cancelButton.Content = "Cancel";
            cancelButton.Width = 80;
            cancelButton.Click += CancelButton_Click;
            buttonPanel.Children.Add(cancelButton);

            Grid.SetRow(buttonPanel, 4);
            grid.Children.Add(buttonPanel);

            Content = grid;

            nameTextBox.Focus();
        }

        private void BrowseButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog
            {
                Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*",
                Title = "Select CSV File"
            };

            if (dialog.ShowDialog() == true)
            {
                csvPathTextBox.Text = dialog.FileName;
            }
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(nameTextBox.Text))
            {
                MessageBox.Show("Please enter a dataset name.", "Validation Error",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            DialogResult = true;
            Close();
        }

        private void CancelButton_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
