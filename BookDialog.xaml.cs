using System;
using System.Windows;
using WpfApp7;
using WpfApp7;

namespace WpfApp7
{
    public partial class BookDialog : Window
    {
        public string BookNumber { get; private set; }
        public string Author { get; private set; }
        public string Title { get; private set; }
        public int? YearPublished { get; private set; }
        public string Publisher { get; private set; }

        public BookDialog(Books book = null)
        {
            InitializeComponent();
            if (book != null)
            {
                txtBookNumber.Text = book.BookNumber;
                txtAuthor.Text = book.Author;
                txtTitle.Text = book.Title;
                txtYearPublished.Text = book.YearPublished?.ToString();
                txtPublisher.Text = book.Publisher;
                Title = "Редактирование книги";
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBookNumber.Text) ||
                string.IsNullOrWhiteSpace(txtAuthor.Text) ||
                string.IsNullOrWhiteSpace(txtTitle.Text))
            {
                MessageBox.Show("Заполните обязательные поля (Номер, Автор, Название)",
                    "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            BookNumber = txtBookNumber.Text.Trim();
            Author = txtAuthor.Text.Trim();
            Title = txtTitle.Text.Trim();

            if (int.TryParse(txtYearPublished.Text, out int year))
                YearPublished = year;
            else
                YearPublished = null;

            Publisher = txtPublisher.Text.Trim();

            DialogResult = true;
            Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}