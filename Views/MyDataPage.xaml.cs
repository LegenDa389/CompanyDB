using System.Windows.Controls;
using CompanyApp.DataAccess;

namespace CompanyApp.Views
{
    public partial class MyDataPage : UserControl
    {
        public MyDataPage(int employeeId)
        {
            InitializeComponent();
            var emp = DatabaseHelper.GetEmployeeById(employeeId);
            if (emp != null)
            {
                tbFullName.Text = emp.FullName;
                tbPosition.Text = emp.PositionTitle;
                tbDepartment.Text = emp.DepartmentName;
                tbHireDate.Text = emp.HireDate.ToShortDateString();
                tbEmail.Text = emp.Email;
                tbPhone.Text = emp.Phone;
                tbAddress.Text = emp.Address;
                tbRole.Text = emp.Role;
            }
        }
    }
}