using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using CompanyApp.DataAccess;
using CompanyApp.Models;

namespace CompanyApp.Views
{
    public partial class Dashboard : UserControl
    {
        private List<Employee> _allEmployees;
        private List<Department> _departments;

        public Dashboard()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            _allEmployees = DatabaseHelper.GetEmployees(false);
            _departments = DatabaseHelper.GetDepartments();

            var list = new List<Department> { new Department { Id = 0, Name = "Все отделы" } };
            list.AddRange(_departments);
            cmbDepartment.ItemsSource = list;
            cmbDepartment.SelectedValuePath = "Id";
            cmbDepartment.DisplayMemberPath = "Name";
            cmbDepartment.SelectedValue = 0;

            ApplyFilter(null, null);
        }

        private void ApplyFilter(object sender, RoutedEventArgs e)
        {
            int? deptId = cmbDepartment.SelectedValue as int?;
            if (deptId == 0) deptId = null;

            double? minSalary = null, maxSalary = null;
            if (!string.IsNullOrEmpty(txtMinSalary.Text))
                minSalary = double.Parse(txtMinSalary.Text);
            if (!string.IsNullOrEmpty(txtMaxSalary.Text))
                maxSalary = double.Parse(txtMaxSalary.Text);

            var filtered = _allEmployees;
            if (deptId.HasValue)
                filtered = filtered.Where(emp => emp.DepartmentId == deptId.Value).ToList();

            var filteredWithSalary = new List<dynamic>();
            foreach (var emp in filtered)
            {
                var salaries = DatabaseHelper.GetSalaries(emp.Id);
                var current = salaries.FirstOrDefault(s => s.EndDate == null);
                double salary = current != null ? (double)current.SalaryAmount : 0;
                if (minSalary.HasValue && salary < minSalary.Value) continue;
                if (maxSalary.HasValue && salary > maxSalary.Value) continue;

                filteredWithSalary.Add(new
                {
                    emp.FullName,
                    emp.PositionTitle,
                    emp.DepartmentName,
                    Salary = salary
                });
            }

            dgEmployees.ItemsSource = filteredWithSalary;

            var posData = filteredWithSalary.GroupBy(x => x.PositionTitle)
                                            .Select(g => new { Key = g.Key, Value = g.Count() })
                                            .OrderByDescending(x => x.Value)
                                            .ToList();
            icPositions.ItemsSource = posData;

            var deptData = filteredWithSalary.GroupBy(x => x.DepartmentName)
                                             .Select(g => new { Key = g.Key, Value = g.Count() })
                                             .OrderByDescending(x => x.Value)
                                             .ToList();
            icDepartments.ItemsSource = deptData;
        }

        private void ApplyFilter_Click(object sender, RoutedEventArgs e) => ApplyFilter(sender, e);
    }
}