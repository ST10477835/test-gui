using System.Threading.Tasks;
using System.Windows;

namespace testui
{
    public partial class LoadingWindow : Window
    {
        public LoadingWindow()
        {
            InitializeComponent();

            Loaded += LoadingWindow_Loaded;
        }

        private async void LoadingWindow_Loaded(object sender, RoutedEventArgs e)
        {
            // simulate loading work
            await Task.Delay(2000);

            MainWindow main = new MainWindow();
            main.Show();

            this.Close();
        }
    }
}