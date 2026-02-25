using _12pract.Katalog;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace _12pract
{
    public partial class MainWindow : Window
    {
       

        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new Login());
        }

     
    }
}