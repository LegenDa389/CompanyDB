using System.Windows;
using System.Windows.Controls;
using CompanyApp.Models;
using CompanyApp.DataAccess;

namespace CompanyApp.Views
{
    public partial class MainWindow : Window
    {
        private int _employeeId;
        private string _role;

        public MainWindow(int employeeId, string role)
        {
            InitializeComponent();
            _employeeId = employeeId;
            _role = role;
            ConfigureUI();
            if (_role == "HR")
                ViewEmployees_Click(null, null);
            else
                MyData_Click(null, null);
        }

        private void ConfigureUI()
        {
            if (_role == "HR")
            {
                mnuEmployees.Visibility = Visibility.Visible;
                mnuSalaries.Visibility = Visibility.Visible;
                mnuReports.Visibility = Visibility.Visible;
            }
            else
            {
                mnuMyData.Visibility = Visibility.Visible;
                mnuChangeRequest.Visibility = Visibility.Visible;
                mnuMySalary.Visibility = Visibility.Visible;
            }
        }

        private void ViewEmployees_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new EmployeesListPage());
        }

        private void AddEmployee_Click(object sender, RoutedEventArgs e)
        {
            var editWindow = new EmployeeEditWindow(null);
            if (editWindow.ShowDialog() == true)
                ViewEmployees_Click(null, null);
        }

        private void ViewSalaries_Click(object sender, RoutedEventArgs e)
        {
            var salaryWindow = new SalaryViewWindow();
            salaryWindow.ShowDialog();
        }

        private void TurnoverReport_Click(object sender, RoutedEventArgs e)
        {
            var reportWindow = new TurnoverReportWindow();
            reportWindow.ShowDialog();
        }

        private void MyData_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new MyDataPage(_employeeId));
        }

        private void ChangeRequest_Click(object sender, RoutedEventArgs e)
        {
            var reqWindow = new ChangeRequestWindow(_employeeId);
            reqWindow.ShowDialog();
        }

        private void MySalary_Click(object sender, RoutedEventArgs e)
        {
            var salaries = DatabaseHelper.GetSalaries(_employeeId);
            if (salaries.Count > 0)
            {
                var current = salaries[0];
                MessageBox.Show($"Текущая зарплата: {current.SalaryAmount} руб.\nБонус: {current.BonusAmount} руб.", "Моя зарплата");
            }
            else
                MessageBox.Show("Зарплата не найдена.", "Информация");
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            var login = new LoginWindow();
            login.Show();
            this.Close();
        }
        private void Dashboard_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new Dashboard());
        }
    }
}