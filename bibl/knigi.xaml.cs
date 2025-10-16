using System.Windows;
using System.Windows.Controls;
using bibl.dombiblDataSetTableAdapters;
using System.IO;

namespace bibl
{
    public partial class knigi : Window
    {
        private authorsTableAdapter authorsAdapter = new authorsTableAdapter();
        private genresTableAdapter genresAdapter = new genresTableAdapter();
        private itemsTableAdapter itemsAdapter = new itemsTableAdapter();
        private loansTableAdapter loansAdapter = new loansTableAdapter();
        private usersTableAdapter usersAdapter = new usersTableAdapter();

        public knigi()
        {
            InitializeComponent();
            ZagruzitDanue();
        }

        private void ZagruzitDanue()
        {
            dgAuthors.ItemsSource = authorsAdapter.GetData();
            dgGenres.ItemsSource = genresAdapter.GetData();
            dgItems.ItemsSource = itemsAdapter.GetData();
            dgLoans.ItemsSource = loansAdapter.GetData();
            dgUsers.ItemsSource = usersAdapter.GetData();
        }

        private void DobavitDanue_Click(object sender, RoutedEventArgs e)
        {
            if (TabControl.SelectedItem is TabItem selectedTab)
            {
                string tablica = selectedTab.Header.ToString();
                var oknoDobavit = new dobavit(tablica);
                oknoDobavit.ShowDialog();
                ZagruzitDanue();
            }
        }

        private void UdalitDanue_Click(object sender, RoutedEventArgs e)
        {
            if (TabControl.SelectedItem is TabItem selectedTab)
            {
                string tablica = selectedTab.Header.ToString();
                var oknoUdalit = new udalenie(tablica);
                oknoUdalit.ShowDialog();
                ZagruzitDanue();
            }
        }

        private void Redaktirovat_Click(object sender, RoutedEventArgs e)
        {
            if (TabControl.SelectedItem is TabItem selectedTab)
            {
                string tablica = selectedTab.Header.ToString();
                var oknoRedakt = new redactirovat(tablica);
                oknoRedakt.ShowDialog();
                ZagruzitDanue();
            }
        }

        private void Poisk_Click(object sender, RoutedEventArgs e)
        {
            if (TabControl.SelectedItem is TabItem selectedTab)
            {
                string tablica = selectedTab.Header.ToString();
                var oknoPoisk = new poisk(tablica);
                oknoPoisk.ShowDialog();
            }
        }
    }
}