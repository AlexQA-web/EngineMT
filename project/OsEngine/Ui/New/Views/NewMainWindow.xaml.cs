using System;
using System.IO;
using System.Linq;
using System.Windows;
using AvalonDock;
using AvalonDock.Layout;
using AvalonDock.Layout.Serialization;
using Microsoft.Extensions.DependencyInjection;
using OsEngine.Ui.New.Infrastructure;
using OsEngine.Ui.New.ViewModels;
using OsEngine.Ui.New.Views.Panels;
using OsEngine.Ui.New.Views.Wrappers;

namespace OsEngine.Ui.New.Views
{
    /// <summary>
    /// Code-behind для нового главного окна.
    /// </summary>
    public partial class NewMainWindow : Window
    {
        private readonly NavigationService _navigationService;
        private readonly IServiceProvider _serviceProvider;

        public NewMainWindow(MainViewModel viewModel, IServiceProvider serviceProvider)
        {
            // Загрузка тёмной темы
            var themeUri = new Uri("pack://application:,,,/OsEngine;component/Ui/New/Themes/DarkTheme.xaml");
            var themeDict = new ResourceDictionary { Source = themeUri };
            Resources.MergedDictionaries.Add(themeDict);

            InitializeComponent();

            DataContext = viewModel;

            _serviceProvider = serviceProvider;
            // Инициализация NavigationService
            _navigationService = (NavigationService)App.ServiceProvider.GetRequiredService<INavigationService>();
            _navigationService.Initialize(DockingManager);

            // Регистрация фабрик до загрузки layout
            RegisterLayoutFactories();

            // Загрузка layout при старте
            Loaded += OnLoaded;

            // Сохранение layout при закрытии
            Closing += OnClosing;

            // Подписка на события десериализации
            DockingManager.DocumentClosing += OnDocumentClosing;

            // Применить workaround для Airspace Problem
            AirspaceFixer.ApplyFix(DockingManager);
        }

        /// <summary>
        /// Регистрация фабрик для восстановления вкладок при десериализации layout.
        /// </summary>
        private void RegisterLayoutFactories()
        {
            // Регистрируем фабрики для всех типов вкладок
            _navigationService.RegisterFactory("chart_", contentId => {
                var parts = contentId.Replace("chart_", "").Split('_');
                var secName = parts[0];
                var vm = _serviceProvider.GetService<ChartViewModel>();
                vm?.Initialize(secName);
                return vm != null ? new ChartPanel(vm) : new System.Windows.Controls.TextBlock { Text = "Chart panel not found" };
            });

            _navigationService.RegisterFactory("bot_", contentId => {
                var botName = contentId.Replace("bot_", "");
                // Используем публичный список ботов для поиска через Master
                var botPanel = OsEngine.OsTrader.OsTraderMaster.Master?.PanelsArray?
                    .FirstOrDefault(bp => bp.NameStrategyUniq.Replace(" ", "") == botName.Replace(" ", ""));
                return botPanel != null ? new RobotHost() : new System.Windows.Controls.TextBlock { Text = "Bot panel not found" };
            });
        }

        private string GetLayoutFilePath()
        {
            string appDataPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            string osEnginePath = Path.Combine(appDataPath, "OsEngine");
            if (!Directory.Exists(osEnginePath))
            {
                Directory.CreateDirectory(osEnginePath);
            }
            return Path.Combine(osEnginePath, "layout.xml");
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            LoadLayout();

            // Открытие панелей по умолчанию, если layout не загружен
            if (!File.Exists(GetLayoutFilePath()))
            {
                OpenDefaultPanels();
            }
        }

        private void OnClosing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            SaveLayout();

            // Освобождение ресурсов ViewModel
            if (DataContext is IDisposable disposable)
            {
                disposable.Dispose();
            }
        }

        private void OnDocumentClosing(object sender, DocumentClosingEventArgs e)
        {
            // Можно добавить подтверждение закрытия вкладки
        }

        /// <summary>
        /// Открыть панели по умолчанию.
        /// </summary>
        private void OpenDefaultPanels()
        {
            var viewModel = (MainViewModel)DataContext;

            // Открытие Market Watch
            viewModel.OpenMarketWatchCommand.Execute(null);

            // Открытие Navigator
            viewModel.OpenNavigatorCommand.Execute(null);

            // Открытие Terminal
            viewModel.OpenTerminalCommand.Execute(null);
        }

        /// <summary>
        /// Загрузить layout из файла.
        /// </summary>
        private void LoadLayout()
        {
            string layoutPath = GetLayoutFilePath();
            if (!File.Exists(layoutPath))
                return;

            try
            {
                var serializer = new XmlLayoutSerializer(DockingManager);
                serializer.LayoutSerializationCallback += OnLayoutSerializationCallback;

                using (var stream = new StreamReader(layoutPath))
                {
                    serializer.Deserialize(stream);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка загрузки layout: {ex.Message}");
            }
        }

        /// <summary>
        /// Сохранить layout в файл.
        /// </summary>
        private void SaveLayout()
        {
            try
            {
                var serializer = new XmlLayoutSerializer(DockingManager);
                string layoutPath = GetLayoutFilePath();

                using (var stream = new StreamWriter(layoutPath))
                {
                    serializer.Serialize(stream);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Ошибка сохранения layout: {ex.Message}");
            }
        }

        /// <summary>
        /// Callback для восстановления содержимого при десериализации layout.
        /// </summary>
        private void OnLayoutSerializationCallback(object sender, LayoutSerializationCallbackEventArgs args)
        {
            // Восстановление содержимого по ContentId
            var content = _navigationService.RestoreByContentId(args.Model.ContentId);

            if (content != null)
            {
                args.Content = content;
            }
            else
            {
                // Если фабрика не найдена, создать заглушку
                args.Content = new System.Windows.Controls.TextBlock
                {
                    Text = $"Panel: {args.Model.ContentId}",
                    HorizontalAlignment = HorizontalAlignment.Center,
                    VerticalAlignment = VerticalAlignment.Center
                };
            }
        }

        private void OnExitClick(object sender, RoutedEventArgs e)
        {
            Close();
        }

        private void OnAboutClick(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(
                "OsEngine — MetaTrader 5 Style UI\nVersion 2.0.1.2\n\nNew WPF UI with AvalonDock",
                "About OsEngine",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }

    /// <summary>
    /// Стратегия обновления layout для AvalonDock.
    /// </summary>
    public class LayoutUpdateStrategy : ILayoutUpdateStrategy
    {
        public bool BeforeInsertAnchorable(LayoutRoot layout, LayoutAnchorable anchorableToShow, ILayoutContainer destinationContainer)
        {
            // Попытка найти существующий контейнер по ContentId
            var existingPane = layout.Descendents()
                .OfType<LayoutAnchorablePane>()
                .FirstOrDefault(p => p.Children.Any(c => c.ContentId == anchorableToShow.ContentId));

            if (existingPane != null)
            {
                existingPane.Children.Add(anchorableToShow);
                return true;
            }

            return false;
        }

        public void AfterInsertAnchorable(LayoutRoot layout, LayoutAnchorable anchorableShown)
        {
            // Ничего не делаем
        }

        public bool BeforeInsertDocument(LayoutRoot layout, LayoutDocument documentToShow, ILayoutContainer destinationContainer)
        {
            return false;
        }

        public void AfterInsertDocument(LayoutRoot layout, LayoutDocument documentShown)
        {
            // Ничего не делаем
        }
    }
}
