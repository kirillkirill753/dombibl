using System;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using bibl.dombiblDataSetTableAdapters;

namespace bibl
{
    public partial class poisk : Window
    {
        private string nazvanieTablici;

        private authorsTableAdapter authorsAdapter = new authorsTableAdapter();
        private genresTableAdapter genresAdapter = new genresTableAdapter();
        private itemsTableAdapter itemsAdapter = new itemsTableAdapter();
        private loansTableAdapter loansAdapter = new loansTableAdapter();
        private usersTableAdapter usersAdapter = new usersTableAdapter();

        public poisk(string tablica)
        {
            InitializeComponent();
            nazvanieTablici = tablica;
            Title = $"Лысьвенская библиотека - Поиск: {tablica}";
        }

        private void Naiti_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (!int.TryParse(tbID.Text, out int id))
                {
                    MessageBox.Show("Введите числовой ID!");
                    return;
                }

                panelRezultatov.Children.Clear();

                switch (nazvanieTablici)
                {
                    case "Пользователи":
                        PoiskPolzovatelya(id);
                        break;
                    case "Книги":
                        PoiskKnigi(id);
                        break;
                    case "Авторы":
                        PoiskAvtora(id);
                        break;
                    case "Выдачи":
                        PoiskVydachi(id);
                        break;
                    case "Жанры":
                        PoiskZhanra(id);
                        break;
                    default:
                        MessageBox.Show("Для этой таблицы поиск не реализован");
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private DataTable FiltrPoID(DataTable table, string idColumn, int id)
        {
            DataRow[] rows = table.Select($"{idColumn} = {id}");
            return rows.Length > 0 ? rows.CopyToDataTable() : new DataTable();
        }

        private void PoiskPolzovatelya(int userid)
        {
            var userData = FiltrPoID(usersAdapter.GetData(), "userid", userid);
            DobavitTablicu("Данные пользователя", userData);
            var loansData = FiltrPoID(loansAdapter.GetData(), "userid", userid);
            DobavitTablicu("История выдач", loansData);
        }

        private void PoiskKnigi(int itemid)
        {
            var itemData = FiltrPoID(itemsAdapter.GetData(), "itemid", itemid);
            DobavitTablicu("Информация о книге", itemData);

            if (itemData.Rows.Count > 0)
            {
                int authorid = Convert.ToInt32(itemData.Rows[0]["authorid"]);
                var authorData = FiltrPoID(authorsAdapter.GetData(), "authorid", authorid);
                DobavitTablicu("Автор книги", authorData);
            }

            var loansData = FiltrPoID(loansAdapter.GetData(), "itemid", itemid);
            DobavitTablicu("История выдач", loansData);
        }

        private void PoiskAvtora(int authorid)
        {
            var authorData = FiltrPoID(authorsAdapter.GetData(), "authorid", authorid);
            DobavitTablicu("Данные автора", authorData);
            var booksData = FiltrPoID(itemsAdapter.GetData(), "authorid", authorid);
            DobavitTablicu("Книги автора", booksData);
        }

        private void PoiskVydachi(int loanid)
        {
            var loanData = FiltrPoID(loansAdapter.GetData(), "loanid", loanid);
            DobavitTablicu("Данные выдачи", loanData);

            if (loanData.Rows.Count > 0)
            {
                int itemid = Convert.ToInt32(loanData.Rows[0]["itemid"]);
                var itemData = FiltrPoID(itemsAdapter.GetData(), "itemid", itemid);
                DobavitTablicu("Информация о книге", itemData);
            }

            if (loanData.Rows.Count > 0)
            {
                int userid = Convert.ToInt32(loanData.Rows[0]["userid"]);
                var userData = FiltrPoID(usersAdapter.GetData(), "userid", userid);
                DobavitTablicu("Данные пользователя", userData);
            }
        }

        private void PoiskZhanra(int genreid)
        {
            var genreData = FiltrPoID(genresAdapter.GetData(), "genreid", genreid);
            DobavitTablicu("Данные жанра", genreData);
            var booksData = FiltrPoID(itemsAdapter.GetData(), "genreid", genreid);
            DobavitTablicu("Книги жанра", booksData);
        }

        private void DobavitTablicu(string zagolovok, DataTable data)
        {
            if (data.Rows.Count == 0)
            {
                DobavitTextBlock($"Нет данных для '{zagolovok}'");
                return;
            }

            var border = new Border();
            var stackPanel = new StackPanel();

            var textBlock = new TextBlock
            {
                Text = zagolovok,
                Style = (Style)FindResource("ResultHeaderStyle")
            };

            var dg = new DataGrid
            {
                ItemsSource = data.DefaultView,
                AutoGenerateColumns = true
            };

            stackPanel.Children.Add(textBlock);
            stackPanel.Children.Add(dg);
            border.Child = stackPanel;

            panelRezultatov.Children.Add(border);
        }

        private void DobavitTextBlock(string text)
        {
            var textBlock = new TextBlock
            {
                Text = text,
                Style = (Style)FindResource("NoDataTextStyle")
            };

            panelRezultatov.Children.Add(textBlock);
        }
    }
}