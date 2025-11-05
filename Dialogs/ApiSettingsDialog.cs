using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace EloRankingSystem
{
    public class ApiSettingsDialog : Window
    {
        private readonly TextBox apiKeyTextBox = new();
        private readonly TextBox cxIdTextBox = new();
        private readonly Button okButton = new();
        private readonly Button cancelButton = new();

        public string? ApiKey => string.IsNullOrWhiteSpace(apiKeyTextBox.Text) ? null : apiKeyTextBox.Text;
        public string? CxId => string.IsNullOrWhiteSpace(cxIdTextBox.Text) ? null : cxIdTextBox.Text;

        public ApiSettingsDialog(string? currentApiKey, string? currentCxId)
        {
            Title = "API Configuration";
            Width = 500;
            Height = 280;
            WindowStartupLocation = WindowStartupLocation.CenterOwner;
            ResizeMode = ResizeMode.NoResize;
            
            // Apply theme dynamically
            SetResourceReference(BackgroundProperty, "PanelBrush");

            var grid = new Grid { Margin = new Thickness(20) };
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            grid.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            grid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            // API Key
            var apiKeyLabel = new TextBlock
            {
                Text = "Google Custom Search API Key:",
                Margin = new Thickness(0, 0, 0, 5)
            };
            apiKeyLabel.SetResourceReference(TextBlock.ForegroundProperty, "TextBrush");
            Grid.SetRow(apiKeyLabel, 0);
            grid.Children.Add(apiKeyLabel);

            apiKeyTextBox.Text = currentApiKey ?? "";
            apiKeyTextBox.Margin = new Thickness(0, 0, 0, 15);
            Grid.SetRow(apiKeyTextBox, 1);
            grid.Children.Add(apiKeyTextBox);

            // CX ID
            var cxIdLabel = new TextBlock
            {
                Text = "Google Custom Search CX ID:",
                Margin = new Thickness(0, 0, 0, 5)
            };
            cxIdLabel.SetResourceReference(TextBlock.ForegroundProperty, "TextBrush");
            Grid.SetRow(cxIdLabel, 2);
            grid.Children.Add(cxIdLabel);

            cxIdTextBox.Text = currentCxId ?? "";
            cxIdTextBox.Margin = new Thickness(0, 0, 0, 15);
            Grid.SetRow(cxIdTextBox, 3);
            grid.Children.Add(cxIdTextBox);

            // Info text
            var infoText = new TextBlock
            {
                Text = "To enable image downloads, you need to:\n" +
                       "1. Create a Google Custom Search API key\n" +
                       "2. Create a Custom Search Engine (CX ID)\n" +
                       "3. Enter both credentials above",
                Margin = new Thickness(0, 0, 0, 15),
                TextWrapping = TextWrapping.Wrap,
                Opacity = 0.7
            };
            infoText.SetResourceReference(TextBlock.ForegroundProperty, "TextBrush");
            Grid.SetRow(infoText, 4);
            grid.Children.Add(infoText);

            // Buttons
            var buttonPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right
            };

            okButton.Content = "Save";
            okButton.Width = 80;
            okButton.Margin = new Thickness(0, 0, 10, 0);
            okButton.Click += OkButton_Click;
            buttonPanel.Children.Add(okButton);

            cancelButton.Content = "Cancel";
            cancelButton.Width = 80;
            cancelButton.Click += CancelButton_Click;
            buttonPanel.Children.Add(cancelButton);

            Grid.SetRow(buttonPanel, 5);
            grid.Children.Add(buttonPanel);

            Content = grid;

            apiKeyTextBox.Focus();
        }

        private void OkButton_Click(object sender, RoutedEventArgs e)
        {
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
