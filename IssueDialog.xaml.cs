using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using WpfApp7;
using WpfApp7;
using WpfApp7;

namespace WpfApp7
{
    public partial class IssueDialog : Window
    {
        private LibraryCollegeDBEntities db;
        public int BookID { get; private set; }
        public int ReaderID { get; private set; }
        public DateTime IssueDate { get; private set; }

        public IssueDialog(LibraryCollegeDBEntities context)
        {
            InitializeComponent();
            db = context;
            LoadComboBoxes();
            dpIssueDate.SelectedDate = DateTime.Now.Date;
        }

        private void LoadComboBoxes()
        {
            // Загружаем только те книги, которые не выданы (нет активных выдач)
            var issuedBookIds = db.BookIssues
                .Where(i => i.ReturnDate == null)
                .Select(i => i.BookID)
                .Distinct()
                .ToList();

            var availableBooks = db.Books
                .Where(b => !issuedBookIds.Contains(b.BookID))
                .ToList();

            cmbBooks.ItemsSource = availableBooks;
            cmbBooks.SelectedIndex = 0;

            cmbReaders.ItemsSource = db.Readers.ToList();
            cmbReaders.SelectedIndex = 0;
        }

        private void btnIssue_Click(object sender, RoutedEventArgs e)
        {
            if (cmbBooks.SelectedValue == null || cmbReaders.SelectedValue == null)
            {
                MessageBox.Show("Выберите книгу и читателя", "Предупреждение",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            BookID = (int)cmbBooks.SelectedValue;
            ReaderID = (int)cmbReaders.SelectedValue;
            IssueDate = dpIssueDate.SelectedDate ?? DateTime.Now.Date;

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