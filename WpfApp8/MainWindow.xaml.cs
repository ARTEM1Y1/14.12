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

namespace WpfApp8
{
    public partial class MainWindow : Window
    {
        private const double MetersToFeetFactor = 3.2;
        public MainWindow()
        {
            InitializeComponent();
        }
        private void BtnConvert_Click(object sender, RoutedEventArgs e)
        {
            if (double.TryParse(TxtMeters.Text, out double meters))
            {
                double feet = meters * MetersToFeetFactor;
                TxtFeet.Text = feet.ToString("F4"); 
            }
            else
            {
                MessageBox.Show("not correct number", "input error", MessageBoxButton.OK, MessageBoxImage.Warning);
                TxtFeet.Text = "error";
            }
        }
        private void BtnClear_Click(object sender, RoutedEventArgs e)
        {
            TxtMeters.Text = "0";
            TxtFeet.Text = "0";
        }
    }
}
