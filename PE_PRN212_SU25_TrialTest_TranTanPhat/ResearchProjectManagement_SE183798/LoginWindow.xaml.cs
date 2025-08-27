using BAL.Service;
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

namespace ResearchProjectManagement_SE183798
{
    /// <summary>
    /// Interaction logic for LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window
    {
        private readonly UserAccountService userAccountService;
        public LoginWindow()
        {
            InitializeComponent();
            userAccountService = new UserAccountService();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var email = txtEmail.Text;
            var password = pwdPassword.Password;
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both email and password.", "Login error", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            bool isValidUser = userAccountService.ValidateUser(email, password);
            if (isValidUser)
            {
                if (!userAccountService.ValidateRole(email))
                {
                    MessageBox.Show("You have no permission to access this function!");
                    return;
                }
                int role = userAccountService.GetUserRole(email);
                ResearchProjectManagementWindow researchProjectManagementWindow = new ResearchProjectManagementWindow(role);
               researchProjectManagementWindow.Show();
               this.Close();
            }
            else
            {
                MessageBox.Show("Invalid Email or Password. Please try again.", "Login Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}
