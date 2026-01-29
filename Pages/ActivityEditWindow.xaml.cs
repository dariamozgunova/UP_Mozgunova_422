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

namespace UP_Mozgunova_422.Pages
{
    public partial class ActivityEditWindow : Window
    {
        private Activities _activity;
        private bool _isEditMode;
        private List<Events> _events;
        private List<Users> _moderators;
        private List<TimeSpan> _availableTimeSlots;

        public ActivityEditWindow(Activities activity = null)
        {
            InitializeComponent();
            _activity = activity;
            _isEditMode = _activity != null;

            InitializeWindow();
            LoadData();
            LoadActivityData();
        }

        private void InitializeWindow()
        {
            if (_isEditMode)
            {
                Title = "Редактирование активности";
                TitleTextBlock.Text = "Редактирование активности";
                ActivityIdPanel.Visibility = Visibility.Visible;
                DeleteButton.Visibility = Visibility.Visible;
            }
            else
            {
                Title = "Добавление активности";
                TitleTextBlock.Text = "Добавление активности";
                ActivityIdPanel.Visibility = Visibility.Collapsed;
                DeleteButton.Visibility = Visibility.Collapsed;
            }
        }

        private void LoadData()
        {
            try
            {
                using (var context = new ConferenceManagementEntities())
                {
                    _events = context.Events.ToList();
                    _moderators = context.Users.Where(u => u.RoleID == 3).ToList();

                    EventComboBox.ItemsSource = _events;
                    EventComboBox.DisplayMemberPath = "EventName";
                    EventComboBox.SelectedValuePath = "EventID";

                    ModeratorComboBox.ItemsSource = _moderators;
                    ModeratorComboBox.DisplayMemberPath = "FullName";
                    ModeratorComboBox.SelectedValuePath = "UserID";

                    EventComboBox.SelectionChanged += EventComboBox_SelectionChanged;
                }
            }
            catch
            {
                MessageBox.Show("Не удалось подключиться к базе данных.",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                DialogResult = false;
                Close();
            }
        }

        private void LoadActivityData()
        {
            if (!_isEditMode) return;

            try
            {
                ActivityIdTextBox.Text = _activity.ActivityID.ToString();
                ActivityNameTextBox.Text = _activity.ActivityName;
                DescriptionTextBox.Text = _activity.Description;

                EventComboBox.SelectedValue = _activity.EventID;

                if (_activity.DayNumber > 0)
                {
                    foreach (ComboBoxItem item in DayNumberComboBox.Items)
                    {
                        if (item.Content.ToString() == _activity.DayNumber.ToString())
                        {
                            DayNumberComboBox.SelectedItem = item;
                            break;
                        }
                    }
                }

                if (_activity.ModeratorUserID.HasValue)
                {
                    ModeratorComboBox.SelectedValue = _activity.ModeratorUserID.Value;
                }

                LoadAvailableTimeSlots(_activity.EventID);
                SelectStartTime(_activity.StartTime);
            }
            catch
            {
                MessageBox.Show("Ошибка загрузки данных активности.",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void EventComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (EventComboBox.SelectedItem is Events selectedEvent)
            {
                LoadAvailableTimeSlots(selectedEvent.EventID);
            }
        }

        private void LoadAvailableTimeSlots(int eventId)
        {
            try
            {
                using (var context = new ConferenceManagementEntities())
                {
                    var selectedEvent = context.Events.Find(eventId);
                    if (selectedEvent == null) return;

                    var activities = context.Activities
                        .Where(a => a.EventID == eventId)
                        .OrderBy(a => a.DayNumber)
                        .ThenBy(a => a.StartTime)
                        .ToList();

                    _availableTimeSlots = CalculateAvailableTimeSlots(selectedEvent, activities);

                    StartTimeComboBox.Items.Clear();
                    foreach (var timeSlot in _availableTimeSlots)
                    {
                        StartTimeComboBox.Items.Add(timeSlot.ToString(@"hh\:mm"));
                    }

                    if (_availableTimeSlots.Count > 0)
                    {
                        StartTimeComboBox.SelectedIndex = 0;
                    }

                    UpdateAvailableTimesText(selectedEvent, activities);
                }
            }
            catch { }
        }

        private List<TimeSpan> CalculateAvailableTimeSlots(Events selectedEvent, List<Activities> existingActivities)
        {
            var availableSlots = new List<TimeSpan>();

            TimeSpan dayStart = new TimeSpan(9, 0, 0);
            TimeSpan dayEnd = new TimeSpan(18, 0, 0);
            TimeSpan activityDuration = new TimeSpan(1, 30, 0);
            TimeSpan breakDuration = new TimeSpan(0, 15, 0);

            for (int day = 1; day <= 5; day++)
            {
                var dayActivities = existingActivities.Where(a => a.DayNumber == day).OrderBy(a => a.StartTime).ToList();

                TimeSpan currentTime = dayStart;
                int activityIndex = 0;

                while (currentTime + activityDuration <= dayEnd)
                {
                    bool timeSlotAvailable = true;

                    if (_isEditMode && _activity != null && _activity.DayNumber == day && _activity.StartTime == currentTime)
                    {
                        availableSlots.Add(currentTime);
                        currentTime = currentTime.Add(activityDuration).Add(breakDuration);
                        continue;
                    }

                    if (activityIndex < dayActivities.Count)
                    {
                        var nextActivity = dayActivities[activityIndex];

                        if (currentTime + activityDuration > nextActivity.StartTime)
                        {
                            currentTime = nextActivity.StartTime.Add(new TimeSpan(nextActivity.DurationMinutes / 60, nextActivity.DurationMinutes % 60, 0)).Add(breakDuration);
                            activityIndex++;
                            continue;
                        }
                    }

                    availableSlots.Add(currentTime);
                    currentTime = currentTime.Add(activityDuration).Add(breakDuration);
                }
            }

            return availableSlots;
        }

        private void UpdateAvailableTimesText(Events selectedEvent, List<Activities> activities)
        {
            if (activities.Count == 0)
            {
                AvailableTimesTextBlock.Text = $"Для мероприятия '{selectedEvent.EventName}' доступны все временные интервалы с 9:00 до 18:00.";
            }
            else
            {
                AvailableTimesTextBlock.Text = $"Доступные временные интервалы с учетом существующих активностей и перерывов в 15 минут.";
            }
        }

        private void SelectStartTime(TimeSpan startTime)
        {
            string timeString = startTime.ToString(@"hh\:mm");

            for (int i = 0; i < StartTimeComboBox.Items.Count; i++)
            {
                if (StartTimeComboBox.Items[i].ToString() == timeString)
                {
                    StartTimeComboBox.SelectedIndex = i;
                    return;
                }
            }
        }

        private bool ValidateForm()
        {
            bool isValid = true;
            ResetErrors();

            if (string.IsNullOrWhiteSpace(ActivityNameTextBox.Text))
            {
                ShowError(ActivityNameErrorTextBlock, "Введите название активности");
                isValid = false;
            }

            if (EventComboBox.SelectedItem == null)
            {
                ShowError(EventErrorTextBlock, "Выберите мероприятие");
                isValid = false;
            }

            if (DayNumberComboBox.SelectedItem == null)
            {
                ShowError(DayNumberErrorTextBlock, "Выберите день мероприятия");
                isValid = false;
            }

            if (StartTimeComboBox.SelectedItem == null)
            {
                ShowError(StartTimeErrorTextBlock, "Выберите время начала");
                isValid = false;
            }

            return isValid;
        }

        private void ResetErrors()
        {
            ActivityNameErrorTextBlock.Visibility = Visibility.Collapsed;
            EventErrorTextBlock.Visibility = Visibility.Collapsed;
            DayNumberErrorTextBlock.Visibility = Visibility.Collapsed;
            StartTimeErrorTextBlock.Visibility = Visibility.Collapsed;
        }

        private void ShowError(TextBlock errorControl, string message)
        {
            errorControl.Text = message;
            errorControl.Visibility = Visibility.Visible;
        }

        private void SaveButtonClick(object sender, RoutedEventArgs e)
        {
            if (!ValidateForm()) return;

            try
            {
                using (var context = new ConferenceManagementEntities())
                {
                    Activities activityToSave;

                    if (_isEditMode)
                    {
                        activityToSave = context.Activities.Find(_activity.ActivityID);
                        if (activityToSave == null)
                        {
                            MessageBox.Show("Активность не найдена в базе данных.",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                            DialogResult = false;
                            Close();
                            return;
                        }
                    }
                    else
                    {
                        activityToSave = new Activities();
                        context.Activities.Add(activityToSave);
                    }

                    activityToSave.ActivityName = ActivityNameTextBox.Text.Trim();
                    activityToSave.Description = DescriptionTextBox.Text.Trim();
                    activityToSave.EventID = (int)EventComboBox.SelectedValue;
                    activityToSave.DayNumber = int.Parse(((ComboBoxItem)DayNumberComboBox.SelectedItem).Content.ToString());

                    if (StartTimeComboBox.SelectedItem != null)
                    {
                        activityToSave.StartTime = TimeSpan.Parse(StartTimeComboBox.SelectedItem.ToString());
                    }

                    activityToSave.DurationMinutes = 90;

                    if (ModeratorComboBox.SelectedItem != null)
                    {
                        activityToSave.ModeratorUserID = (int)ModeratorComboBox.SelectedValue;
                    }
                    else
                    {
                        activityToSave.ModeratorUserID = null;
                    }

                    context.SaveChanges();

                    MessageBox.Show(
                        _isEditMode ? "Активность успешно обновлена!" : "Активность успешно добавлена!",
                        "Успех",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    DialogResult = true;
                    Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения активности: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DeleteButtonClick(object sender, RoutedEventArgs e)
        {
            if (!_isEditMode) return;

            var result = MessageBox.Show(
                "Вы уверены, что хотите удалить эту активность?\n\n" +
                "Внимание: это действие нельзя отменить!\n" +
                "Активность, для которой уже назначено жюри, удалить нельзя.",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes) return;

            try
            {
                using (var context = new ConferenceManagementEntities())
                {
                    bool hasJury = context.ActivityJury.Any(aj => aj.ActivityID == _activity.ActivityID);

                    if (hasJury)
                    {
                        MessageBox.Show(
                            "Невозможно удалить активность, так как для нее уже назначено жюри.\n" +
                            "Сначала удалите назначения жюри для этой активности.",
                            "Ошибка удаления",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error);
                        return;
                    }

                    var activityToDelete = context.Activities.Find(_activity.ActivityID);
                    if (activityToDelete != null)
                    {
                        context.Activities.Remove(activityToDelete);
                        context.SaveChanges();

                        MessageBox.Show(
                            "Активность успешно удалена!",
                            "Успех",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);

                        DialogResult = true;
                        Close();
                    }
                }
            }
            catch
            {
                MessageBox.Show("Ошибка удаления активности.",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CancelButtonClick(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}
