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
    public partial class OrganizerEventsListPage : Page
    {
        private List<Events> _allEvents;
        private List<Events> _filteredEvents;
        private List<Directions> _directions;

        public OrganizerEventsListPage()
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
                    _allEvents = context.Events
                        .Include("Cities")
                        .Include("Directions")
                        .ToList();

                    _directions = context.Directions.ToList();

                    LoadDirectionFilter();
                    ApplyFilters();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки мероприятий: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadDirectionFilter()
        {
            DirectionFilterComboBox.Items.Clear();

            DirectionFilterComboBox.Items.Add(new DirectionFilterItem
            {
                DirectionID = 0,
                DisplayName = "Все направления"
            });

            foreach (var direction in _directions)
            {
                DirectionFilterComboBox.Items.Add(new DirectionFilterItem
                {
                    DirectionID = direction.DirectionID,
                    DisplayName = direction.DirectionName
                });
            }

            DirectionFilterComboBox.SelectedIndex = 0;
        }

        private void ApplyFilters()
        {
            if (_allEvents == null) return;

            _filteredEvents = _allEvents.ToList();

            if (DirectionFilterComboBox.SelectedItem is DirectionFilterItem selectedDirection)
            {
                if (selectedDirection.DirectionID != 0)
                {
                    _filteredEvents = _filteredEvents
                        .Where(e => e.DirectionID == selectedDirection.DirectionID)
                        .ToList();
                }
            }

            if (DateFilterPicker.SelectedDate.HasValue)
            {
                var selectedDate = DateFilterPicker.SelectedDate.Value;
                _filteredEvents = _filteredEvents
                    .Where(e => e.StartDate <= selectedDate && e.EndDate >= selectedDate)
                    .ToList();
            }

            CreateEventCards();
        }

        private void CreateEventCards()
        {
            var stackPanel = new StackPanel();

            if (_filteredEvents == null || _filteredEvents.Count == 0)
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
                foreach (var eventItem in _filteredEvents)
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
                    OpenEventEditForm(eventItem);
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
                Width = 100,
                Height = 100,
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
                        new System.Windows.Rect(0, 0, 100, 100));

                    var text = new FormattedText(
                        "Логотип",
                        System.Globalization.CultureInfo.CurrentCulture,
                        System.Windows.FlowDirection.LeftToRight,
                        new Typeface("Arial"),
                        12,
                        Brushes.DarkGray,
                        VisualTreeHelper.GetDpi(drawingVisual).PixelsPerDip);

                    double x = (100 - text.Width) / 2;
                    double y = (100 - text.Height) / 2;

                    drawingContext.DrawText(text, new System.Windows.Point(x, y));
                }

                var renderTarget = new RenderTargetBitmap(100, 100, 96, 96, PixelFormats.Pbgra32);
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
            titleText.TextWrapping = System.Windows.TextWrapping.Wrap;
            stackPanel.Children.Add(titleText);

            var directionText = new TextBlock();
            directionText.Style = (Style)FindResource("EventTextStyle");
            directionText.Text = $"Направление: {eventItem.Directions?.DirectionName ?? "Не указано"}";
            stackPanel.Children.Add(directionText);

            var dateText = new TextBlock();
            dateText.Style = (Style)FindResource("EventTextStyle");
            dateText.Text = $"Дата: {eventItem.StartDate:dd.MM.yyyy} - {eventItem.EndDate:dd.MM.yyyy}";
            stackPanel.Children.Add(dateText);

            var cityText = new TextBlock();
            cityText.Style = (Style)FindResource("EventTextStyle");
            cityText.Text = $"Город: {eventItem.Cities?.CityName ?? "Не указан"}";
            stackPanel.Children.Add(cityText);

            return stackPanel;
        }

        private void AddEventButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                foreach (Window window in Application.Current.Windows)
                {
                    if (window is EventEditWindow)
                    {
                        window.Activate();
                        return;
                    }
                }

                var editWindow = new EventEditWindow(null)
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
                MessageBox.Show($"Ошибка открытия формы создания мероприятия: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void OpenEventEditForm(Events eventItem)
        {
            try
            {
                foreach (Window window in Application.Current.Windows)
                {
                    if (window is EventEditWindow)
                    {
                        window.Activate();
                        return;
                    }
                }

                var editWindow = new EventEditWindow(eventItem)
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
                MessageBox.Show($"Ошибка открытия формы редактирования мероприятия: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DirectionFilterComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void DateFilterPicker_SelectedDateChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void ResetFiltersButton_Click(object sender, RoutedEventArgs e)
        {
            DirectionFilterComboBox.SelectedIndex = 0;
            DateFilterPicker.SelectedDate = null;
        }
    }

    public class DirectionFilterItem
    {
        public int DirectionID { get; set; }
        public string DisplayName { get; set; }

        public override string ToString()
        {
            return DisplayName;
        }
    }

}