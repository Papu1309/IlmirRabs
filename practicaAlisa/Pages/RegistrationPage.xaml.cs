using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using IlmirRab.Model;

namespace IlmirRab.Pages
{
    public partial class RegistrationPage : Page
    {
        public RegistrationPage()
        {
            InitializeComponent();
            LoadComboxes();
        }
        private void LoadComboxes()
        {
            try
            {
                familyStatusCombo.ItemsSource = ConnectionClass.entities.FamilyStatus.ToList();
                healthCombo.ItemsSource = ConnectionClass.entities.Health.ToList();
                positionCombo.ItemsSource = ConnectionClass.entities.Role.ToList();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private void registration_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(login.Text) ||
                string.IsNullOrWhiteSpace(password.Password) ||
                string.IsNullOrWhiteSpace(surname.Text) ||
                string.IsNullOrWhiteSpace(name.Text) ||
                birthday.SelectedDate == null ||
                string.IsNullOrWhiteSpace(passportSeries.Text) ||
                string.IsNullOrWhiteSpace(passportNumber.Text) ||
                familyStatusCombo.SelectedItem == null ||
                healthCombo.SelectedItem == null ||
                positionCombo.SelectedItem == null)
            {
                MessageBox.Show("Дурачек, заполните все поля!", "Ошибка регистрации",
                          MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (password.Password != confirmPassword.Password)
            {
                MessageBox.Show("Дурачек, пароли не совпадают!", "Ошибка регистрации",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            try
            {
                Employee employeeObj = new Employee
                {
                    Surname = surname.Text.Trim(),
                    Name = name.Text.Trim(),
                    Patronumic = string.IsNullOrWhiteSpace(patronymic.Text) ? " " : patronymic.Text.Trim(),
                    Birthday = birthday.SelectedDate.Value,
                    PassportSeria = passportSeries.Text.Trim(),
                    PassportNumber = passportNumber.Text.Trim(),
                    Id_family = (int)familyStatusCombo.SelectedValue,
                    Id_health = (int)healthCombo.SelectedValue,
                    Id_role = (int)positionCombo.SelectedValue
                };

                ConnectionClass.entities.Employee.Add(employeeObj);
                ConnectionClass.entities.SaveChanges();

                Logins loginObj = new Logins
                {
                    Login = login.Text.Trim(),
                    Password = password.Password.Trim(),
                    Id_user = employeeObj.Id_employee
                };

                ConnectionClass.entities.Logins.Add(loginObj);
                ConnectionClass.entities.SaveChanges();

                MessageBox.Show("Молодец, данные успешно добавлены", "Уведомление",
                    MessageBoxButton.OK, MessageBoxImage.Information);

                NavigationService.Navigate(new LoginPage());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Инвалид, у тебя ошибка: {ex.Message}", "Ошибка регистрации",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }
        private void back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}