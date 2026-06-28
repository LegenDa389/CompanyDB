using System.Windows;
using System.Windows.Controls;
using CompanyApp.DataAccess;
using CompanyApp.Models;

namespace CompanyApp.Views
{
    public partial class ChangeRequestWindow : Window
    {
        private int _employeeId;

        public ChangeRequestWindow(int employeeId)
        {
            InitializeComponent();
            _employeeId = employeeId;
        }

        private void Send_Click(object sender, RoutedEventArgs e)
        {
            if (cmbField.SelectedItem == null || string.IsNullOrWhiteSpace(txtNewValue.Text))
            {
                MessageBox.Show("Заполните поле и новое значение.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            var fieldName = ((ComboBoxItem)cmbField.SelectedItem).Content.ToString();
            // Заменяем switch expression на обычный switch
            string dbField;
            switch (fieldName)
            {
                case "Телефон": dbField = "phone"; break;
                case "Email": dbField = "email"; break;
                case "Адрес": dbField = "address"; break;
                default: dbField = fieldName; break;
            }
            var req = new ChangeRequest
            {
                EmployeeId = _employeeId,
                FieldName = dbField,
                NewValue = txtNewValue.Text.Trim(),
                Comment = txtComment.Text.Trim()
            };
            DatabaseHelper.AddChangeRequest(req);
            MessageBox.Show("Заявка отправлена.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}