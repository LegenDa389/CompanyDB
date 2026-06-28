using System.Windows;
using System.Windows.Controls;
using CompanyApp.DataAccess;

namespace CompanyApp.Views
{
    public partial class SalaryViewWindow : Window
    {
        public SalaryViewWindow()
        {
            InitializeComponent();
            cmbEmployees.ItemsSource = DatabaseHelper.GetEmployees(false);
            cmbEmployees.DisplayMemberPath = "FullName";
            cmbEmployees.SelectedValuePath = "Id";
        }

        private void CmbEmployees_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cmbEmployees.SelectedValue == null) return;
            int empId = (int)cmbEmployees.SelectedValue;
            var salaries = DatabaseHelper.GetSalaries(empId);
            dgSalaries.ItemsSource = salaries;
        }
    }
}