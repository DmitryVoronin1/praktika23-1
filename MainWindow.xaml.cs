
using System;
using System.Data;
using System.Windows;

namespace WpfApp2
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, RoutedEventArgs e)
        {
            int[,] a = new int[15, 15];
            Random rand = new Random();

            for (int i = 0; i < 15; i++)
            {
                for (int j = 0; j < 15; j++)
                {
                    a[i, j] = rand.Next(-100, 100);
                }
            }

            DataTable dt = new DataTable();
            for (int j = 0; j < 15; j++)
            {
                dt.Columns.Add($"Col{j}", typeof(int));
            }

            for (int i = 0; i < 15; i++)
            {
                DataRow row = dt.NewRow();
                for (int j = 0; j < 15; j++)
                {
                    row[j] = a[i, j];
                }
                dt.Rows.Add(row);
            }

            dataGrid1.ItemsSource = dt.DefaultView;

            int m = int.MaxValue;
            for (int i = 0; i < 15; i++)
            {
                if (a[i, 14 - i] < m)
                {
                    m = a[i, 14 - i];
                }
            }

            textBox1.Text = m.ToString();
        }
    }
}