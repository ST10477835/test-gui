using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace testui
{
    public partial class ChatPage : Page
    {
        public ChatPage()
        {
            InitializeComponent();
            AddStatusMessage("Connection established.");
            AddBotMessage("Hello! How can I help?");
        }

        private void AddBotMessage(string text)
        {
            Border bubble = new Border
            {
                Background = Brushes.White,
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(12),
                Margin = new Thickness(10),
                MaxWidth = 400,
                HorizontalAlignment = HorizontalAlignment.Left,
                Child = new TextBlock
                {
                    Text = text,
                    TextWrapping = TextWrapping.Wrap
                }
            };

            MessagesPanel.Children.Add(bubble);
        }

        private void AddUserMessage(string text)
        {
            Border bubble = new Border
            {
                Background = Brushes.LightBlue,
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(12),
                Margin = new Thickness(10),
                MaxWidth = 400,
                HorizontalAlignment = HorizontalAlignment.Right,
                Child = new TextBlock
                {
                    Text = text,
                    TextWrapping = TextWrapping.Wrap
                }
            };

            MessagesPanel.Children.Add(bubble);
        }

        private void SendButton_Click(object sender, RoutedEventArgs e)
        {
            string message = MessageInput.Text.Trim();

            if (string.IsNullOrEmpty(message))
                return;

            AddUserMessage(message);

            MessageInput.Clear();

            // Temporary bot response
            AddBotMessage("You said: " + message);
        }
        private void AddStatusMessage(string text)
        {
            Border statusBubble = new Border
            {
                Background = Brushes.Transparent,
                Padding = new Thickness(6, 2, 6, 2),
                Margin = new Thickness(10, 8, 10, 8),
                HorizontalAlignment = HorizontalAlignment.Center,
                Child = new TextBlock
                {
                    Text = text,
                    FontSize = 11,
                    Foreground = Brushes.Gray,
                    TextAlignment = TextAlignment.Center
                }
            };

            MessagesPanel.Children.Add(statusBubble);
        }
    }
}