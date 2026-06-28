using System.Windows;
using CompanyApp.DataAccess;
using CompanyApp.Models;

namespace CompanyApp.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
            LoadEmployees();
        }

        private void LoadEmployees()
        {
            cmbEmployees.ItemsSource = DatabaseHelper.GetEmployees(false);
            cmbEmployees.DisplayMemberPath = "FullName";
            cmbEmployees.SelectedValuePath = "Id";
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            if (cmbEmployees.SelectedItem == null)
            {
                txtError.Text = "Выберите сотрудника!";
                return;
            }
            var selected = (Employee)cmbEmployees.SelectedItem;
            string pin = pbPin.Password;
            if (string.IsNullOrEmpty(pin))
            {
                txtError.Text = "Введите PIN-код!";
                return;
            }

            var auth = DatabaseHelper.Authenticate(selected.Id, pin);
            if (auth == null)
            {
                txtError.Text = "Неверный PIN-код!";
                return;
            }

            var main = new MainWindow(selected.Id, auth.Role);
            main.Show();
            this.Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}