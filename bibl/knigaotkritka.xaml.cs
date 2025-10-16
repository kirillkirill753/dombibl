using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Input;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.IO;
using System.Linq;

namespace bibl
{
    public partial class knigaotkritka : Window, INotifyPropertyChanged
    {
        private Book _currentBook;
        private int _userId;
        private List<Review> _reviews;
        private const string connectionString = "Server=localhost;Database=dombibl;Integrated Security=True;";

        public event PropertyChangedEventHandler PropertyChanged;

        public knigaotkritka(Book book, int userId)
        {
            InitializeComponent();
            DataContext = this;
            _currentBook = book;
            _userId = userId;

            LoadReviews();
        }

        public Book CurrentBook
        {
            get => _currentBook;
            set
            {
                _currentBook = value;
                OnPropertyChanged();
            }
        }

        public List<Review> Reviews
        {
            get => _reviews;
            set
            {
                _reviews = value;
                OnPropertyChanged();
            }
        }

        public string BorrowReturnButtonText => CurrentBook.UserHasBook ? "Вернуть" : "Взять";

        private void LoadReviews()
        {
            Reviews = GetReviews(CurrentBook.Id);
        }

        private List<Review> GetReviews(int bookId)
        {
            var reviews = new List<Review>();

            string query = @"
                SELECT r.rating, r.comment, r.created_date, 
                       u.name + ' ' + u.surname as user_name
                FROM dbo.reviews r
                JOIN dbo.users u ON r.user_id = u.userid
                WHERE r.item_id = @itemid
                ORDER BY r.created_date DESC";

            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    var command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@itemid", bookId);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            try
                            {
                                var review = new Review
                                {
                                    Rating = SafeGetDecimal(reader, "rating"),
                                    Comment = SafeGetString(reader, "comment"),
                                    CreatedDate = SafeGetDateTime(reader, "created_date"),
                                    UserName = SafeGetString(reader, "user_name")
                                };

                                reviews.Add(review);
                            }
                            catch
                            {
                                continue;
                            }
                        }
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Ошибка базы данных: {ex.Message}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }

            return reviews;
        }

        private decimal SafeGetDecimal(SqlDataReader reader, string columnName)
        {
            try
            {
                int ordinal = reader.GetOrdinal(columnName);
                return reader.IsDBNull(ordinal) ? 0 : Convert.ToDecimal(reader[columnName]);
            }
            catch
            {
                return 0;
            }
        }

        private string SafeGetString(SqlDataReader reader, string columnName)
        {
            try
            {
                int ordinal = reader.GetOrdinal(columnName);
                return reader.IsDBNull(ordinal) ? string.Empty : Convert.ToString(reader[columnName]);
            }
            catch
            {
                return string.Empty;
            }
        }

        private DateTime SafeGetDateTime(SqlDataReader reader, string columnName)
        {
            try
            {
                int ordinal = reader.GetOrdinal(columnName);
                return reader.IsDBNull(ordinal) ? DateTime.MinValue : Convert.ToDateTime(reader[columnName]);
            }
            catch
            {
                return DateTime.MinValue;
            }
        }

        private void BorrowReturnButton_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentBook.UserHasBook)
            {
                ReturnBook(CurrentBook.Id);
            }
            else
            {
                BorrowBook(CurrentBook.Id);
            }

            CurrentBook.UserHasBook = !CurrentBook.UserHasBook;
            OnPropertyChanged(nameof(BorrowReturnButtonText));
            OnPropertyChanged(nameof(CurrentBook));
        }

        private void BorrowBook(int bookId)
        {
            int nextLoanId = GetNextLoanId();

            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        var updateCommand = new SqlCommand(
                            "UPDATE dbo.items SET status = 'На руках' WHERE itemid = @itemid",
                            connection, transaction);
                        updateCommand.Parameters.AddWithValue("@itemid", bookId);
                        updateCommand.ExecuteNonQuery();

                        var insertCommand = new SqlCommand(
                            "INSERT INTO dbo.loans (loanid, itemid, userid, loandate) " +
                            "VALUES (@loanid, @itemid, @userid, @loandate)",
                            connection, transaction);
                        insertCommand.Parameters.AddWithValue("@loanid", nextLoanId);
                        insertCommand.Parameters.AddWithValue("@itemid", bookId);
                        insertCommand.Parameters.AddWithValue("@userid", _userId);
                        insertCommand.Parameters.AddWithValue("@loandate", DateTime.Now);
                        insertCommand.ExecuteNonQuery();

                        transaction.Commit();
                        MessageBox.Show("Книга успешно взята!");
                    }
                    catch
                    {
                        transaction.Rollback();
                        MessageBox.Show("Ошибка при взятии книги");
                    }
                }
            }
        }

        private void ReturnBook(int bookId)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();

                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        var updateCommand = new SqlCommand(
                            "UPDATE dbo.items SET status = 'Доступна' WHERE itemid = @itemid",
                            connection, transaction);
                        updateCommand.Parameters.AddWithValue("@itemid", bookId);
                        updateCommand.ExecuteNonQuery();

                        var returnCommand = new SqlCommand(
                            "UPDATE dbo.loans SET returndate = @returndate " +
                            "WHERE itemid = @itemid AND userid = @userid AND returndate IS NULL",
                            connection, transaction);
                        returnCommand.Parameters.AddWithValue("@returndate", DateTime.Now);
                        returnCommand.Parameters.AddWithValue("@itemid", bookId);
                        returnCommand.Parameters.AddWithValue("@userid", _userId);
                        returnCommand.ExecuteNonQuery();

                        transaction.Commit();
                        MessageBox.Show("Книга успешно возвращена!");
                    }
                    catch
                    {
                        transaction.Rollback();
                        MessageBox.Show("Ошибка при возврате книги");
                    }
                }
            }
        }

        private int GetNextLoanId()
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                var command = new SqlCommand("SELECT MAX(loanid) FROM dbo.loans", connection);
                var result = command.ExecuteScalar();
                return result != DBNull.Value ? Convert.ToInt32(result) + 1 : 1;
            }
        }

        private void ReadButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(CurrentBook.PdfPath))
                {
                    MessageBox.Show("Путь к PDF не указан в базе данных");
                    return;
                }

                string fullPath;
                string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;

                string normalizedPath = CurrentBook.PdfPath.Trim();

                if (Path.IsPathRooted(normalizedPath))
                {
                    fullPath = normalizedPath;
                }
                else
                {
                    fullPath = Path.Combine(baseDirectory, normalizedPath);
                }

                try
                {
                    fullPath = Path.GetFullPath(fullPath);
                }
                catch (Exception ex)
                {
                    return;
                }

                if (File.Exists(fullPath))
                {

                    if (IsFileLocked(fullPath))
                    {
                        MessageBox.Show("Файл занят другим процессом.");
                        return;
                    }

                    var readerWindow = new knigachitat(fullPath);
                    readerWindow.Owner = this;
                    readerWindow.Show();
                }
                else
                {
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Критическая ошибка: {ex.Message}\n\nStack Trace: {ex.StackTrace}");
            }
        }

        private bool IsFileLocked(string filePath)
        {
            try
            {
                using (FileStream stream = File.Open(filePath, FileMode.Open, FileAccess.Read, FileShare.None))
                {
                    stream.Close();
                }
            }
            catch (IOException)
            {
                return true;
            }

            return false;
        }

        public bool IsClosed { get; private set; }

        protected override void OnClosed(EventArgs e)
        {
            IsClosed = true;
            base.OnClosed(e);
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class Review : INotifyPropertyChanged
    {
        public decimal Rating { get; set; }
        public string Comment { get; set; }
        public DateTime CreatedDate { get; set; }
        public string UserName { get; set; }

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}