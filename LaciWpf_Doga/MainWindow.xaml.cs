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

namespace LaciWpf_Doga
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            
            
            
            
            
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            
            string[] nevek = tbl_nevek.Text.Split(',');
            listb_NevLista.ItemsSource = nevek;
        }

        private void btn_rendez_Click(object sender, RoutedEventArgs e)
        {
            string[] nevek = tbl_nevek.Text.Split(',');
            listb_NevSorban.ItemsSource = nevek;
            Array.Sort(nevek);
        }
    }
}
