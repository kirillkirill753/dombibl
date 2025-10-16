using System.Windows;

namespace bibl
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Vhod_Click(object sender, RoutedEventArgs e)
        {
            new vhod().Show();
            this.Close();
        }
    }
}