using System;
using System.Collections.Generic;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using bibl.dombiblDataSetTableAdapters;

namespace bibl
{
    public partial class redactirovat : Window
    {
        private string nazvanieTablici;
        private DataRow row;
        private Dictionary<string, TextBox> polya = new Dictionary<string, TextBox>();

        public redactirovat(string tablica)
        {
            InitializeComponent();
            nazvanieTablici = tablica;
        }

        private void Zagruzit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int id = int.Parse(tbID.Text);
                DataTable table = GetTable();
                DataRow[] rows = table.Select($"{GetIdColumnName()} = {id}");

                if (rows.Length == 0)
                {
                    MessageBox.Show("Запись не найдена!");
                    return;
                }

                row = rows[0];
                SozdatPolya();
                ZapolnitPolya();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void SozdatPolya()
        {
            panelPolya.Children.Clear();
            polya.Clear();

            foreach (DataColumn column in row.Table.Columns)
            {
                if (column.ColumnName == GetIdColumnName()) continue;

                var textBlock = new TextBlock { Text = column.ColumnName, Margin = new Thickness(0, 5, 0, 2) };
                var textBox = new TextBox { Margin = new Thickness(0, 0, 0, 10) };

                panelPolya.Children.Add(textBlock);
                panelPolya.Children.Add(textBox);
                polya.Add(column.ColumnName, textBox);
            }
        }

        private void ZapolnitPolya()
        {
            foreach (var pair in polya)
            {
                pair.Value.Text = row[pair.Key].ToString();
            }
        }

        private void Sohranit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                foreach (var pair in polya)
                {
                    row[pair.Key] = pair.Value.Text;
                }

                switch (nazvanieTablici)
                {
                    case "Авторы":
                        new authorsTableAdapter().Update(row);
                        break;
                    case "Жанры":
                        new genresTableAdapter().Update(row);
                        break;
                    case "Книги":
                        new itemsTableAdapter().Update(row);
                        break;
                    case "Выдачи":
                        new loansTableAdapter().Update(row);
                        break;
                    case "Пользователи":
                        new usersTableAdapter().Update(row);
                        break;
                }

                MessageBox.Show("Данные обновлены!");
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private DataTable GetTable()
        {
            switch (nazvanieTablici)
            {
                case "Авторы": return new authorsTableAdapter().GetData();
                case "Жанры": return new genresTableAdapter().GetData();
                case "Книги": return new itemsTableAdapter().GetData();
                case "Выдачи": return new loansTableAdapter().GetData();
                case "Пользователи": return new usersTableAdapter().GetData();
                default: throw new Exception("Неизвестная таблица");
            }
        }

        private string GetIdColumnName()
        {
            switch (nazvanieTablici)
            {
                case "Авторы": return "authorid";
                case "Жанры": return "genreid";
                case "Книги": return "itemid";
                case "Выдачи": return "loanid";
                case "Пользователи": return "userid";
                default: throw new Exception("Неизвестная таблица");
            }
        }
    }
}