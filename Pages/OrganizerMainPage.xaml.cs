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
using System.Windows.Media.Effects;

namespace UP_Mozgunova_422.Pages
{
    public partial class OrganizerMainPage : Page
    {
        private Users _currentOrganizer;

        public OrganizerMainPage(Users organizer)
        {
            InitializeComponent();
            _currentOrganizer = organizer;
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
        {
            LoadOrganizerData();
            LoadWelcomeMessage();
            NavigateToEvents();
        }

        private void LoadOrganizerData()
        {
            if (_currentOrganizer != null)
            {
                LoadOrganizerPhoto();
            }
        }

        private void LoadOrganizerPhoto()
        {
            if (!string.IsNullOrEmpty(_currentOrganizer.PhotoPath))
            {
                var imageName = _currentOrganizer.PhotoPath;
                var bitmap = LoadUserImage(imageName);
                if (bitmap != null)
                {
                    OrganizerPhoto.Source = bitmap;
                }
                else
                {
                    LoadDefaultProfileImage();
                }
            }
            else
            {
                LoadDefaultProfileImage();
            }
        }

        private BitmapImage LoadUserImage(string imagePath)
        {
            if (string.IsNullOrEmpty(imagePath))
            {
                return GetPlaceholderImage();
            }

            string fileName = System.IO.Path.GetFileName(imagePath);
            string[] possiblePaths = GetPossibleImagePaths(fileName);

            foreach (string path in possiblePaths)
            {
                try
                {
                    if (File.Exists(path))
                    {
                        var bitmap = new BitmapImage();
                        bitmap.BeginInit();
                        bitmap.UriSource = new Uri(path, UriKind.Absolute);
                        bitmap.CacheOption = BitmapCacheOption.OnLoad;
                        bitmap.EndInit();
                        return bitmap;
                    }
                }
                catch
                {
                    continue;
                }
            }

            try
            {
                string resourcePath = $"pack://application:,,,/Images/{fileName}";
                var uri = new Uri(resourcePath, UriKind.Absolute);
                var bitmap = new BitmapImage(uri);
                return bitmap;
            }
            catch
            {
                try
                {
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri($"/Images/{fileName}", UriKind.Relative);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();
                    return bitmap;
                }
                catch
                {
                    return GetPlaceholderImage();
                }
            }
        }

        private string[] GetPossibleImagePaths(string fileName)
        {
            string appPath = AppDomain.CurrentDomain.BaseDirectory;

            List<string> paths = new List<string>();

            paths.Add(System.IO.Path.Combine(appPath, "Images", fileName));
            paths.Add(System.IO.Path.Combine(Directory.GetCurrentDirectory(), "Images", fileName));
            paths.Add(System.IO.Path.Combine(appPath, "..", "Images", fileName));
            paths.Add(System.IO.Path.Combine(appPath, "..", "..", "Images", fileName));
            paths.Add(System.IO.Path.Combine(appPath, "..", "..", "..", "Images", fileName));
            paths.Add(System.IO.Path.Combine(Environment.CurrentDirectory, "Images", fileName));

            paths.Add(System.IO.Path.Combine(appPath, "..", "..", "UP_Mozgunova_422", "Images", fileName));

            paths.Add(fileName);

            return paths.ToArray();
        }

        private BitmapImage GetPlaceholderImage()
        {
            try
            {
                string appPath = AppDomain.CurrentDomain.BaseDirectory;
                List<string> placeholderPaths = new List<string>
                {
                    System.IO.Path.Combine(appPath, "Images", "placeholder.png"),
                    System.IO.Path.Combine(Directory.GetCurrentDirectory(), "Images", "placeholder.png"),
                    System.IO.Path.Combine(appPath, "..", "Images", "placeholder.png"),
                    System.IO.Path.Combine(appPath, "..", "..", "Images", "placeholder.png"),
                    "pack://application:,,,/Images/placeholder.png"
                };

                foreach (string path in placeholderPaths)
                {
                    try
                    {
                        if (path.StartsWith("pack://"))
                        {
                            var uri = new Uri(path, UriKind.Absolute);
                            return new BitmapImage(uri);
                        }
                        else if (File.Exists(path))
                        {
                            var bitmap = new BitmapImage();
                            bitmap.BeginInit();
                            bitmap.UriSource = new Uri(path, UriKind.Absolute);
                            bitmap.CacheOption = BitmapCacheOption.OnLoad;
                            bitmap.EndInit();
                            return bitmap;
                        }
                    }
                    catch
                    {
                        continue;
                    }
                }
            }
            catch
            {
            }

            return CreateProgrammaticPlaceholder();
        }

        private BitmapImage CreateProgrammaticPlaceholder()
        {
            try
            {
                var drawingVisual = new DrawingVisual();
                using (var drawingContext = drawingVisual.RenderOpen())
                {
                    drawingContext.DrawEllipse(
                        new SolidColorBrush(Color.FromRgb(84, 111, 148)), 
                        new Pen(Brushes.White, 2),
                        new Point(25, 25),
                        24, 24);

                    string initials = GetUserInitials();
                    var text = new FormattedText(
                        initials,
                        System.Globalization.CultureInfo.CurrentCulture,
                        System.Windows.FlowDirection.LeftToRight,
                        new Typeface("Arial"),
                        12,
                        Brushes.White,
                        VisualTreeHelper.GetDpi(drawingVisual).PixelsPerDip);

                    double x = (50 - text.Width) / 2;
                    double y = (50 - text.Height) / 2;

                    drawingContext.DrawText(text, new System.Windows.Point(x, y));
                }

                var renderTarget = new RenderTargetBitmap(50, 50, 96, 96, PixelFormats.Pbgra32);
                renderTarget.Render(drawingVisual);

                var bitmapImage = new BitmapImage();
                var encoder = new PngBitmapEncoder();
                encoder.Frames.Add(BitmapFrame.Create(renderTarget));

                using (var stream = new MemoryStream())
                {
                    encoder.Save(stream);
                    stream.Seek(0, SeekOrigin.Begin);

                    bitmapImage.BeginInit();
                    bitmapImage.CacheOption = BitmapCacheOption.OnLoad;
                    bitmapImage.StreamSource = stream;
                    bitmapImage.EndInit();
                }

                return bitmapImage;
            }
            catch
            {
                return new BitmapImage();
            }
        }

        private string GetUserInitials()
        {
            if (_currentOrganizer == null || string.IsNullOrEmpty(_currentOrganizer.FullName))
                return "О";

            var nameParts = _currentOrganizer.FullName.Split(' ');
            if (nameParts.Length > 0)
            {
                if (nameParts.Length > 1)
                    return nameParts[1].Substring(0, 1).ToUpper();
                else
                    return nameParts[0].Substring(0, 1).ToUpper();
            }
            return "О";
        }

        private void LoadDefaultProfileImage()
        {
            var placeholder = GetPlaceholderImage();
            OrganizerPhoto.Source = placeholder;
        }

        private void LoadWelcomeMessage()
        {
            if (_currentOrganizer != null)
            {
                var currentHour = DateTime.Now.Hour;
                string timeOfDay;

                if (currentHour >= 5 && currentHour < 12)
                    timeOfDay = "Доброе утро";
                else if (currentHour >= 12 && currentHour < 18)
                    timeOfDay = "Добрый день";
                else if (currentHour >= 18 && currentHour < 23)
                    timeOfDay = "Добрый вечер";
                else
                    timeOfDay = "Доброй ночи";

                var nameParts = _currentOrganizer.FullName.Split(' ');
                var firstName = nameParts.Length > 0 ? nameParts[1] : _currentOrganizer.FullName;
                var patronymic = nameParts.Length > 2 ? nameParts[2] : "";

                WelcomeTextBlock.Text = $"{timeOfDay}, {firstName} {patronymic}!";
                TimeOfDayTextBlock.Text = $"Ваша роль: Организатор";
            }
        }

        private void NavigateToEvents()
        {
            try
            {
                var organizerEventsListPage = new OrganizerEventsListPage();
                MainFrame.Navigate(organizerEventsListPage);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки страницы мероприятий: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ProfileButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var profilePage = new ProfilePage(_currentOrganizer);
                MainFrame.Navigate(profilePage);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки профиля: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void EventsButton_Click(object sender, RoutedEventArgs e)
        {
            NavigateToEvents();
        }

        private void ActivitiesButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var activitiesPage = new ActivitiesPage();
                MainFrame.Navigate(activitiesPage);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки активностей: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}