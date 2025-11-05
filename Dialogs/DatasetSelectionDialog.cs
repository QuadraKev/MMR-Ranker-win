using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace EloRankingSystem
{
    public class DatasetSelectionDialog : Window
    {
        private readonly ListBox datasetListBox = new();
        private readonly Button okButton = new();
        private readonly Button cancelButton = new();

        public string? SelectedDataset { get; private set; }

        public DatasetSelectionDialog(List<string> datasets)
        {
            Title = "Select Dataset";
            Width = 400;
            Height = 350;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            ResizeMode = ResizeMode.NoResize;
            
            // Apply theme dynamically
            SetResourceReference(BackgroundProperty, "PanelBrush");

            var grid = new Grid { Margin = new Thickness(20) };
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            // Label
            var label = new TextBlock
            {
                Text = "Available Datasets:",
                Margin = new Thickness(0, 0, 0, 10),
                FontSize = 14
            };
            label.SetResourceReference(TextBlock.ForegroundProperty, "TextBrush");
            Grid.SetRow(label, 0);
            grid.Children.Add(label);

            // List box
            datasetListBox.Margin = new Thickness(0, 0, 0, 15);
            datasetListBox.ItemsSource = datasets;
            datasetListBox.MouseDoubleClick += (s, e) => OkButton_Click(s, e);
            Grid.SetRow(datasetListBox, 1);
            grid.Children.Add(datasetListBox);

            // Buttons
            var buttonPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right
            };

            okButton.Content = "Select";
            okButton.Width = 80;
            okButton.Margin = new Thickness(0, 0, 10, 0);
            okButton.Click += OkButton_Click;
            buttonPanel.Children.Add(okButton);

            cancelButton.Content = "Cancel";
            cancelButton.Width = 80;
            cancelButton.Click += CancelButton_Click;
            buttonPanel.Children.Add(cancelButton);

            Grid.SetRow(buttonPanel, 2);
            grid.Children.Add(buttonPanel);

            Content = grid;

            if (datasets.Count > 0)
            {
                datasetListBox.SelectedIndex = 0;
            }
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
            SelectedDataset = datasetListBox.SelectedItem as string;

            if (string.IsNullOrEmpty(SelectedDataset))
            {
                MessageBox.Show("Please select a dataset.", "Validation Error",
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
