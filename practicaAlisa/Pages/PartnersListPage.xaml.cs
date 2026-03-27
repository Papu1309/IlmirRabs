using IlmirRab.Model;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace IlmirRab.Pages
{
    public partial class PartnersListPage : Page
    {
        public PartnersListPage()
        {
            InitializeComponent();
            LoadPartners();
        }
        public void LoadPartners()
        {
            PartnersLW.ItemsSource = ConnectionClass.entities.Partners.ToList();
            StatusText.Text = $"Всего: {ConnectionClass.entities.Partners.Count()}";
        }
        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new PartnersAddEditPage(new Partners()));
        }

        private void EditBtn_Click(object sender, RoutedEventArgs e)
        {
            var selPartner = PartnersLW.SelectedItem as Partners;
            if (selPartner != null)
            {
                NavigationService.Navigate(new PartnersAddEditPage(selPartner));
            }
            else
            {
                MessageBox.Show("Дурачек? у тебя не выбран партнер для редактирования");
            }
        }

        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            var selPartner = PartnersLW.SelectedItem as Partners;
            if (selPartner == null)
            {
                MessageBox.Show("Выберите партнера");
                return;
            }

            var result = MessageBox.Show($"Удалить {selPartner.NamePartner}?", "Подтверждение",
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                ConnectionClass.entities.Partners.Remove(selPartner);
                ConnectionClass.entities.SaveChanges();
                LoadPartners();
                MessageBox.Show("Удалено");
            }
        }
        private void HistoryBtn_Click(object sender, RoutedEventArgs e)
        {
            var selPartner = PartnersLW.SelectedItem as Partners;
            if (selPartner != null)
            {
                NavigationService.Navigate(new SaleHistoryPage(selPartner.Id_partner, selPartner.NamePartner));
            }
            else
            {
                MessageBox.Show("Выберите партнера");
            }
        }
        private void SearchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            string search = SearchBox.Text.ToLower();
            var all = ConnectionClass.entities.Partners.ToList();
            var filtered = all.Where(p => p.NamePartner != null && p.NamePartner.ToLower().Contains(search)).ToList();
            PartnersLW.ItemsSource = filtered;
            StatusText.Text = $"Найдено: {filtered.Count}";
        }
        private void SortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            string search = SearchBox.Text.ToLower();
            var all = ConnectionClass.entities.Partners.ToList();
            var filtered = all.Where(p => p.NamePartner != null && p.NamePartner.ToLower().Contains(search)).ToList();

            string sort = (SortComboBox.SelectedItem as ComboBoxItem)?.Content.ToString();

            if (sort == "По имени (А-Я)")
                filtered = filtered.OrderBy(p => p.NamePartner).ToList();
            else if (sort == "По имени (Я-А)")
                filtered = filtered.OrderByDescending(p => p.NamePartner).ToList();
            else if (sort == "По рейтингу от худшего к лучшему")
                filtered = filtered.OrderBy(p => p.Raiting).ToList();
            else if (sort == "По рейтингу от лучшего к худшему")
                filtered = filtered.OrderByDescending(p => p.Raiting).ToList();

            PartnersLW.ItemsSource = filtered;
            StatusText.Text = $"Найдено: {filtered.Count}";
        }
        private void LogoutBtn_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new LoginPage());
        }
    }
}