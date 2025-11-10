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

namespace _422_Aksenova_Zhukov.Pages
{
    /// <summary>
    /// Логика взаимодействия для UsersTabPages.xaml
    /// </summary>
    public partial class UsersTabPages : Page
    {
        public UsersTabPages()
        {
            InitializeComponent();
            DataGridUser.ItemsSource = Zhukov_DB_PaymentEntities.GetContext().User.ToList();
            this.IsVisibleChanged += Page_IsVisibleChanged;
        }
        private void Page_IsVisibleChanged(object sender, DependencyPropertyChangedEventArgs e)
        {
            if (Visibility == Visibility.Visible)
            {
                Zhukov_DB_PaymentEntities.GetContext().ChangeTracker.Entries().ToList().ForEach(x =>
               x.Reload());
                DataGridUser.ItemsSource = Zhukov_DB_PaymentEntities.GetContext().User.ToList();
            }
        }
        private void ButtonAdd_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.Navigate(new AddUserPage(null));
        }
        private void ButtonDel_Click(object sender, RoutedEventArgs e)
        {
            var usersForRemoving =
           DataGridUser.SelectedItems.Cast<User>().ToList();
            if (MessageBox.Show($"Вы точно хотите удалить записи в количестве { usersForRemoving.Count()} элементов ? ", "Внимание",
       MessageBoxButton.YesNo, MessageBoxImage.Question) ==
       MessageBoxResult.Yes)
 {
                try
                {

                    Zhukov_DB_PaymentEntities.GetContext().User.RemoveRange(usersForRemoving);
                    Zhukov_DB_PaymentEntities.GetContext().SaveChanges();
                    MessageBox.Show("Данные успешно удалены!");
                    DataGridUser.ItemsSource =
                   Zhukov_DB_PaymentEntities.GetContext().User.ToList();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message.ToString());
                }
            }
        }
        private void ButtonEdit_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Pages.AddUserPage((sender as
           Button).DataContext as User));
        }
    }

}
