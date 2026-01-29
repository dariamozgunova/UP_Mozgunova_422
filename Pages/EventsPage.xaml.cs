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
    public partial class EventsPage : Page
    {
        private List<Events> _allEvents;
        private bool _canFilterSortSearch;
        private bool _isAdmin;

        public EventsPage()
        {
            InitializeComponent();
            LoadData();
        }

        public EventsPage(bool canFilterSortSearch, bool isAdmin)
        {
            InitializeComponent();
            _canFilterSortSearch = canFilterSortSearch;
            _isAdmin = isAdmin;
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                using (var context = new ConferenceManagementEntities())
                {
                    _allEvents = context.Events
                        .Include("Cities")
                        .Include("Directions")
                        .ToList();

                    CreateEventCards();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки мероприятий: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void CreateEventCards()
        {
            var stackPanel = new StackPanel();

            if (_allEvents == null || _allEvents.Count == 0)
            {
                var noEventsText = new TextBlock
                {
                    Text = "Мероприятия не найдены",
                    FontSize = 16,
                    FontWeight = FontWeights.Bold,
                    Foreground = Brushes.Gray,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Margin = new Thickness(0, 20, 0, 0)
                };

                stackPanel.Children.Add(noEventsText);
            }
            else
            {
                foreach (var eventItem in _allEvents)
                {
                    var eventCard = CreateEventCard(eventItem);
                    stackPanel.Children.Add(eventCard);
                }
            }

            ItemsControlEvents.ItemsSource = new List<UIElement> { stackPanel };
        }

        private Border CreateEventCard(Events eventItem)
        {
            var cardBorder = new Border();
            cardBorder.Style = (Style)FindResource("EventCardStyle");

            cardBorder.Cursor = Cursors.Hand;
            cardBorder.MouseLeftButtonDown += (s, e) =>
            {
                if (e.ClickCount == 1)
                {
                    var detailsPage = new EventDetailsPage(eventItem.EventID);
                    NavigationService.Navigate(detailsPage);
                }
            };

            var grid = new Grid();
            grid.ColumnDefinitions.Add(new ColumnDefinition() { Width = GridLength.Auto });
            grid.ColumnDefinitions.Add(new ColumnDefinition() { Width = new GridLength(1, GridUnitType.Star) });

            var logoBorder = CreateLogoBorder(eventItem);
            Grid.SetColumn(logoBorder, 0);
            grid.Children.Add(logoBorder);

            var infoPanel = CreateInfoPanel(eventItem);
            Grid.SetColumn(infoPanel, 1);
            grid.Children.Add(infoPanel);

            cardBorder.Child = grid;
            return cardBorder;
        }

        private Border CreateLogoBorder(Events eventItem)
        {
            var logoBorder = new Border()
            {
                Width = 120,
                Height = 120,
                Margin = new Thickness(0, 0, 20, 0),
                BorderBrush = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#E0E0E0")),
                BorderThickness = new Thickness(1),
                Background = Brushes.White
            };

            var image = new Image()
            {
                Stretch = Stretch.Uniform,
                Source = LoadEventLogo(eventItem.LogoPath)
            };

            logoBorder.Child = image;
            return logoBorder;
        }

        private BitmapImage LoadEventLogo(string logoPath)
        {
            if (string.IsNullOrEmpty(logoPath))
            {
                return GetPlaceholderImage();
            }

            string fileName = System.IO.Path.GetFileName(logoPath);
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
                    System.IO.Path.Combine(appPath, "Images", "logo.png"),
                    System.IO.Path.Combine(appPath, "Images", "1.jpeg"),
                    "pack://application:,,,/Images/placeholder.png",
                    "pack://application:,,,/Images/logo.png"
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
                    drawingContext.DrawRectangle(
                        Brushes.LightGray,
                        new Pen(Brushes.DarkGray, 1),
                        new System.Windows.Rect(0, 0, 120, 120));

                    var text = new FormattedText(
                        "Логотип",
                        System.Globalization.CultureInfo.CurrentCulture,
                        System.Windows.FlowDirection.LeftToRight,
                        new Typeface("Arial"),
                        14,
                        Brushes.DarkGray,
                        VisualTreeHelper.GetDpi(drawingVisual).PixelsPerDip);

                    double x = (120 - text.Width) / 2;
                    double y = (120 - text.Height) / 2;

                    drawingContext.DrawText(text, new System.Windows.Point(x, y));
                }

                var renderTarget = new RenderTargetBitmap(120, 120, 96, 96, PixelFormats.Pbgra32);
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

        private StackPanel CreateInfoPanel(Events eventItem)
        {
            var stackPanel = new StackPanel();

            var titleText = new TextBlock();
            titleText.Style = (Style)FindResource("EventTitleStyle");
            titleText.Text = eventItem.EventName;
            stackPanel.Children.Add(titleText);

            var cityText = new TextBlock();
            cityText.Style = (Style)FindResource("EventTextStyle");
            cityText.Text = $"Город: {eventItem.Cities?.CityName ?? "Не указан"}";
            stackPanel.Children.Add(cityText);

            var dateText = new TextBlock();
            dateText.Style = (Style)FindResource("EventTextStyle");
            dateText.Text = $"Дата: {eventItem.StartDate:dd.MM.yyyy} - {eventItem.EndDate:dd.MM.yyyy}";
            stackPanel.Children.Add(dateText);

            if (!string.IsNullOrEmpty(eventItem.Description))
            {
                var descText = new TextBlock();
                descText.Style = (Style)FindResource("EventTextStyle");
                descText.Text = $"Описание: {eventItem.Description}";
                descText.TextWrapping = System.Windows.TextWrapping.Wrap;
                stackPanel.Children.Add(descText);
            }

            return stackPanel;
        }
    }
}