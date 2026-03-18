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
    /// Логика взаимодействия для EditPage.xaml
    /// </summary>
    public partial class EditPage : Page
    {
        DBModel.Students stud;
        public EditPage(DBModel.Students _stud)
        {
            InitializeComponent();
            stud = _stud;
                this.DataContext = stud; 
            CmbxGroup.ItemsSource = ConnectionClass.connect.Group.ToList(); 
    
                
        }

        private void CmbxGroup_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
                var g = CmbxGroup.SelectedItem as Group;
                if (g != null)
                {
 
                    TxtNumber.Text = g.Number;

                    TxtSpec.Text = ConnectionClass.connect.Speciality.Where(z => z.ID_Specialty == g.ID_Specialty).FirstOrDefault().Name_Speciality;
                
            }
        }
    

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
       
                var a = ConnectionClass.connect.Students.Where(z => z.ID_Stud == stud.ID_Stud).FirstOrDefault();

                a.Surname = TxtSurname.Text;
                a.Name = TxtName.Text;
                a.Patronumic = TxtPatronumic.Text;
                a.ID_Group = ((Group)CmbxGroup.SelectedItem).ID_Group;
                ConnectionClass.connect.SaveChanges();
                MessageBox.Show("Изменения сохранены", "Изменение данных", MessageBoxButton.OK, MessageBoxImage.Information);
            

            
        }

        private void BtnBack_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
