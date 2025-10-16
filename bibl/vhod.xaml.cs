using System.Linq;
using System.Windows;
using bibl.dombiblDataSetTableAdapters;

namespace bibl
{
    public partial class vhod : Window
    {
        private usersTableAdapter adapter = new usersTableAdapter();

        public vhod()
        {
            InitializeComponent();
        }

        private void Avtorizacia_Click(object sender, RoutedEventArgs e)
        {
            var user = adapter.GetData().FirstOrDefault(x =>
                x.email == tbEmail.Text &&
                x.password == pbPassword.Password);

            if (user != null)
            {
                if (user.role == "admin")
                    new knigi().Show();
                else
                    new knigiuser(user.email).Show();
                this.Close();
            }
            else MessageBox.Show("Неверные данные");
        }
    }
}