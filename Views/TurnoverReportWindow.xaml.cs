using System;
using System.Windows;
using CompanyApp.DataAccess;

namespace CompanyApp.Views
{
    public partial class TurnoverReportWindow : Window
    {
        public TurnoverReportWindow()
        {
            InitializeComponent();
        }

        private void Generate_Click(object sender, RoutedEventArgs e)
        {
            if (dpStart.SelectedDate == null || dpEnd.SelectedDate == null)
            {
                txtResult.Text = "Выберите период!";
                return;
            }
            var start = dpStart.SelectedDate.Value;
            var end = dpEnd.SelectedDate.Value;
            if (start > end)
            {
                txtResult.Text = "Начало не может быть позже конца";
                return;
            }
            int count = DatabaseHelper.GetTurnoverCount(start, end);
            txtResult.Text = $"За период с {start:d} по {end:d} уволено: {count} человек.";
        }
    }
}