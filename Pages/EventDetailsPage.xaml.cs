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
using System.IO;

namespace UP_Mozgunova_422.Pages
{
    public partial class EventDetailsPage : Page
    {
        private int _eventId;

        public EventDetailsPage(int eventId)
        {
            InitializeComponent();
            _eventId = eventId;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadEventData();
        }

        private void LoadEventData()
        {
            try
            {
                using (var context = new ConferenceManagementEntities())
                {
                    var eventItem = context.Events
                        .Include("Cities")
                        .Include("Directions")
                        .Include("Activities")
                        .FirstOrDefault(e => e.EventID == _eventId);

                    if (eventItem != null)
                    {
                        EventNameText.Text = eventItem.EventName;
                        EventDateText.Text = $"{eventItem.StartDate:dd.MM.yyyy} - {eventItem.EndDate:dd.MM.yyyy}";
                        EventCityText.Text = eventItem.Cities?.CityName ?? "Не указан";
                        EventDirectionText.Text = eventItem.Directions?.DirectionName ?? "Не указано";
                        EventDescriptionText.Text = eventItem.Description ?? "Описание отсутствует";

                        var duration = (eventItem.EndDate - eventItem.StartDate).Days + 1;
                        EventDurationText.Text = $"{duration} день(дней)";

                        LoadEventLogo(eventItem.LogoPath);

                        var activities = eventItem.Activities
                            .OrderBy(a => a.DayNumber)
                            .ThenBy(a => a.StartTime)
                            .ToList();

                        ActivitiesItemsControl.ItemsSource = activities;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных мероприятия: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadEventLogo(string logoPath)
        {
            if (!string.IsNullOrEmpty(logoPath))
            {
                try
                {
                    string appPath = AppDomain.CurrentDomain.BaseDirectory;
                    string fullPath = System.IO.Path.Combine(appPath, "Images", logoPath);

                    if (File.Exists(fullPath))
                    {
                        var bitmap = new BitmapImage();
                        bitmap.BeginInit();
                        bitmap.UriSource = new Uri(fullPath, UriKind.Absolute);
                        bitmap.CacheOption = BitmapCacheOption.OnLoad;
                        bitmap.EndInit();
                        EventLogoImage.Source = bitmap;
                    }
                }
                catch { }
            }
        }

        private void BackButtonClick(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack)
                NavigationService.GoBack();
        }
    }
}
