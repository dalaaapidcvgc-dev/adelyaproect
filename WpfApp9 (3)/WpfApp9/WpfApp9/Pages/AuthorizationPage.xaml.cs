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
using WpfApp9.Classes;
using WpfApp9.DBModel;
using WpfApp9.Pages;

namespace WpfApp9.Pages
{
    /// <summary>
    /// Логика взаимодействия для AuthorizationPage.xaml
    /// </summary>
    public partial class AuthorizationPage : Page
    {
        public AuthorizationPage()
        {
            InitializeComponent();
        }

        private void BtnAuth_Click(object sender, RoutedEventArgs e)
        {
 
                try
                {
 
                    if (string.IsNullOrWhiteSpace(TxtLogin.Text) || string.IsNullOrWhiteSpace(TxtPassword.Password))
                    {
                        MessageBox.Show("Заполните логин и пароль!!!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                    else
                    {
                    
                        var u = ConnectionClass.connect.Login_Password_Stud.Where(d => d.Login == TxtLogin.Text && d.Password == TxtPassword.Password).FirstOrDefault();
                        if (u != null)
                        {
                            var z = u.Students.FirstOrDefault();
                  
                            if (u.ID_Log_Pass_Stud == z.ID_Log_Pass_Stud) 
                            {
                                MessageBox.Show($"Добро пожаловать {z.Surname} {z.Name} {z.Patronumic}", "Авторизация прошла успешно", MessageBoxButton.OK, MessageBoxImage.Information);
                                NavigationService.Navigate(new StudentsPage());
                            }
                            else
                            {
                                MessageBox.Show("Логин или пароль неверный!!!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Information);
                            }
                        }
                        else
                        {
                            MessageBox.Show("Логин или пароль неверный!!!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Information);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"{ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            App.Current.MainWindow.Close();
        }
    }
}
