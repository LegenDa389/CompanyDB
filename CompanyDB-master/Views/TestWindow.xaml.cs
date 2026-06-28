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
using System.Windows.Shapes;

namespace CompanyApp.Views
{
    /// <summary>
    /// Логика взаимодействия для TestWindow.xaml
    /// </summary>
    public partial class TestWindow : Window
    {
        public TestWindow()
        {
            InitializeComponent();
        }

        private void TestConnection_Click(object sender, RoutedEventArgs e)
        {
            bool ok;
            string msg = DatabaseHelper.TestConnection(out ok);
        }

        private void LoadDepartments_Click(object sender, RoutedEventArgs e)
        {
            var depts = DatabaseHelper.GetDepartments();
            lstDepartments.ItemsSource = depts;
            txtStatus.Text = $"Загружено отделов: {depts.Count}";
        }
    }
}
