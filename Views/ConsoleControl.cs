using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace EloRankingSystem.Views
{
    public class ConsoleControl : Grid
    {
        private readonly TextBox consoleTextBox = new();
        private readonly ScrollViewer scrollViewer = new();

        public ConsoleControl()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            // Console text box
            consoleTextBox.IsReadOnly = true;
            consoleTextBox.FontFamily = new FontFamily("Consolas, Courier New");
            consoleTextBox.FontSize = 12;
            consoleTextBox.Background = (Brush)Application.Current.MainWindow.FindResource("BackgroundBrush");
            consoleTextBox.Foreground = (Brush)Application.Current.MainWindow.FindResource("TextBrush");
            consoleTextBox.BorderThickness = new Thickness(0);
            consoleTextBox.VerticalScrollBarVisibility = ScrollBarVisibility.Auto;
            consoleTextBox.HorizontalScrollBarVisibility = ScrollBarVisibility.Auto;
            consoleTextBox.AcceptsReturn = true;
            consoleTextBox.TextWrapping = TextWrapping.NoWrap;
            consoleTextBox.Padding = new Thickness(10);

            Children.Add(consoleTextBox);

            // Initial message
            AppendText("=== Elo Ranking System Console ===\n");
            AppendText("Application started.\n\n");
        }

        public void AppendText(string? text)
        {
            if (string.IsNullOrEmpty(text))
                return;

            Dispatcher.Invoke(() =>
            {
                consoleTextBox.AppendText(text);
                consoleTextBox.ScrollToEnd();

                // Limit console size to prevent memory issues
                if (consoleTextBox.Text.Length > 100000)
                {
                    consoleTextBox.Text = consoleTextBox.Text.Substring(consoleTextBox.Text.Length - 50000);
                }
            });
        }

        public void Clear()
        {
            Dispatcher.Invoke(() =>
            {
                consoleTextBox.Clear();
                AppendText("=== Console Cleared ===\n");
            });
        }

        public void UpdateTheme()
        {
            // Force refresh of brush resources
            var bgBrush = (Brush)Application.Current.MainWindow.FindResource("BackgroundBrush");
            var textBrush = (Brush)Application.Current.MainWindow.FindResource("TextBrush");
            
            consoleTextBox.Background = bgBrush;
            consoleTextBox.Foreground = textBrush;
        }
    }
}
