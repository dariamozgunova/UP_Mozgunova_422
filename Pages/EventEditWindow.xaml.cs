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
using Microsoft.Win32;
using System.IO;
namespace UP_Mozgunova_422.Pages
{
    public partial class EventEditWindow : Window
    {
        private Events _event;
        private string _originalImagePath;
        private string _selectedImagePath;
        private bool _isEditMode;
        private readonly string _resourcesPath;
        private List<Directions> _directions;
        private List<Cities> _cities;

        public EventEditWindow(Events eventItem = null)
        {
            InitializeComponent();
            _event = eventItem;
            _isEditMode = _event != null;

            string projectRootPath = System.IO.Path.GetFullPath(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\"));
            _resourcesPath = System.IO.Path.Combine(projectRootPath, "Images");

            InitializeWindow();
            LoadData();
            LoadEventData();
        }

        private void InitializeWindow()
        {
            if (_isEditMode)
            {
                Title = "Редактирование мероприятия";
                TitleTextBlock.Text = "Редактирование мероприятия";
                EventIdPanel.Visibility = Visibility.Visible;
                DeleteButton.Visibility = Visibility.Visible;
            }
            else
            {
                Title = "Добавление мероприятия";
                TitleTextBlock.Text = "Добавление мероприятия";
                EventIdPanel.Visibility = Visibility.Collapsed;
                DeleteButton.Visibility = Visibility.Collapsed;
            }
        }

        private void LoadData()
        {
            try
            {
                using (var context = new ConferenceManagementEntities())
                {
                    _directions = context.Directions.ToList();
                    _cities = context.Cities.ToList();

                    DirectionComboBox.ItemsSource = _directions;
                    CityComboBox.ItemsSource = _cities;

                    DirectionComboBox.DisplayMemberPath = "DirectionName";
                    DirectionComboBox.SelectedValuePath = "DirectionID";

                    CityComboBox.DisplayMemberPath = "CityName";
                    CityComboBox.SelectedValuePath = "CityID";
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

        private void LoadEventData()
        {
            if (!_isEditMode) return;

            try
            {
                EventIdTextBox.Text = _event.EventID.ToString();
                EventNameTextBox.Text = _event.EventName;

                DirectionComboBox.SelectedValue = _event.DirectionID;
                CityComboBox.SelectedValue = _event.CityID;

                DescriptionTextBox.Text = _event.Description;
                StartDatePicker.SelectedDate = _event.StartDate;
                EndDatePicker.SelectedDate = _event.EndDate;

                if (!string.IsNullOrEmpty(_event.LogoPath))
                {
                    _originalImagePath = _event.LogoPath;
                    LoadEventImage(_event.LogoPath);
                }
                else
                {
                    LoadPlaceholderImage();
                }
            }
            catch
            {
                MessageBox.Show("Ошибка загрузки данных мероприятия.",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadEventImage(string imageName)
        {
            try
            {
                string fullPath = System.IO.Path.Combine(_resourcesPath, imageName);

                if (File.Exists(fullPath))
                {
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(fullPath, UriKind.Absolute);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();
                    EventImage.Source = bitmap;
                }
                else
                {
                    LoadPlaceholderImage();
                }
            }
            catch
            {
                LoadPlaceholderImage();
            }
        }

        private void LoadPlaceholderImage()
        {
            try
            {
                string placeholderPath = System.IO. Path.Combine(_resourcesPath, "logo.png");
                if (File.Exists(placeholderPath))
                {
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(placeholderPath, UriKind.Absolute);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();
                    EventImage.Source = bitmap;
                }
                else
                {
                    EventImage.Source = null;
                }
            }
            catch
            {
                EventImage.Source = null;
            }
        }

        private bool ValidateForm()
        {
            bool isValid = true;
            ResetErrors();

            if (string.IsNullOrWhiteSpace(EventNameTextBox.Text))
            {
                ShowError(EventNameErrorTextBlock, "Введите название мероприятия");
                isValid = false;
            }

            if (DirectionComboBox.SelectedItem == null)
            {
                ShowError(DirectionErrorTextBlock, "Выберите направление мероприятия");
                isValid = false;
            }

            if (CityComboBox.SelectedItem == null)
            {
                ShowError(CityErrorTextBlock, "Выберите город проведения");
                isValid = false;
            }

            if (StartDatePicker.SelectedDate == null)
            {
                ShowError(StartDateErrorTextBlock, "Укажите дату начала");
                isValid = false;
            }

            if (EndDatePicker.SelectedDate == null)
            {
                ShowError(EndDateErrorTextBlock, "Укажите дату окончания");
                isValid = false;
            }

            if (StartDatePicker.SelectedDate != null && EndDatePicker.SelectedDate != null)
            {
                if (EndDatePicker.SelectedDate.Value < StartDatePicker.SelectedDate.Value)
                {
                    ShowError(EndDateErrorTextBlock, "Дата окончания не может быть раньше даты начала");
                    isValid = false;
                }
            }

            return isValid;
        }

        private void ResetErrors()
        {
            EventNameErrorTextBlock.Visibility = Visibility.Collapsed;
            DirectionErrorTextBlock.Visibility = Visibility.Collapsed;
            CityErrorTextBlock.Visibility = Visibility.Collapsed;
            StartDateErrorTextBlock.Visibility = Visibility.Collapsed;
            EndDateErrorTextBlock.Visibility = Visibility.Collapsed;
        }

        private void ShowError(TextBlock errorControl, string message)
        {
            errorControl.Text = message;
            errorControl.Visibility = Visibility.Visible;
        }

        private void SelectImageButtonClick(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "Изображения (*.jpg;*.jpeg;*.png;*.bmp;*.gif)|*.jpg;*.jpeg;*.png;*.bmp;*.gif|Все файлы (*.*)|*.*",
                Title = "Выберите логотип мероприятия"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                try
                {
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(openFileDialog.FileName, UriKind.Absolute);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();
                    EventImage.Source = bitmap;

                    _selectedImagePath = openFileDialog.FileName;
                }
                catch
                {
                    MessageBox.Show("Ошибка загрузки изображения.",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void RemoveImageButtonClick(object sender, RoutedEventArgs e)
        {
            LoadPlaceholderImage();
            _selectedImagePath = null;
        }

        private void SaveButtonClick(object sender, RoutedEventArgs e)
        {
            if (!ValidateForm()) return;

            try
            {
                using (var context = new ConferenceManagementEntities())
                {
                    Events eventToSave;

                    if (_isEditMode)
                    {
                        eventToSave = context.Events.Find(_event.EventID);
                        if (eventToSave == null)
                        {
                            MessageBox.Show("Мероприятие не найдено в базе данных.",
                                "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                            DialogResult = false;
                            Close();
                            return;
                        }
                    }
                    else
                    {
                        eventToSave = new Events();
                        context.Events.Add(eventToSave);
                    }

                    eventToSave.EventName = EventNameTextBox.Text.Trim();
                    eventToSave.DirectionID = (int)DirectionComboBox.SelectedValue;
                    eventToSave.CityID = (int)CityComboBox.SelectedValue;
                    eventToSave.StartDate = StartDatePicker.SelectedDate.Value;
                    eventToSave.EndDate = EndDatePicker.SelectedDate.Value;
                    eventToSave.Description = DescriptionTextBox.Text.Trim();

                    if (!string.IsNullOrEmpty(_selectedImagePath))
                    {
                        string newImageName = SaveImage(_selectedImagePath);

                        if (!string.IsNullOrEmpty(_originalImagePath) && _originalImagePath != newImageName)
                        {
                            DeleteOldImage(_originalImagePath);
                        }

                        eventToSave.LogoPath = newImageName;
                    }
                    else if (_selectedImagePath == null && string.IsNullOrEmpty(_originalImagePath))
                    {
                        eventToSave.LogoPath = null;
                    }
                    else if (_selectedImagePath == null && !string.IsNullOrEmpty(_originalImagePath))
                    {
                        DeleteOldImage(_originalImagePath);
                        eventToSave.LogoPath = null;
                    }

                    context.SaveChanges();

                    MessageBox.Show(
                        _isEditMode ? "Мероприятие успешно обновлено!" : "Мероприятие успешно добавлено!",
                        "Успех",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    DialogResult = true;
                    Close();
                }
            }
            catch
            {
                MessageBox.Show("Ошибка сохранения мероприятия.",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private string SaveImage(string sourcePath)
        {
            try
            {
                if (!Directory.Exists(_resourcesPath))
                {
                    Directory.CreateDirectory(_resourcesPath);
                }

                string extension = System.IO.Path.GetExtension(sourcePath).ToLower();
                string newFileName = $"event_{DateTime.Now:yyyyMMddHHmmssfff}{extension}";
                string destinationPath =System.IO.Path.Combine(_resourcesPath, newFileName);

                File.Copy(sourcePath, destinationPath, true);

                return newFileName;
            }
            catch
            {
                throw new Exception("Ошибка сохранения изображения.");
            }
        }

        private void DeleteOldImage(string imageName)
        {
            try
            {
                string imagePath = System.IO.Path.Combine(_resourcesPath, imageName);
                if (File.Exists(imagePath))
                {
                    File.Delete(imagePath);
                }
            }
            catch { }
        }

        private void DeleteButtonClick(object sender, RoutedEventArgs e)
        {
            if (!_isEditMode) return;

            var result = MessageBox.Show(
                "Вы уверены, что хотите удалить это мероприятие?\n\n" +
                "Внимание: это действие нельзя отменить!\n" +
                "Мероприятие, в котором уже есть активности, удалить нельзя.",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes) return;

            try
            {
                using (var context = new ConferenceManagementEntities())
                {
                    bool hasActivities = context.Activities.Any(a => a.EventID == _event.EventID);

                    if (hasActivities)
                    {
                        MessageBox.Show(
                            "Невозможно удалить мероприятие, так как в нем есть активности.\n" +
                            "Сначала удалите все активности этого мероприятия.",
                            "Ошибка удаления",
                            MessageBoxButton.OK,
                            MessageBoxImage.Error);
                        return;
                    }

                    var eventToDelete = context.Events.Find(_event.EventID);
                    if (eventToDelete != null)
                    {
                        if (!string.IsNullOrEmpty(eventToDelete.LogoPath))
                        {
                            DeleteOldImage(eventToDelete.LogoPath);
                        }

                        context.Events.Remove(eventToDelete);
                        context.SaveChanges();

                        MessageBox.Show(
                            "Мероприятие успешно удалено!",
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
                MessageBox.Show("Ошибка удаления мероприятия.",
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
