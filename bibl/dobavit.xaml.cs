using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using bibl.dombiblDataSetTableAdapters;
using Microsoft.Win32;
using System.IO;
using System.Linq;

namespace bibl
{
    public partial class dobavit : Window
    {
        private string nazvanieTablici;
        private Dictionary<string, object> polya = new Dictionary<string, object>();
        private string selectedPdfPath = null;
        private byte[] coverImage = null;
        private string booksPdfFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "bookspdf");

        public dobavit(string tablica)
        {
            InitializeComponent();
            nazvanieTablici = tablica;
            tbNazvanie.Text = $"Добавить в {tablica}";

            if (!Directory.Exists(booksPdfFolder))
            {
                Directory.CreateDirectory(booksPdfFolder);
            }

            SozdatPolya();
        }

        private void SozdatPolya()
        {
            switch (nazvanieTablici)
            {
                case "Авторы":
                    DobavitPole("ID автора", "TextBox");
                    DobavitPole("Имя", "TextBox");
                    DobavitPole("Фамилия", "TextBox");
                    DobavitPole("Дата рождения (гггг-мм-дд)", "TextBox");
                    DobavitPole("Национальность", "TextBox");
                    break;

                case "Жанры":
                    DobavitPole("ID жанра", "TextBox");
                    DobavitPole("Название жанра", "TextBox");
                    break;

                case "Книги":
                    DobavitPole("ID книги", "TextBox");
                    DobavitPole("Название", "TextBox");
                    DobavitPole("ID автора", "TextBox");
                    DobavitPole("ID жанра", "TextBox");
                    DobavitPole("Год издания", "TextBox");
                    DobavitPole("Тип (Книга/Журнал)", "TextBox");
                    DobavitPole("Статус", "TextBox");
                    DobavitPole("Описание", "TextBox");
                    DobavitPole("Рейтинг", "TextBox");
                    DobavitPole("PDF файл", "FileButton");
                    DobavitPole("Обложка", "ImageButton");
                    break;

                case "Выдачи":
                    DobavitPole("ID выдачи", "TextBox");
                    DobavitPole("ID книги", "TextBox");
                    DobavitPole("ID пользователя", "TextBox");
                    DobavitPole("Дата выдачи (гггг-мм-дд)", "TextBox");
                    DobavitPole("Дата возврата (гггг-мм-дд)", "TextBox");
                    break;

                case "Пользователи":
                    DobavitPole("ID пользователя", "TextBox");
                    DobavitPole("Имя", "TextBox");
                    DobavitPole("Фамилия", "TextBox");
                    DobavitPole("Email", "TextBox");
                    DobavitPole("Телефон", "TextBox");
                    DobavitPole("Роль (admin/user)", "TextBox");
                    DobavitPole("Пароль", "TextBox");
                    break;
            }
        }

        private void DobavitPole(string nazvanie, string tip)
        {
            var textBlock = new TextBlock { Text = nazvanie, Margin = new Thickness(0, 5, 0, 2) };

            if (tip == "TextBox")
            {
                var textBox = new TextBox { Margin = new Thickness(0, 0, 0, 10) };
                panelVvoda.Children.Insert(panelVvoda.Children.Count - 1, textBlock);
                panelVvoda.Children.Insert(panelVvoda.Children.Count - 1, textBox);
                polya.Add(nazvanie, textBox);
            }
            else if (tip == "FileButton")
            {
                var button = new Button { Content = "Выбрать PDF", Margin = new Thickness(0, 0, 0, 10) };
                button.Click += (s, e) => {
                    OpenFileDialog openFileDialog = new OpenFileDialog();
                    openFileDialog.Filter = "PDF files (*.pdf)|*.pdf";
                    if (openFileDialog.ShowDialog() == true)
                    {
                        selectedPdfPath = openFileDialog.FileName;
                        button.Content = "PDF выбран";
                    }
                };
                panelVvoda.Children.Insert(panelVvoda.Children.Count - 1, textBlock);
                panelVvoda.Children.Insert(panelVvoda.Children.Count - 1, button);
                polya.Add(nazvanie, button);
            }
            else if (tip == "ImageButton")
            {
                var button = new Button { Content = "Выбрать обложку", Margin = new Thickness(0, 0, 0, 10) };
                button.Click += (s, e) => {
                    OpenFileDialog openFileDialog = new OpenFileDialog();
                    openFileDialog.Filter = "Image files (*.png;*.jpg;*.jpeg)|*.png;*.jpg;*.jpeg";
                    if (openFileDialog.ShowDialog() == true)
                    {
                        coverImage = File.ReadAllBytes(openFileDialog.FileName);
                        button.Content = "Обложка загружена";
                    }
                };
                panelVvoda.Children.Insert(panelVvoda.Children.Count - 1, textBlock);
                panelVvoda.Children.Insert(panelVvoda.Children.Count - 1, button);
                polya.Add(nazvanie, button);
            }
        }

        private void Dobavit_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                switch (nazvanieTablici)
                {
                    case "Авторы":
                        new authorsTableAdapter().Insert(
                            authorid: int.Parse(((TextBox)polya["ID автора"]).Text),
                            name: ((TextBox)polya["Имя"]).Text,
                            surname: ((TextBox)polya["Фамилия"]).Text,
                            birthdate: DateTime.Parse(((TextBox)polya["Дата рождения (гггг-мм-дд)"]).Text),
                            nationality: ((TextBox)polya["Национальность"]).Text);
                        break;

                    case "Жанры":
                        new genresTableAdapter().Insert(
                            genreid: int.Parse(((TextBox)polya["ID жанра"]).Text),
                            genrename: ((TextBox)polya["Название жанра"]).Text);
                        break;

                    case "Книги":
                        DateTime godIzdaniya;
                        if (!DateTime.TryParseExact(
                            ((TextBox)polya["Год издания"]).Text,
                            "yyyy",
                            CultureInfo.InvariantCulture,
                            DateTimeStyles.None,
                            out godIzdaniya))
                        {
                            MessageBox.Show("Некорректный год издания! Используйте формат: гггг");
                            return;
                        }

                        int bookId = int.Parse(((TextBox)polya["ID книги"]).Text);
                        string pdfFilePath = null;

                        if (!string.IsNullOrEmpty(selectedPdfPath))
                        {
                            string fileName = $"book_{bookId}_{DateTime.Now:yyyyMMddHHmmss}.pdf";
                            pdfFilePath = Path.Combine(booksPdfFolder, fileName);
                            File.Copy(selectedPdfPath, pdfFilePath, true);
                        }

                        InsertBookWithPdfPath(
                            bookId,
                            ((TextBox)polya["Название"]).Text,
                            int.Parse(((TextBox)polya["ID автора"]).Text),
                            int.Parse(((TextBox)polya["ID жанра"]).Text),
                            godIzdaniya,
                            ((TextBox)polya["Тип (Книга/Журнал)"]).Text,
                            ((TextBox)polya["Статус"]).Text,
                            ((TextBox)polya["Описание"]).Text,
                            coverImage,
                            pdfFilePath,
                            null
                        );
                        break;

                    case "Выдачи":
                        DateTime? returndate = null;
                        string dateText = ((TextBox)polya["Дата возврата (гггг-мм-дд)"]).Text;
                        if (!string.IsNullOrEmpty(dateText))
                        {
                            returndate = DateTime.Parse(dateText);
                        }

                        new loansTableAdapter().Insert(
                            loanid: int.Parse(((TextBox)polya["ID выдачи"]).Text),
                            itemid: int.Parse(((TextBox)polya["ID книги"]).Text),
                            userid: int.Parse(((TextBox)polya["ID пользователя"]).Text),
                            loandate: DateTime.Parse(((TextBox)polya["Дата выдачи (гггг-мм-дд)"]).Text),
                            returndate: returndate);
                        break;

                    case "Пользователи":
                        new usersTableAdapter().Insert(
                            userid: int.Parse(((TextBox)polya["ID пользователя"]).Text),
                            name: ((TextBox)polya["Имя"]).Text,
                            surname: ((TextBox)polya["Фамилия"]).Text,
                            email: ((TextBox)polya["Email"]).Text,
                            phone: ((TextBox)polya["Телефон"]).Text,
                            role: ((TextBox)polya["Роль (admin/user)"]).Text,
                            password: ((TextBox)polya["Пароль"]).Text);
                        break;
                }
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }

        private void InsertBookWithPdfPath(int itemid, string title, int authorid, int genreid,
                                         DateTime publishyear, string itemtype, string status,
                                         string description, byte[] cover_image, string pdf_path,
                                         decimal? average_rating)
        {
            string connectionString = "Server=localhost;Database=dombibl;Integrated Security=True;";

            using (var connection = new System.Data.SqlClient.SqlConnection(connectionString))
            {
                connection.Open();
                string query = @"
                    INSERT INTO items 
                    (itemid, title, authorid, genreid, publishyear, itemtype, status, 
                     description, cover_image, pdf_path, average_rating)
                    VALUES 
                    (@itemid, @title, @authorid, @genreid, @publishyear, @itemtype, @status, 
                     @description, @cover_image, @pdf_path, @average_rating)";

                using (var command = new System.Data.SqlClient.SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@itemid", itemid);
                    command.Parameters.AddWithValue("@title", title);
                    command.Parameters.AddWithValue("@authorid", authorid);
                    command.Parameters.AddWithValue("@genreid", genreid);
                    command.Parameters.AddWithValue("@publishyear", publishyear);
                    command.Parameters.AddWithValue("@itemtype", itemtype);
                    command.Parameters.AddWithValue("@status", status);
                    command.Parameters.AddWithValue("@description", description ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@cover_image", cover_image ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@pdf_path", pdf_path ?? (object)DBNull.Value);
                    command.Parameters.AddWithValue("@average_rating", average_rating ?? (object)DBNull.Value);

                    command.ExecuteNonQuery();
                }
            }
        }
    }
}