using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.IO;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace bibl
{
    public partial class knigiuser : Window, INotifyPropertyChanged
    {
        private int userId;
        private const string connectionString = "Server=localhost;Database=dombibl;Integrated Security=True;";

        private List<Book> _books = new List<Book>();
        private Book _selectedBook;
        private string _currentView = "popular";

        public event PropertyChangedEventHandler PropertyChanged;

        public knigiuser(string email)
        {
            InitializeComponent();
            DataContext = this;
            GetUserIdByEmail(email);
            LoadBooks();
        }

        public List<Book> Books
        {
            get => _books;
            set
            {
                _books = value;
                OnPropertyChanged();
            }
        }

        public Book SelectedBook
        {
            get => _selectedBook;
            set
            {
                _selectedBook = value;
                OnPropertyChanged();
                if (_selectedBook != null)
                {
                    OpenBookDetails();
                }
            }
        }

        public ICommand OpenDetailsCommand => new RelayCommand(book => SelectedBook = book as Book);

        public ICommand SearchCommand => new RelayCommand(_ => SearchBooks());

        public ICommand ShowPopularCommand => new RelayCommand(_ => ShowPopularBooks());

        public ICommand ShowNewCommand => new RelayCommand(_ => ShowNewBooks());

        public ICommand ShowMyBooksCommand => new RelayCommand(_ => ShowMyBooks());

        private void OpenBookDetails()
        {
            var bookWindow = new knigaotkritka(SelectedBook, userId);
            bookWindow.Closed += (s, e) =>
            {
                this.Show();
                LoadBooks();
            };
            bookWindow.Show();
            this.Hide();
        }

        private void GetUserIdByEmail(string email)
        {
            using (var connection = new SqlConnection(connectionString))
            {
                connection.Open();
                var command = new SqlCommand(
                    "SELECT userid FROM dbo.users WHERE email = @email",
                    connection);
                command.Parameters.AddWithValue("@email", email);

                var result = command.ExecuteScalar();
                userId = result != null ? Convert.ToInt32(result) : -1;
            }
        }

        private void LoadBooks()
        {
            Books = GetBooks(_currentView);
        }

        private List<Book> GetBooks(string filter)
        {
            var books = new List<Book>();

            string query = @"
SELECT i.itemid, i.title, a.name + ' ' + a.surname as author, 
       g.genrename, i.publishyear, i.itemtype, i.average_rating as rating,
       i.description, i.cover_image, i.status, i.pdf_content,
       i.pdf_path,
       (SELECT COUNT(*) FROM reviews r WHERE r.item_id = i.itemid) as review_count,
       (SELECT COUNT(*) FROM loans l WHERE l.itemid = i.itemid AND l.userid = @userid AND l.returndate IS NULL) as user_has_book
FROM dbo.items i
JOIN dbo.authors a ON i.authorid = a.authorid
JOIN dbo.genres g ON i.genreid = g.genreid
WHERE 1=1";

            if (filter == "popular")
            {
                query += " ORDER BY i.average_rating DESC, review_count DESC";
            }
            else if (filter == "new")
            {
                query += " ORDER BY i.publishyear DESC";
            }
            else if (filter == "mybooks")
            {
                query += " AND EXISTS (SELECT 1 FROM loans l WHERE l.itemid = i.itemid AND l.userid = @userid AND l.returndate IS NULL)";
            }

            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    var command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@userid", userId);

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            try
                            {
                                var book = new Book
                                {
                                    Id = SafeGetInt(reader, "itemid"),
                                    Title = SafeGetString(reader, "title"),
                                    Author = SafeGetString(reader, "author"),
                                    Genre = SafeGetString(reader, "genrename"),
                                    PublishYear = SafeGetDateTime(reader, "publishyear"),
                                    Type = SafeGetString(reader, "itemtype"),
                                    Rating = SafeGetDecimal(reader, "rating"),
                                    Description = SafeGetString(reader, "description"),
                                    Status = SafeGetString(reader, "status"),
                                    ReviewCount = SafeGetInt(reader, "review_count"),
                                    UserHasBook = SafeGetInt(reader, "user_has_book") > 0,
                                    PdfContent = SafeGetByteArray(reader, "pdf_content"),
                                    PdfPath = SafeGetString(reader, "pdf_path")
                                };

                                if (!reader.IsDBNull(reader.GetOrdinal("cover_image")))
                                {
                                    try
                                    {
                                        byte[] imageData = (byte[])reader["cover_image"];
                                        book.CoverImage = LoadImage(imageData);
                                    }
                                    catch
                                    {
                                        book.CoverImage = null;
                                    }
                                }

                                books.Add(book);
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

            return books;
        }

        private byte[] SafeGetByteArray(SqlDataReader reader, string columnName)
        {
            try
            {
                int ordinal = reader.GetOrdinal(columnName);
                return reader.IsDBNull(ordinal) ? null : (byte[])reader[columnName];
            }
            catch
            {
                return null;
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

        private int SafeGetInt(SqlDataReader reader, string columnName)
        {
            try
            {
                int ordinal = reader.GetOrdinal(columnName);
                return reader.IsDBNull(ordinal) ? 0 : Convert.ToInt32(reader[columnName]);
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

        private BitmapImage LoadImage(byte[] imageData)
        {
            if (imageData == null || imageData.Length == 0) return null;

            var image = new BitmapImage();
            using (var mem = new MemoryStream(imageData))
            {
                mem.Position = 0;
                image.BeginInit();
                image.CreateOptions = BitmapCreateOptions.PreservePixelFormat;
                image.CacheOption = BitmapCacheOption.OnLoad;
                image.UriSource = null;
                image.StreamSource = mem;
                image.EndInit();
            }
            image.Freeze();
            return image;
        }

        private void SearchBooks()
        {
            string searchText = SearchBox.Text.Trim();
            if (string.IsNullOrEmpty(searchText))
            {
                LoadBooks();
                return;
            }

            var books = new List<Book>();

            string query = @"
SELECT i.itemid, i.title, a.name + ' ' + a.surname as author, 
       g.genrename, i.publishyear, i.itemtype, i.average_rating as rating,
       i.description, i.cover_image, i.status, i.pdf_path,
       (SELECT COUNT(*) FROM reviews r WHERE r.item_id = i.itemid) as review_count,
       (SELECT COUNT(*) FROM loans l WHERE l.itemid = i.itemid AND l.userid = @userid AND l.returndate IS NULL) as user_has_book
FROM dbo.items i
JOIN dbo.authors a ON i.authorid = a.authorid
JOIN dbo.genres g ON i.genreid = g.genreid
WHERE i.title LIKE @search OR a.name LIKE @search OR a.surname LIKE @search OR g.genrename LIKE @search
ORDER BY i.average_rating DESC";

            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    var command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@userid", userId);
                    command.Parameters.AddWithValue("@search", $"%{searchText}%");

                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            try
                            {
                                var book = new Book
                                {
                                    Id = SafeGetInt(reader, "itemid"),
                                    Title = SafeGetString(reader, "title"),
                                    Author = SafeGetString(reader, "author"),
                                    Genre = SafeGetString(reader, "genrename"),
                                    PublishYear = SafeGetDateTime(reader, "publishyear"),
                                    Type = SafeGetString(reader, "itemtype"),
                                    Rating = SafeGetDecimal(reader, "rating"),
                                    Description = SafeGetString(reader, "description"),
                                    Status = SafeGetString(reader, "status"),
                                    ReviewCount = SafeGetInt(reader, "review_count"),
                                    UserHasBook = SafeGetInt(reader, "user_has_book") > 0,
                                    PdfPath = SafeGetString(reader, "pdf_path")
                                };

                                if (!reader.IsDBNull(reader.GetOrdinal("cover_image")))
                                {
                                    try
                                    {
                                        byte[] imageData = (byte[])reader["cover_image"];
                                        book.CoverImage = LoadImage(imageData);
                                    }
                                    catch
                                    {
                                        book.CoverImage = null;
                                    }
                                }

                                books.Add(book);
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

            Books = books;
        }

        private void ShowPopularBooks()
        {
            _currentView = "popular";
            Books = GetBooks("popular");
        }

        private void ShowNewBooks()
        {
            _currentView = "new";
            Books = GetBooks("new");
        }

        private void ShowMyBooks()
        {
            _currentView = "mybooks";
            Books = GetBooks("mybooks");
        }

        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }

    public class Book : INotifyPropertyChanged
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string Genre { get; set; }
        public DateTime PublishYear { get; set; }
        public string Type { get; set; }
        public decimal Rating { get; set; }
        public string Description { get; set; }
        public BitmapImage CoverImage { get; set; }
        public byte[] PdfContent { get; set; }
        public string PdfPath { get; set; }
        public string Status { get; set; }
        public int ReviewCount { get; set; }
        public bool UserHasBook { get; set; }
        public byte[] EpubContent { get; set; }

        public int YearOnly => PublishYear.Year;

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        public override string ToString()
        {
            return $"Book {Id}: {Title}, PDF: {PdfPath}";
        }
    }

    public class RelayCommand : ICommand
    {
        private readonly Action<object> _execute;
        private readonly Func<object, bool> _canExecute;

        public event EventHandler CanExecuteChanged
        {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }

        public RelayCommand(Action<object> execute, Func<object, bool> canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        public bool CanExecute(object parameter) => _canExecute == null || _canExecute(parameter);

        public void Execute(object parameter) => _execute(parameter);
    }
}