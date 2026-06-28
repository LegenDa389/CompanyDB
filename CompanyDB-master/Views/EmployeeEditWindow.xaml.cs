using System;
using System.Windows;
using System.Windows.Controls;
using CompanyApp.DataAccess;
using CompanyApp.Models;

namespace CompanyApp.Views
{
    public partial class EmployeeEditWindow : Window
    {
        private Employee _employee;

        public EmployeeEditWindow(Employee employee)
        {
            InitializeComponent();
            _employee = employee;
            LoadComboBoxes();
            if (employee != null)
            {
                LoadEmployeeData();
                Title = "Редактирование сотрудника";
            }
            else
                Title = "Добавление сотрудника";
        }

        private void LoadComboBoxes()
        {
            cmbDepartment.ItemsSource = DatabaseHelper.GetDepartments();
            cmbDepartment.SelectedValuePath = "Id";
            cmbDepartment.DisplayMemberPath = "Name";

            cmbPosition.ItemsSource = DatabaseHelper.GetPositions();
            cmbPosition.SelectedValuePath = "Id";
            cmbPosition.DisplayMemberPath = "Title";

            cmbRole.SelectedIndex = 0;
        }

        private void LoadEmployeeData()
        {
            txtFirstName.Text = _employee.FirstName;
            txtLastName.Text = _employee.LastName;
            txtMiddleName.Text = _employee.MiddleName;
            cmbDepartment.SelectedValue = _employee.DepartmentId;
            cmbPosition.SelectedValue = _employee.PositionId;
            dpHireDate.SelectedDate = _employee.HireDate;
            txtEmail.Text = _employee.Email;
            txtPhone.Text = _employee.Phone;
            txtAddress.Text = _employee.Address;
            cmbRole.SelectedItem = _employee.Role == "HR" ? cmbRole.Items[0] : cmbRole.Items[1];
            txtPin.Text = _employee.PinCode;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) || string.IsNullOrWhiteSpace(txtLastName.Text) ||
                cmbDepartment.SelectedValue == null || cmbPosition.SelectedValue == null ||
                dpHireDate.SelectedDate == null || string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Заполните все обязательные поля (ФИО, отдел, должность, дата приема, email).", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var emp = _employee ?? new Employee();
            emp.FirstName = txtFirstName.Text.Trim();
            emp.LastName = txtLastName.Text.Trim();
            emp.MiddleName = txtMiddleName.Text.Trim();
            emp.DepartmentId = (int)cmbDepartment.SelectedValue;
            emp.PositionId = (int)cmbPosition.SelectedValue;
            emp.HireDate = dpHireDate.SelectedDate.Value;
            emp.Email = txtEmail.Text.Trim();
            emp.Phone = txtPhone.Text.Trim();
            emp.Address = txtAddress.Text.Trim();
            emp.Role = ((ComboBoxItem)cmbRole.SelectedItem).Content.ToString();
            emp.PinCode = txtPin.Text.Trim();

            if (_employee == null)
                DatabaseHelper.AddEmployee(emp);
            else
            {
                emp.Id = _employee.Id;
                DatabaseHelper.UpdateEmployee(emp);
            }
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