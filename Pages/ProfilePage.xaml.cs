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
using Microsoft.Win32;
using System.IO;

namespace UP_Mozgunova_422.Pages
{
    public partial class ProfilePage : Page
    {
        private Users _currentUser;
        private string _originalImagePath;
        private string _selectedImagePath;
        private readonly string _resourcesPath;
        private List<Countries> _countries;

        public ProfilePage(Users user)
        {
            InitializeComponent();
            _currentUser = user;

            string projectRootPath = System.IO.Path.GetFullPath(System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, @"..\..\"));
            _resourcesPath = System.IO.Path.Combine(projectRootPath, "Images");
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadData();
            LoadUserData();
        }

        private void LoadData()
        {
            try
            {
                using (var context = new ConferenceManagementEntities())
                {
                    _countries = context.Countries.ToList();

                    CountryComboBox.ItemsSource = _countries;
                    CountryComboBox.DisplayMemberPath = "CountryName";
                    CountryComboBox.SelectedValuePath = "CountryID";
                }
            }
            catch
            {
                MessageBox.Show("Не удалось подключиться к базе данных.",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadUserData()
        {
            if (_currentUser != null)
            {
                IdNumberTextBox.Text = _currentUser.IdNumber;
                FullNameTextBox.Text = _currentUser.FullName;
                EmailTextBox.Text = _currentUser.Email;
                PhoneTextBox.Text = _currentUser.Phone;

                if (_currentUser.BirthDate.HasValue)
                {
                    BirthDatePicker.SelectedDate = _currentUser.BirthDate.Value;
                }

                if (_currentUser.CountryID.HasValue)
                {
                    CountryComboBox.SelectedValue = _currentUser.CountryID.Value;
                }

                if (!string.IsNullOrEmpty(_currentUser.Gender))
                {
                    foreach (ComboBoxItem item in GenderComboBox.Items)
                    {
                        if (item.Content.ToString() == _currentUser.Gender)
                        {
                            GenderComboBox.SelectedItem = item;
                            break;
                        }
                    }
                }

                if (!string.IsNullOrEmpty(_currentUser.PhotoPath))
                {
                    _originalImagePath = _currentUser.PhotoPath;
                    LoadUserPhoto(_currentUser.PhotoPath);
                }
                else
                {
                    LoadPlaceholderPhoto();
                }
            }
        }

        private void LoadUserPhoto(string imageName)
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
                    ProfilePhoto.Source = bitmap;
                }
                else
                {
                    LoadPlaceholderPhoto();
                }
            }
            catch
            {
                LoadPlaceholderPhoto();
            }
        }

        private void LoadPlaceholderPhoto()
        {
            try
            {
                string placeholderPath = System.IO.Path.Combine(_resourcesPath, "logo.png");
                if (File.Exists(placeholderPath))
                {
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(placeholderPath, UriKind.Absolute);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();
                    ProfilePhoto.Source = bitmap;
                }
                else
                {
                    ProfilePhoto.Source = null;
                }
            }
            catch
            {
                ProfilePhoto.Source = null;
            }
        }

        private void SelectPhotoButtonClick(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "Изображения (*.jpg;*.jpeg;*.png;*.bmp;*.gif)|*.jpg;*.jpeg;*.png;*.bmp;*.gif|Все файлы (*.*)|*.*",
                Title = "Выберите фотографию"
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
                    ProfilePhoto.Source = bitmap;

                    _selectedImagePath = openFileDialog.FileName;
                }
                catch
                {
                    MessageBox.Show("Ошибка загрузки изображения.",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void RemovePhotoButtonClick(object sender, RoutedEventArgs e)
        {
            LoadPlaceholderPhoto();
            _selectedImagePath = null;
        }

        private void ShowPasswordCheckBox_Checked(object sender, RoutedEventArgs e)
        {
            VisiblePasswordBox.Text = NewPasswordBox.Password;
            VisiblePasswordBox.Visibility = Visibility.Visible;
            NewPasswordBox.Visibility = Visibility.Collapsed;
            ConfirmPasswordBox.Visibility = Visibility.Collapsed;
        }

        private void ShowPasswordCheckBox_Unchecked(object sender, RoutedEventArgs e)
        {
            NewPasswordBox.Password = VisiblePasswordBox.Text;
            NewPasswordBox.Visibility = Visibility.Visible;
            ConfirmPasswordBox.Visibility = Visibility.Visible;
            VisiblePasswordBox.Visibility = Visibility.Collapsed;
        }

        private bool ValidateForm()
        {
            bool isValid = true;
            ResetErrors();

            if (string.IsNullOrWhiteSpace(FullNameTextBox.Text))
            {
                ShowError(FullNameErrorTextBlock, "Введите полное имя");
                isValid = false;
            }

            if (!string.IsNullOrEmpty(NewPasswordBox.Password) || !string.IsNullOrEmpty(ConfirmPasswordBox.Password))
            {
                if (NewPasswordBox.Password != ConfirmPasswordBox.Password)
                {
                    ShowError(PasswordErrorTextBlock, "Пароли не совпадают");
                    isValid = false;
                }

                if (NewPasswordBox.Password.Length < 6)
                {
                    ShowError(PasswordErrorTextBlock, "Пароль должен содержать не менее 6 символов");
                    isValid = false;
                }
            }

            return isValid;
        }

        private void ResetErrors()
        {
            FullNameErrorTextBlock.Visibility = Visibility.Collapsed;
            PasswordErrorTextBlock.Visibility = Visibility.Collapsed;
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
                    var userToUpdate = context.Users.Find(_currentUser.UserID);
                    if (userToUpdate == null)
                    {
                        MessageBox.Show("Пользователь не найден в базе данных.",
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                        return;
                    }

                    userToUpdate.FullName = FullNameTextBox.Text.Trim();
                    userToUpdate.Email = EmailTextBox.Text.Trim();
                    userToUpdate.Phone = PhoneTextBox.Text.Trim();

                    if (BirthDatePicker.SelectedDate.HasValue)
                    {
                        userToUpdate.BirthDate = BirthDatePicker.SelectedDate.Value;
                    }

                    if (CountryComboBox.SelectedItem is Countries selectedCountry)
                    {
                        userToUpdate.CountryID = selectedCountry.CountryID;
                    }

                    if (GenderComboBox.SelectedItem is ComboBoxItem selectedGender)
                    {
                        userToUpdate.Gender = selectedGender.Content.ToString();
                    }

                    if (!string.IsNullOrEmpty(NewPasswordBox.Password))
                    {
                        userToUpdate.Password = NewPasswordBox.Password;
                    }

                    if (!string.IsNullOrEmpty(_selectedImagePath))
                    {
                        string newImageName = SaveImage(_selectedImagePath);

                        if (!string.IsNullOrEmpty(_originalImagePath) && _originalImagePath != newImageName)
                        {
                            DeleteOldImage(_originalImagePath);
                        }

                        userToUpdate.PhotoPath = newImageName;
                    }
                    else if (_selectedImagePath == null && string.IsNullOrEmpty(_originalImagePath))
                    {
                        userToUpdate.PhotoPath = null;
                    }
                    else if (_selectedImagePath == null && !string.IsNullOrEmpty(_originalImagePath))
                    {
                        DeleteOldImage(_originalImagePath);
                        userToUpdate.PhotoPath = null;
                    }

                    context.SaveChanges();

                    MessageBox.Show("Данные профиля успешно обновлены!",
                        "Успех",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);

                    NewPasswordBox.Clear();
                    ConfirmPasswordBox.Clear();
                    VisiblePasswordBox.Clear();
                }
            }
            catch
            {
                MessageBox.Show("Ошибка сохранения данных профиля.",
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
                string newFileName = $"user_{DateTime.Now:yyyyMMddHHmmssfff}{extension}";
                string destinationPath = System.IO.Path.Combine(_resourcesPath, newFileName);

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

        private void CancelButtonClick(object sender, RoutedEventArgs e)
        {
            if (NavigationService.CanGoBack)
                NavigationService.GoBack();
        }
    }
}
