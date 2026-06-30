using System;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using WpfApp7;
using WpfApp7;

namespace WpfApp7
{
    public partial class MainWindow : Window
    {
        private LibraryCollegeDBEntities db = new LibraryCollegeDBEntities();

        public MainWindow()
        {
            InitializeComponent();
            LoadAllData();
        }

        private void LoadAllData()
        {
            LoadBooks();
            LoadReaders();
            LoadIssues();
            UpdateStatus("Данные загружены");
        }

        #region Books

        private void LoadBooks()
        {
            var books = db.Books.ToList();
            dgBooks.ItemsSource = books;
        }

        private void btnSearchBooks_Click(object sender, RoutedEventArgs e)
        {
            string searchTerm = txtBookSearch.Text.Trim();
            if (string.IsNullOrEmpty(searchTerm))
            {
                LoadBooks();
                return;
            }

            string searchType = (cmbBookSearchType.SelectedItem as ComboBoxItem)?.Content.ToString();

            var query = db.Books.AsQueryable();

            switch (searchType)
            {
                case "Автор":
                    query = query.Where(b => b.Author.Contains(searchTerm));
                    break;
                case "Название":
                    query = query.Where(b => b.Title.Contains(searchTerm));
                    break;
                case "Группа":
                    var readerIds = db.Readers.Where(r => r.Group.Contains(searchTerm)).Select(r => r.ReaderID).ToList();
                    var bookIds = db.BookIssues.Where(i => readerIds.Contains(i.ReaderID)).Select(i => i.BookID).Distinct().ToList();
                    query = query.Where(b => bookIds.Contains(b.BookID));
                    break;
            }

            dgBooks.ItemsSource = query.ToList();
            UpdateStatus($"Найдено книг: {query.Count()}");
        }

        private void btnShowAllBooks_Click(object sender, RoutedEventArgs e)
        {
            LoadBooks();
            txtBookSearch.Clear();
            UpdateStatus("Показаны все книги");
        }

        private void btnAddBook_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new BookDialog();
            if (dialog.ShowDialog() == true)
            {
                var newBook = new Books
                {
                    BookNumber = dialog.BookNumber,
                    Author = dialog.Author,
                    Title = dialog.Title,
                    YearPublished = dialog.YearPublished,
                    Publisher = dialog.Publisher
                };

                db.Books.Add(newBook);
                db.SaveChanges();
                LoadBooks();
                UpdateStatus("Книга добавлена");
            }
        }

        private void btnEditBook_Click(object sender, RoutedEventArgs e)
        {
            var selected = dgBooks.SelectedItem as Books;
            if (selected == null)
            {
                MessageBox.Show("Выберите книгу для редактирования", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var dialog = new BookDialog(selected);
            if (dialog.ShowDialog() == true)
            {
                selected.BookNumber = dialog.BookNumber;
                selected.Author = dialog.Author;
                selected.Title = dialog.Title;
                selected.YearPublished = dialog.YearPublished;
                selected.Publisher = dialog.Publisher;

                db.Entry(selected).State = EntityState.Modified;
                db.SaveChanges();
                LoadBooks();
                UpdateStatus("Книга обновлена");
            }
        }

        private void btnDeleteBook_Click(object sender, RoutedEventArgs e)
        {
            var selected = dgBooks.SelectedItem as Books;
            if (selected == null)
            {
                MessageBox.Show("Выберите книгу для удаления", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show($"Удалить книгу '{selected.Title}'?", "Подтверждение удаления",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    db.Books.Remove(selected);
                    db.SaveChanges();
                    LoadBooks();
                    UpdateStatus("Книга удалена");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при удалении: " + ex.Message, "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        #endregion

        #region Readers

        private void LoadReaders()
        {
            var readers = db.Readers.ToList();
            dgReaders.ItemsSource = readers;
        }

        private void btnSearchReaders_Click(object sender, RoutedEventArgs e)
        {
            string searchTerm = txtReaderSearch.Text.Trim();
            if (string.IsNullOrEmpty(searchTerm))
            {
                LoadReaders();
                return;
            }

            var readers = db.Readers.Where(r => r.FullName.Contains(searchTerm)).ToList();
            dgReaders.ItemsSource = readers;
            UpdateStatus($"Найдено читателей: {readers.Count}");
        }

        private void btnShowAllReaders_Click(object sender, RoutedEventArgs e)
        {
            LoadReaders();
            txtReaderSearch.Clear();
            UpdateStatus("Показаны все читатели");
        }

        private void btnAddReader_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new ReaderDialog();
            if (dialog.ShowDialog() == true)
            {
                var newReader = new Readers
                {
                    TicketNumber = dialog.TicketNumber,
                    FullName = dialog.FullName,
                    Group = dialog.Group,
                    Address = dialog.Address,
                    Phone = dialog.Phone
                };

                db.Readers.Add(newReader);
                db.SaveChanges();
                LoadReaders();
                UpdateStatus("Читатель добавлен");
            }
        }

        private void btnEditReader_Click(object sender, RoutedEventArgs e)
        {
            var selected = dgReaders.SelectedItem as Readers;
            if (selected == null)
            {
                MessageBox.Show("Выберите читателя для редактирования", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var dialog = new ReaderDialog(selected);
            if (dialog.ShowDialog() == true)
            {
                selected.TicketNumber = dialog.TicketNumber;
                selected.FullName = dialog.FullName;
                selected.Group = dialog.Group;
                selected.Address = dialog.Address;
                selected.Phone = dialog.Phone;

                db.Entry(selected).State = EntityState.Modified;
                db.SaveChanges();
                LoadReaders();
                UpdateStatus("Читатель обновлен");
            }
        }

        private void btnDeleteReader_Click(object sender, RoutedEventArgs e)
        {
            var selected = dgReaders.SelectedItem as Readers;
            if (selected == null)
            {
                MessageBox.Show("Выберите читателя для удаления", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show($"Удалить читателя '{selected.FullName}'?", "Подтверждение удаления",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    db.Readers.Remove(selected);
                    db.SaveChanges();
                    LoadReaders();
                    UpdateStatus("Читатель удален");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при удалении: " + ex.Message, "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        #endregion

        #region Issues

        private void LoadIssues()
        {
            var issues = db.BookIssues
                .Include(i => i.Books)
                .Include(i => i.Readers)
                .ToList();
            dgIssues.ItemsSource = issues;
        }

        private void btnApplyFilter_Click(object sender, RoutedEventArgs e)
        {
            string filter = (cmbIssueFilter.SelectedItem as ComboBoxItem)?.Content.ToString();
            var query = db.BookIssues.Include(i => i.Books).Include(i => i.Readers);

            switch (filter)
            {
                case "Только активные":
                    query = query.Where(i => i.ReturnDate == null);
                    break;
                case "Только возвращенные":
                    query = query.Where(i => i.ReturnDate != null);
                    break;
            }

            dgIssues.ItemsSource = query.ToList();
            UpdateStatus($"Найдено выдач: {query.Count()}");
        }

        private void btnShowAllIssues_Click(object sender, RoutedEventArgs e)
        {
            LoadIssues();
            UpdateStatus("Показаны все выдачи");
        }

        private void btnIssueBook_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new IssueDialog(db);
            if (dialog.ShowDialog() == true)
            {
                var newIssue = new BookIssues
                {
                    BookID = dialog.BookID,
                    ReaderID = dialog.ReaderID,
                    IssueDate = dialog.IssueDate,
                    ReturnDate = null
                };

                db.BookIssues.Add(newIssue);
                db.SaveChanges();
                LoadIssues();
                UpdateStatus("Книга выдана");
            }
        }

        private void btnReturnBook_Click(object sender, RoutedEventArgs e)
        {
            var selected = dgIssues.SelectedItem as BookIssues;
            if (selected == null)
            {
                MessageBox.Show("Выберите запись о выдаче", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (selected.ReturnDate != null)
            {
                MessageBox.Show("Книга уже возвращена", "Информация",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (MessageBox.Show("Подтвердите возврат книги", "Возврат книги",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                selected.ReturnDate = DateTime.Now.Date;
                db.Entry(selected).State = EntityState.Modified;
                db.SaveChanges();
                LoadIssues();
                UpdateStatus("Книга возвращена");
            }
        }

        private void btnDeleteIssue_Click(object sender, RoutedEventArgs e)
        {
            var selected = dgIssues.SelectedItem as BookIssues;
            if (selected == null)
            {
                MessageBox.Show("Выберите запись для удаления", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (MessageBox.Show("Удалить запись о выдаче?", "Подтверждение удаления",
                MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    db.BookIssues.Remove(selected);
                    db.SaveChanges();
                    LoadIssues();
                    UpdateStatus("Запись удалена");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка при удалении: " + ex.Message, "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        #endregion

        #region UI Helpers

        private void UpdateStatus(string message)
        {
            txtStatus.Text = DateTime.Now.ToString("HH:mm:ss") + " - " + message;
        }

        #endregion
    }
}