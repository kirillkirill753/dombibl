using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using bibl.dombiblDataSetTableAdapters;

namespace bibl
{
    public partial class udalenie : Window
    {
        private string nazvanieTablici;
        private Dictionary<string, TextBox> polya = new Dictionary<string, TextBox>();

        public udalenie(string tablica)
        {
            InitializeComponent();
            nazvanieTablici = tablica;
            tbNazvanie.Text = $"Удалить из {tablica}";
            SozdatPolya();
        }

        private void SozdatPolya()
        {
            switch (nazvanieTablici)
            {
                case "Авторы":
                    DobavitPole("ID автора");
                    break;

                case "Жанры":
                    DobavitPole("ID жанра");
                    break;

                case "Книги":
                    DobavitPole("ID книги");
                    break;

                case "Выдачи":
                    DobavitPole("ID выдачи");
                    break;

                case "Пользователи":
                    DobavitPole("ID пользователя");
                    break;
            }
        }

        private void DobavitPole(string nazvanie)
        {
            var textBlock = new TextBlock { Text = nazvanie, Margin = new Thickness(0, 5, 0, 2) };
            var textBox = new TextBox { Margin = new Thickness(0, 0, 0, 10) };

            panelVvoda.Children.Insert(panelVvoda.Children.Count - 1, textBlock);
            panelVvoda.Children.Insert(panelVvoda.Children.Count - 1, textBox);
            polya.Add(nazvanie, textBox);
        }

        private void Udalit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                int id = int.Parse(polya.Values.First().Text);

                switch (nazvanieTablici)
                {
                    case "Авторы":
                        new authorsTableAdapter().DeleteQuery(id);
                        break;

                    case "Жанры":
                        new genresTableAdapter().DeleteQuery(id);
                        break;

                    case "Книги":
                        new itemsTableAdapter().DeleteQuery(id);
                        break;

                    case "Выдачи":
                        new loansTableAdapter().DeleteQuery(id);
                        break;

                    case "Пользователи":
                        new usersTableAdapter().DeleteQuery(id);
                        break;
                }

                this.Close();
                MessageBox.Show("Данные успешно удалены!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }
    }
}