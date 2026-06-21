using System.Configuration;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace testui
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            MessageBox.Show("Loading page");

            MainFrame.Navigate(new ChatPage());
        }

        private void Navigation_Click(object sender, RoutedEventArgs e)
        {
            var button = (RadioButton)sender;

            switch (button.Tag)
            {
                case "Chat":
                    MainFrame.Navigate(new ChatPage());
                    break;

                case "Activities":
                    MainFrame.Navigate(new ActivitiesPage());
                    break;

                case "Settings":
                    MainFrame.Navigate(new SettingsPage());
                    break;
            }
        }
    }
}