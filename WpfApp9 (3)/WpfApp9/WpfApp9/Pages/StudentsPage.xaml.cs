using System;
using System.Collections.Generic;
using System.ComponentModel;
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
    /// Логика взаимодействия для StudentsPage.xaml
    /// </summary>
    public partial class StudentsPage : Page
    {
        public StudentsPage()
        {
            InitializeComponent();
            LvStud.ItemsSource=ConnectionClass.connect.Students.ToList();
            Refresh();
        }
        public void Refresh()
        {
            LvStud.ItemsSource = null;
            LvStud.ItemsSource = ConnectionClass.connect.Students.ToList();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
                if (MessageBox.Show("Удалить?", "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.No)
                {
                    return;
                }
                else
                {
                    var d = (sender as Button).DataContext as DBModel.Students; 
                    if (d != null)
                    {
                        ConnectionClass.connect.Students.Remove(d); 
                        ConnectionClass.connect.SaveChanges(); 
                                                               
                        Refresh();
                        MessageBox.Show($"Студент {d.Surname} {d.Name} {d.Patronumic} отчислен", "Отчисление", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            var selectedStudent = LvStud.SelectedItem as DBModel.Students;

            if (selectedStudent == null)
            {
                MessageBox.Show("Выберите студента для редактирования", "Внимание",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }


            NavigationService.Navigate(new EditPage(selectedStudent));
        }
    }
}
