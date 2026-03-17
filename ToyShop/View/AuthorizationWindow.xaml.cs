using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using ToyShop.ViewModel;

namespace ToyShop.View
{
    /// <summary>
    /// Логика взаимодействия для AuthorizationWindow.xaml
    /// </summary>
    public partial class AuthorizationWindow : Window
    {
        public AuthorizationWindow()
        {
            InitializeComponent();
            DataContext = new AuthViewModel();
        }

        private void pswBox_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if(DataContext is AuthViewModel vm)
                vm.Password = pswBox.Password;
        }
    }
}
