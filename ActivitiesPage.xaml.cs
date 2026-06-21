using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace testui
{
    public partial class ActivitiesPage : Page
    {
        public ActivitiesPage()
        {
            InitializeComponent();

            // sample data
            AddActivity("Study Networking",
                        "Revise TCP/IP and subnetting",
                        "Today 18:00");
        }

        private void AddActivity(string title, string description, string reminder)
        {
            Border card = new Border
            {
                Background = Brushes.White,
                CornerRadius = new CornerRadius(12),
                Padding = new Thickness(12),
                Margin = new Thickness(0, 0, 0, 10),
                BorderBrush = new SolidColorBrush(Color.FromRgb(230, 232, 236)),
                BorderThickness = new Thickness(1)
            };

            Grid layout = new Grid();
            layout.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            layout.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            layout.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            // TITLE
            TextBlock titleBlock = new TextBlock
            {
                Text = title,
                FontSize = 16,
                FontWeight = FontWeights.Bold,
                Foreground = new SolidColorBrush(Color.FromRgb(27, 29, 35))
            };

            // DESCRIPTION
            TextBlock descBlock = new TextBlock
            {
                Text = description,
                FontSize = 13,
                Margin = new Thickness(0, 4, 0, 0),
                Foreground = Brushes.Gray,
                TextWrapping = TextWrapping.Wrap
            };

            // REMINDER
            TextBlock timeBlock = new TextBlock
            {
                Text = "⏰ " + reminder,
                FontSize = 12,
                Margin = new Thickness(0, 6, 0, 10),
                Foreground = Brushes.DimGray
            };

            // BUTTON ROW
            StackPanel buttonRow = new StackPanel
            {
                Orientation = Orientation.Horizontal,
                HorizontalAlignment = HorizontalAlignment.Right
            };

            Button editBtn = new Button
            {
                Content = "Edit",
                Width = 70,
                Margin = new Thickness(0, 0, 8, 0),
                Background = new SolidColorBrush(Color.FromRgb(91, 140, 255)),
                Foreground = Brushes.White,
                BorderThickness = new Thickness(0),
                Cursor = System.Windows.Input.Cursors.Hand
            };

            Button deleteBtn = new Button
            {
                Content = "Delete",
                Width = 70,
                Background = new SolidColorBrush(Color.FromRgb(220, 60, 60)),
                Foreground = Brushes.White,
                BorderThickness = new Thickness(0),
                Cursor = System.Windows.Input.Cursors.Hand
            };

            buttonRow.Children.Add(editBtn);
            buttonRow.Children.Add(deleteBtn);

            // assemble
            layout.Children.Add(titleBlock);
            Grid.SetRow(titleBlock, 0);

            layout.Children.Add(descBlock);
            Grid.SetRow(descBlock, 1);

            layout.Children.Add(timeBlock);
            Grid.SetRow(timeBlock, 2);

            layout.Children.Add(buttonRow);
            Grid.SetRow(buttonRow, 2);

            card.Child = layout;

            ActivitiesPanel.Children.Add(card);
        }
    }
}