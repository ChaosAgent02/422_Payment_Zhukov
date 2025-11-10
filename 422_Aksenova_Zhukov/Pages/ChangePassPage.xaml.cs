using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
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
    /// Логика взаимодействия для ChangePassPage.xaml
    /// </summary>
    public partial class ChangePassPage : Page
    {
        public ChangePassPage()
        {
            InitializeComponent();
        }
        public static string GetHash(string password)
        {
            using (var hash = SHA1.Create())
            {
                return string.Concat(hash.ComputeHash(Encoding.UTF8.GetBytes(password)).Select(x => x.ToString("X2")));
            }
        }

        private void ChangePass_Click(object sender, RoutedEventArgs e)
        {
            bool correct = true;

            if (string.IsNullOrEmpty(LoginTxt.Text) ||
                string.IsNullOrEmpty(OldPass.Password) ||
                string.IsNullOrEmpty(NewPass.Password) ||
                string.IsNullOrEmpty(CheckPass.Password))
            {
                MessageBox.Show("Заполните все поля!");
                correct = false;
                return;
            }

            using (var db = new Zhukov_DB_PaymentEntities())
            {
                var user = db.User.FirstOrDefault(u => u.Login == LoginTxt.Text);

                if (user == null)
                {
                    MessageBox.Show("Пользователь с таким логином не найден!");
                    correct = false;
                    return;
                }

                string hashedOldPassword = GetHash(OldPass.Password);
                if (user.Password != hashedOldPassword)
                {
                    MessageBox.Show("Старый пароль неверен!");
                    correct = false;
                    return;
                }

                if (NewPass.Password.Length < 6)
                {
                    MessageBox.Show("Пароль слишком короткий, должно быть минимум 6 символов!");
                    correct = false;
                    return;
                }

                bool en = true;
                bool number = false;

                for (int i = 0; i < NewPass.Password.Length; i++)
                {
                    if (NewPass.Password[i] >= '0' && NewPass.Password[i] <= '9')
                        number = true;
                    else if (!((NewPass.Password[i] >= 'A' && NewPass.Password[i] <= 'Z') ||
                              (NewPass.Password[i] >= 'a' && NewPass.Password[i] <= 'z')))
                        en = false;
                }

                if (!en)
                {
                    MessageBox.Show("Используйте только английскую раскладку!");
                    correct = false;
                    return;
                }
                else if (!number)
                {
                    MessageBox.Show("Добавьте хотя бы одну цифру!");
                    correct = false;
                    return;
                }

                if (NewPass.Password != CheckPass.Password)
                {
                    MessageBox.Show("Новые пароли не совпадают!");
                    correct = false;
                    return;
                }

                if (OldPass.Password == NewPass.Password)
                {
                    MessageBox.Show("Новый пароль должен отличаться от старого!");
                    correct = false;
                    return;
                }

                if (correct)
                {
                    try
                    {
                        user.Password = GetHash(NewPass.Password);
                        db.SaveChanges();

                        MessageBox.Show("Пароль успешно изменен!");
                        ClearFields();
                        NavigationService?.Navigate(new AuthPage());
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при изменении пароля: {ex.Message}");
                    }
                }
            }
        }
        private void ClearFields()
        {
            LoginTxt.Clear();
            OldPass.Clear();
            NewPass.Clear();
            CheckPass.Clear();
        }
        private void PasswordBox_PreviewExecuted(object sender, ExecutedRoutedEventArgs e)
        {
            if (e.Command == ApplicationCommands.Copy ||
                e.Command == ApplicationCommands.Cut ||
                e.Command == ApplicationCommands.Paste)
            {
                e.Handled = true;
            }
        }
    }
}
