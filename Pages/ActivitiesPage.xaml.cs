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

namespace UP_Mozgunova_422.Pages
{
    public class EventFilterItem
    {
        public int EventID { get; set; }
        public string DisplayName { get; set; }
    }

    public partial class ActivitiesPage : Page
    {
        private List<Activities> _allActivities;
        private List<Activities> _filteredActivities;
        private List<Events> _events;

        public ActivitiesPage()
        {
            InitializeComponent();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                using (var context = new ConferenceManagementEntities())
                {
                    _allActivities = context.Activities
                        .Include("Events")
                        .Include("Events.Cities")
                        .Include("Users")
                        .Include("Users1")
                        .ToList();

                    _events = context.Events.ToList();

                    LoadEventFilter();
                    ApplyFilters();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки активностей: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadEventFilter()
        {
            EventFilterComboBox.Items.Clear();

            EventFilterComboBox.Items.Add(new EventFilterItem
            {
                EventID = 0,
                DisplayName = "Все мероприятия"
            });

            foreach (var eventItem in _events)
            {
                EventFilterComboBox.Items.Add(new EventFilterItem
                {
                    EventID = eventItem.EventID,
                    DisplayName = $"{eventItem.EventName} ({eventItem.StartDate:dd.MM.yyyy})"
                });
            }

            EventFilterComboBox.SelectedIndex = 0;
            SortComboBox.SelectedIndex = 0;
        }

        private void ApplyFilters()
        {
            if (_allActivities == null) return;

            _filteredActivities = _allActivities.ToList();

            ApplySearchFilter();
            ApplyEventFilter();
            ApplySorting();

            CreateActivityCards();
        }

        private void ApplySearchFilter()
        {
            string searchText = SearchTextBox?.Text?.ToLower()?.Trim();

            if (string.IsNullOrEmpty(searchText)) return;

            _filteredActivities = _filteredActivities.Where(a =>
                (a.ActivityName?.ToLower().Contains(searchText) ?? false) ||
                (a.Description?.ToLower().Contains(searchText) ?? false) ||
                (a.Events?.EventName?.ToLower().Contains(searchText) ?? false)
            ).ToList();
        }

        private void ApplyEventFilter()
        {
            if (EventFilterComboBox?.SelectedItem is EventFilterItem selectedItem)
            {
                if (selectedItem.EventID != 0)
                {
                    _filteredActivities = _filteredActivities
                        .Where(a => a.EventID == selectedItem.EventID)
                        .ToList();
                }
            }
        }

        private void ApplySorting()
        {
            if (SortComboBox?.SelectedItem is ComboBoxItem selectedItem)
            {
                switch (selectedItem.Content.ToString())
                {
                    case "По возрастанию":
                        _filteredActivities = _filteredActivities
                            .OrderBy(a => a.StartTime)
                            .ToList();
                        break;
                    case "По убыванию":
                        _filteredActivities = _filteredActivities
                            .OrderByDescending(a => a.StartTime)
                            .ToList();
                        break;
                }
            }
        }

        private void CreateActivityCards()
        {
            var stackPanel = new StackPanel();

            if (_filteredActivities == null || _filteredActivities.Count == 0)
            {
                var noActivitiesText = new TextBlock
                {
                    Text = "Активности не найдены",
                    FontSize = 16,
                    FontWeight = FontWeights.Bold,
                    Foreground = Brushes.Gray,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Margin = new Thickness(0, 20, 0, 0)
                };

                stackPanel.Children.Add(noActivitiesText);
            }
            else
            {
                foreach (var activity in _filteredActivities)
                {
                    var activityCard = CreateActivityCard(activity);
                    stackPanel.Children.Add(activityCard);
                }
            }

            ItemsControlActivities.ItemsSource = new List<UIElement> { stackPanel };
        }

        private Border CreateActivityCard(Activities activity)
        {
            var cardBorder = new Border();
            cardBorder.Style = (Style)FindResource("ActivityCardStyle");

            cardBorder.Cursor = Cursors.Hand;
            cardBorder.MouseLeftButtonDown += (s, e) =>
            {
                if (e.ClickCount == 1)
                {
                    OpenActivityEditForm(activity);
                }
            };

            var stackPanel = new StackPanel();

            var titleText = new TextBlock();
            titleText.Style = (Style)FindResource("ActivityTitleStyle");
            titleText.Text = activity.ActivityName;
            stackPanel.Children.Add(titleText);

            var eventText = new TextBlock();
            eventText.Style = (Style)FindResource("ActivityTextStyle");
            eventText.Text = $"Мероприятие: {activity.Events?.EventName ?? "Не указано"}";
            stackPanel.Children.Add(eventText);

            var timeText = new TextBlock();
            timeText.Style = (Style)FindResource("ActivityTextStyle");
            timeText.Text = $"Время: {activity.StartTime:hh\\:mm} ({activity.DurationMinutes} минут)";
            stackPanel.Children.Add(timeText);

            var dayText = new TextBlock();
            dayText.Style = (Style)FindResource("ActivityTextStyle");
            dayText.Text = $"День: {activity.DayNumber}";
            stackPanel.Children.Add(dayText);

            if (!string.IsNullOrEmpty(activity.Description))
            {
                var descText = new TextBlock();
                descText.Style = (Style)FindResource("ActivityTextStyle");
                descText.Text = $"Описание: {activity.Description}";
                descText.TextWrapping = System.Windows.TextWrapping.Wrap;
                stackPanel.Children.Add(descText);
            }

            var moderatorText = new TextBlock();
            moderatorText.Style = (Style)FindResource("ActivityTextStyle");
            moderatorText.Text = $"Модератор: {activity.Users?.FullName ?? "Не назначен"}";
            stackPanel.Children.Add(moderatorText);

            cardBorder.Child = stackPanel;
            return cardBorder;
        }

        private void AddActivityButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                foreach (Window window in Application.Current.Windows)
                {
                    if (window is ActivityEditWindow)
                    {
                        window.Activate();
                        return;
                    }
                }

                var editWindow = new ActivityEditWindow(null)
                {
                    Owner = Application.Current.MainWindow
                };

                var result = editWindow.ShowDialog();

                if (result == true)
                {
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка открытия формы создания активности: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OpenActivityEditForm(Activities activity)
        {
            try
            {
                foreach (Window window in Application.Current.Windows)
                {
                    if (window is ActivityEditWindow)
                    {
                        window.Activate();
                        return;
                    }
                }

                var editWindow = new ActivityEditWindow(activity)
                {
                    Owner = Application.Current.MainWindow
                };

                var result = editWindow.ShowDialog();

                if (result == true)
                {
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка открытия формы редактирования активности: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void SearchTextBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void EventFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void SortComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void ResetFiltersButton_Click(object sender, RoutedEventArgs e)
        {
            SearchTextBox.Text = "";
            EventFilterComboBox.SelectedIndex = 0;
            SortComboBox.SelectedIndex = 0;
        }
    }
}