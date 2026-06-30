using System;
using System.Windows;

using WpfApp7;
using WpfApp7;
using WpfApp7;

namespace WpfApp7
{
    public partial class ReaderDialog : Window
    {
        public string TicketNumber { get; private set; }
        public string FullName { get; private set; }
        public string Group { get; private set; }
        public string Address { get; private set; }
        public string Phone { get; private set; }

        public ReaderDialog(Readers reader = null)
        {
            InitializeComponent();
            if (reader != null)
            {
                txtTicketNumber.Text = reader.TicketNumber;
                txtFullName.Text = reader.FullName;
                txtGroup.Text = reader.Group;
                txtAddress.Text = reader.Address;
                txtPhone.Text = reader.Phone;
                Title = "Редактирование читателя";
            }
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtTicketNumber.Text) ||
                string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Заполните обязательные поля (Номер билета, ФИО)",
                    "Предупреждение", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            TicketNumber = txtTicketNumber.Text.Trim();
            FullName = txtFullName.Text.Trim();
            Group = txtGroup.Text.Trim();
            Address = txtAddress.Text.Trim();
            Phone = txtPhone.Text.Trim();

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