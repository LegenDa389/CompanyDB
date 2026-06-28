using CompanyApp.DataAccess;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace CompanyApp.Views
{
    /// <summary>
    /// Логика взаимодействия для EmployeesListPage.xaml
    /// </summary>
    public partial class EmployeesListPage : UserControl
    {
        public EmployeesListPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            var employees = DatabaseHelper.GetEmployees(false);
            dgEmployees.ItemsSource = employees;
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            int id = (int)((Button)sender).Tag;
            var emp = DatabaseHelper.GetEmployeeById(id);
            var editWindow = new EmployeeEditWindow(emp);
            if (editWindow.ShowDialog() == true)
                LoadData();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            int id = (int)((Button)sender).Tag;
            if (MessageBox.Show("Удалить сотрудника?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                DatabaseHelper.DeleteEmployee(id);
                LoadData();
            }
        }

        private void Restore_Click(object sender, RoutedEventArgs e)
        {
            int id = (int)((Button)sender).Tag;
            DatabaseHelper.RestoreEmployee(id);
            LoadData();
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            var editWindow = new EmployeeEditWindow(null);
            if (editWindow.ShowDialog() == true)
                LoadData();
        }
    }
}