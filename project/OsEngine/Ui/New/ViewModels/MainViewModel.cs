using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Timers;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OsEngine.Entity;
using OsEngine.Journal.Internal;
using OsEngine.Market;
using OsEngine.Market.Servers;
using OsEngine.OsOptimizer;
using OsEngine.OsTrader;
using OsEngine.OsTrader.Gui;
using OsEngine.OsTrader.Panels.Tab;
using OsEngine.OsTrader.Panels;
using OsEngine.OsTrader.SystemAnalyze;
using OsEngine.Robots;
using OsEngine.Ui.New.Infrastructure;

namespace OsEngine.Ui.New.ViewModels
{
    /// <summary>
    /// ViewModel главного окна нового UI.
    /// </summary>
    public partial class MainViewModel : BaseViewModel
    {
        private readonly INavigationService _navigationService;

        public MainViewModel(
            INavigationService navigationService,
            MarketWatchViewModel marketWatchViewModel,
            NavigatorViewModel navigatorViewModel,
            TerminalViewModel terminalViewModel)
        {
            _navigationService = navigationService ?? throw new ArgumentNullException(nameof(navigationService));

            // Инициализация глобальных компонентов OsEngine (аналогично MainWindow.xaml.cs)
            ServerMaster.Activate();
            SystemUsageAnalyzeMaster.Activate();

            // Установка значений для панелей
            MarketWatchPanel = new Views.Panels.MarketWatchPanel(marketWatchViewModel);
            NavigatorPanel = new Views.Panels.NavigatorPanel(navigatorViewModel);
            TerminalPanel = new Views.Panels.TerminalPanel(terminalViewModel);

            // Инициализация команд
            ConnectCommand = new RelayCommand(ExecuteConnect);
            StartAllBotsCommand = new RelayCommand(ExecuteStartAllBots);
            StopAllBotsCommand = new RelayCommand(ExecuteStopAllBots);
            OpenMarketWatchCommand = new RelayCommand(ExecuteOpenMarketWatch);
            OpenNavigatorCommand = new RelayCommand(ExecuteOpenNavigator);
            OpenTerminalCommand = new RelayCommand(ExecuteOpenTerminal);
            OpenBotCommand = new RelayCommand<string>(ExecuteOpenBot);
            OpenServerManagerCommand = new RelayCommand(ExecuteOpenServerManager);
            OpenOptimizerCommand = new RelayCommand(ExecuteOpenOptimizer);
            OpenTesterCommand = new RelayCommand(ExecuteOpenTester);
            OpenCreateRobotCommand = new RelayCommand(ExecuteOpenCreateRobot);
            OpenManageRobotsCommand = new RelayCommand(ExecuteOpenManageRobots);
            OpenTradeJournalCommand = new RelayCommand(ExecuteOpenTradeJournal);
            
            // Инициализация таймера для обновления времени
            _serverTimeTimer = new System.Timers.Timer(1000); // Обновляем каждую секунду
            _serverTimeTimer.Elapsed += OnServerTimeTimerElapsed;
            _serverTimeTimer.Start();
            
            // Обновляем начальные значения
            UpdateConnectionStatus();
            UpdateDayPnL();
            UpdatePositionsCount();
            
            // Подписываемся на события серверов для обновления статуса подключения
            SubscribeToServerEvents();
        }
        
        private void OnServerStatusChanged(string status)
        {
            // Обновляем статус подключения в UI потоке
            System.Windows.Application.Current.Dispatcher.BeginInvoke(new Action(() =>
            {
                UpdateConnectionStatus();
                UpdateDayPnL();
                UpdatePositionsCount();
            }));
        }

        private void SubscribeToServerEvents()
        {
            // Подписываемся на события статуса подключения для всех текущих серверов
            var servers = ServerMaster.GetServers();
            if (servers != null)
            {
                foreach (var server in servers)
                {
                    if (server is AServer aServer)
                    {
                        aServer.ConnectStatusChangeEvent += OnServerStatusChangedFromServer;
                    }
                }
            }
            
            // Подписываемся на событие создания новых серверов, чтобы подписаться на них тоже
            ServerMaster.ServerCreateEvent += OnServerCreated;
        }

        private void UnsubscribeFromServerEvents()
        {
            // Отписываемся от событий статуса подключения для всех текущих серверов
            var servers = ServerMaster.GetServers();
            if (servers != null)
            {
                foreach (var server in servers)
                {
                    if (server is AServer aServer)
                    {
                        aServer.ConnectStatusChangeEvent -= OnServerStatusChangedFromServer;
                    }
                }
            }
            
            // Отписываемся от события создания новых серверов
            ServerMaster.ServerCreateEvent -= OnServerCreated;
        }

        private void OnServerCreated(IServer server)
        {
            // Когда создается новый сервер, подписываемся на его события
            if (server is AServer aServer)
            {
                aServer.ConnectStatusChangeEvent += OnServerStatusChangedFromServer;
            }
        }

        private void OnServerStatusChangedFromServer(string status)
        {
            // Обновляем статус подключения в UI потоке
            System.Windows.Application.Current.Dispatcher.BeginInvoke(new Action(() =>
            {
                UpdateConnectionStatus();
                UpdateDayPnL();
                UpdatePositionsCount();
            }));
        }

        #region ObservableProperty

        [ObservableProperty]
        private string _title = "OsEngine — MetaTrader 5 Style";

        [ObservableProperty]
        private string _statusText = "Готов";

        [ObservableProperty]
        private string _serverTime = "--:--:--";

        [ObservableProperty]
        private string _connectionStatus = "Отключено";

        [ObservableProperty]
        private string _dayPnl = "0.00";

        [ObservableProperty]
        private bool _isConnected;

        [ObservableProperty]
        private object _marketWatchPanel;

        [ObservableProperty]
        private object _navigatorPanel;

        [ObservableProperty]
        private object _terminalPanel;
        
        [ObservableProperty]
        private int _positionsCount = 0;
        
        private System.Timers.Timer _serverTimeTimer;

        #endregion

        #region Commands

        public ICommand ConnectCommand { get; }
        public ICommand StartAllBotsCommand { get; }
        public ICommand StopAllBotsCommand { get; }
        public ICommand OpenMarketWatchCommand { get; }
        public ICommand OpenNavigatorCommand { get; }
        public ICommand OpenTerminalCommand { get; }
        public ICommand OpenBotCommand { get; }
        public ICommand OpenServerManagerCommand { get; }
        public ICommand OpenOptimizerCommand { get; }
        public ICommand OpenTesterCommand { get; }
        public ICommand OpenCreateRobotCommand { get; }
        public ICommand OpenManageRobotsCommand { get; }
        public ICommand OpenTradeJournalCommand { get; }

        private void ExecuteConnect()
        {
            try
            {
                // Инициализируем ServerMaster перед открытием диалога
                ServerMaster.Activate();
                ServerMaster.Load();
                
                // Открываем ServerMaster диалог
                ServerMaster.ShowDialog(false);
                
                // Обновляем статус подключения
                UpdateConnectionStatus();
            }
            catch (Exception ex)
            {
                StatusText = $"Ошибка подключения: {ex.Message}";
            }
        }
        
        private void UpdateConnectionStatus()
        {
            // Проверяем статус подключения через все серверы
            var servers = ServerMaster.GetServers();
            if (servers != null && servers.Count > 0)
            {
                bool isConnected = false;
                foreach (var server in servers)
                {
                    if (server.ServerStatus == ServerConnectStatus.Connect)
                    {
                        isConnected = true;
                        break; // Если хотя бы один сервер подключен, считаем, что система подключена
                    }
                }
                
                if (isConnected)
                {
                    ConnectionStatus = "Подключено";
                    IsConnected = true;
                }
                else
                {
                    ConnectionStatus = "Отключено";
                    IsConnected = false;
                }
            }
            else
            {
                ConnectionStatus = "Нет серверов";
                IsConnected = false;
            }
        }
        
        private void UpdateDayPnL()
        {
            try
            {
                decimal totalPnL = 0;
                
                // Получаем P&L из портфелей на серверах
                var servers = ServerMaster.GetServers();
                if (servers != null)
                {
                    foreach (var server in servers)
                    {
                        if (server is AServer aServer && aServer.Portfolios != null)
                        {
                            foreach (var portfolio in aServer.Portfolios)
                            {
                                totalPnL += portfolio.UnrealizedPnl;
                            }
                        }
                    }
                }
                
                DayPnl = totalPnL.ToString("F2");
            }
            catch
            {
                // В случае ошибки просто пропускаем обновление
            }
        }

        private void ExecuteStartAllBots()
        {
            try
            {
                StatusText = "Запуск всех роботов...";
                
                if (OsTraderMaster.Master != null && OsTraderMaster.Master.PanelsArray != null)
                {
                    var bots = OsTraderMaster.Master.PanelsArray;
                    
                    foreach (var bot in bots)
                    {
                        if (bot != null)
                        {
                            // Установка режима работы робота в On
                            var regimeProperty = bot.GetType().GetProperty("Regime");
                            if (regimeProperty != null && regimeProperty.PropertyType == typeof(BotTradeRegime))
                            {
                                regimeProperty.SetValue(bot, BotTradeRegime.On);
                            }
                            else
                            {
                                // Если свойства Regime нет в базовом классе BotPanel,
                                // пробуем установить режим для внутренних вкладок
                                // Проверяем наличие свойства Regime в дочерних объектах робота
                                var fields = bot.GetType().GetFields(System.Reflection.BindingFlags.NonPublic |
                                                                  System.Reflection.BindingFlags.Instance |
                                                                  System.Reflection.BindingFlags.Public);
                                foreach (var field in fields)
                                {
                                    if (field.FieldType.Name.Contains("Bot") && !field.FieldType.Name.Equals("BotPanel"))
                                    {
                                        var obj = field.GetValue(bot);
                                        if (obj != null)
                                        {
                                            var objRegimeProperty = obj.GetType().GetProperty("Regime");
                                            if (objRegimeProperty != null && objRegimeProperty.PropertyType == typeof(BotTradeRegime))
                                            {
                                                objRegimeProperty.SetValue(obj, BotTradeRegime.On);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    StatusText = $"Запущено {bots.Count} роботов";
                }
                else
                {
                    StatusText = "Нет доступных роботов для запуска";
                }
            }
            catch (Exception ex)
            {
                StatusText = $"Ошибка запуска роботов: {ex.Message}";
            }
        }

        private void ExecuteStopAllBots()
        {
            try
            {
                StatusText = "Остановка всех роботов...";
                
                if (OsTraderMaster.Master != null && OsTraderMaster.Master.PanelsArray != null)
                {
                    var bots = OsTraderMaster.Master.PanelsArray;
                    
                    foreach (var bot in bots)
                    {
                        if (bot != null)
                        {
                            // Установка режима работы робота в Off
                            var regimeProperty = bot.GetType().GetProperty("Regime");
                            if (regimeProperty != null && regimeProperty.PropertyType == typeof(BotTradeRegime))
                            {
                                regimeProperty.SetValue(bot, BotTradeRegime.Off);
                            }
                            else
                            {
                                // Если свойства Regime нет в базовом классе BotPanel,
                                // пробуем установить режим для внутренних вкладок
                                var fields = bot.GetType().GetFields(System.Reflection.BindingFlags.NonPublic |
                                                                  System.Reflection.BindingFlags.Instance |
                                                                  System.Reflection.BindingFlags.Public);
                                foreach (var field in fields)
                                {
                                    if (field.FieldType.Name.Contains("Bot") && !field.FieldType.Name.Equals("BotPanel"))
                                    {
                                        var obj = field.GetValue(bot);
                                        if (obj != null)
                                        {
                                            var objRegimeProperty = obj.GetType().GetProperty("Regime");
                                            if (objRegimeProperty != null && objRegimeProperty.PropertyType == typeof(BotTradeRegime))
                                            {
                                                objRegimeProperty.SetValue(obj, BotTradeRegime.Off);
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    StatusText = $"Остановлено {bots.Count} роботов";
                }
                else
                {
                    StatusText = "Нет доступных роботов для остановки";
                }
            }
            catch (Exception ex)
            {
                StatusText = $"Ошибка остановки роботов: {ex.Message}";
            }
        }

        private void ExecuteOpenMarketWatch()
        {
            _navigationService.OpenDocument(
                contentId: "market_watch",
                title: "Market Watch",
                viewFactory: () => new Views.Panels.MarketWatchPanel(
                    App.ServiceProvider.GetRequiredService<MarketWatchViewModel>())
            );
        }

        private void ExecuteOpenNavigator()
        {
            _navigationService.OpenDocument(
                contentId: "navigator",
                title: "Navigator",
                viewFactory: () => new Views.Panels.NavigatorPanel(
                    App.ServiceProvider.GetRequiredService<NavigatorViewModel>())
            );
        }

        private void ExecuteOpenTerminal()
        {
            _navigationService.OpenDocument(
                contentId: "terminal",
                title: "Terminal",
                viewFactory: () => new Views.Panels.TerminalPanel(
                    App.ServiceProvider.GetRequiredService<TerminalViewModel>())
            );
        }

        private void ExecuteOpenBot(string botName)
        {
            if (string.IsNullOrEmpty(botName))
                return;

            _navigationService.OpenDocument(
                contentId: $"bot_{botName}",
                title: botName,
                viewFactory: () => new Views.Wrappers.RobotHost()
            );
        }

        private void ExecuteOpenServerManager()
        {
            try
            {
                // Инициализируем ServerMaster перед открытием диалога
                ServerMaster.Activate();
                ServerMaster.Load();
                
                // Открываем ServerMaster диалог
                ServerMaster.ShowDialog(false);
                
                // Обновляем статус подключения
                UpdateConnectionStatus();
            }
            catch (Exception ex)
            {
                StatusText = $"Ошибка открытия Server Manager: {ex.Message}";
            }
        }

        private void ExecuteOpenOptimizer()
        {
            try
            {
                // Открываем окно оптимизатора
                // Создаем окно в UI потоке
                System.Windows.Application.Current.Dispatcher.Invoke(() =>
                {
                    // Проверяем, что все необходимые компоненты инициализированы
                    try
                    {
                        // Загружаем настройки серверов
                        ServerMaster.Load();
                        
                        // Загружаем настройки оптимизатора
                        if (File.Exists(@"Engine\OptimizerSettings.txt"))
                        {
                            using (StreamReader reader = new StreamReader(@"Engine\OptimizerSettings.txt"))
                            {
                                // Просто проверяем, что файл может быть прочитан
                                string settings = reader.ReadToEnd();
                            }
                        }
                    }
                    catch (Exception initEx)
                    {
                        // Если возникли проблемы с инициализацией, логируем, но продолжаем
                        System.Diagnostics.Debug.WriteLine($"Initialization issue in Optimizer: {initEx.Message}");
                    }
                    
                    var optimizerWindow = new OptimizerUi();
                    // Показываем как диалоговое окно, чтобы избежать проблем с инициализацией
                    // Как в оригинальном коде - сначала скрываем главное окно
                    var mainWindow = System.Windows.Application.Current.MainWindow;
                    if (mainWindow != null)
                    {
                        mainWindow.Hide();
                        optimizerWindow.ShowDialog();
                        // После закрытия диалога возвращаем главное окно
                        mainWindow.Show();
                    }
                    else
                    {
                        optimizerWindow.ShowDialog();
                    }
                });
            }
            catch (Exception ex)
            {
                StatusText = $"Ошибка открытия Optimizer: {ex.Message}";
            }
        }

        private void ExecuteOpenTester()
        {
            try
            {
                // Открываем окно тестера
                System.Windows.Application.Current.Dispatcher.Invoke(() =>
                {
                    var testerWindow = new TesterUi();
                    testerWindow.ShowDialog();
                });
            }
            catch (Exception ex)
            {
                StatusText = $"Ошибка открытия Tester: {ex.Message}";
            }
        }

        private void ExecuteOpenCreateRobot()
        {
            try
            {
                // Открываем окно создания робота
                System.Windows.Application.Current.Dispatcher.Invoke(() =>
                {
                    var robotCreator = new BotCreateUi2(
                        BotFactory.GetIncludeNamesStrategy(),
                        BotFactory.GetScriptsNamesStrategy(),
                        StartProgram.IsOsTrader,
                        GetBotNames());
                    robotCreator.Show();
                });
            }
            catch (Exception ex)
            {
                StatusText = $"Ошибка открытия Create Robot: {ex.Message}";
            }
        }

        private void ExecuteOpenManageRobots()
        {
            try
            {
                // Проверяем, существует ли уже экземпляр OsTraderMaster
                if (OsTraderMaster.Master == null)
                {
                    StatusText = "OsTraderMaster не инициализирован";
                    return;
                }
                
                // Вместо создания нового экземпляра, покажем главное окно, если оно скрыто
                // или откроем новое окно, если необходимо
                // В OsEngine управление роботами происходит через главное окно
                var robotManager = new OsEngine.OsTrader.Gui.RobotUi();
                robotManager.Show();
            }
            catch (Exception ex)
            {
                StatusText = $"Ошибка открытия Manage Robots: {ex.Message}";
            }
        }

        private void ExecuteOpenTradeJournal()
        {
            try
            {
                // Открываем окно торгового журнала
                var journalWindow = new OsEngine.Journal.JournalUi2(new List<OsEngine.Journal.BotPanelJournal>(), StartProgram.IsOsTrader);
                journalWindow.Show();
            }
            catch (Exception ex)
            {
                StatusText = $"Ошибка открытия Trade Journal: {ex.Message}";
            }
        }

        #endregion

        private void OnServerTimeTimerElapsed(object sender, System.Timers.ElapsedEventArgs e)
        {
            // Обновляем время сервера из серверов, если доступно
            var servers = ServerMaster.GetServers();
            if (servers != null && servers.Count > 0)
            {
                // Используем время первого доступного сервера
                var firstServer = servers[0] as AServer;
                if (firstServer != null)
                {
                    ServerTime = firstServer.ServerTime.ToString("HH:mm:ss");
                }
                else
                {
                    // Если не удается получить серверное время, используем локальное
                    ServerTime = DateTime.Now.ToString("HH:mm:ss");
                }
            }
            else
            {
                // Если нет подключенных серверов, используем локальное время
                ServerTime = DateTime.Now.ToString("HH:mm:ss");
            }
            
            // Обновляем количество позиций
            UpdatePositionsCount();
            
            // Обновляем PnL
            UpdateDayPnL();
        }

        private void UpdatePositionsCount()
        {
            try
            {
                int count = 0;
                
                // Получаем количество позиций из портфелей на серверах
                var servers = ServerMaster.GetServers();
                if (servers != null)
                {
                    foreach (var server in servers)
                    {
                        if (server is AServer aServer && aServer.Portfolios != null)
                        {
                            foreach (var portfolio in aServer.Portfolios)
                            {
                                if (portfolio.PositionOnBoard != null)
                                {
                                    count += portfolio.PositionOnBoard.Count;
                                }
                            }
                        }
                    }
                }
                
                PositionsCount = count;
            }
            catch
            {
                // В случае ошибки просто пропускаем обновление
            }
        }

        public override void Dispose()
        {
            // Останавливаем таймер
            if (_serverTimeTimer != null)
            {
                _serverTimeTimer.Stop();
                _serverTimeTimer.Elapsed -= OnServerTimeTimerElapsed;
                _serverTimeTimer.Dispose();
                _serverTimeTimer = null;
            }
            
            // Отписываемся от событий серверов
            UnsubscribeFromServerEvents();
            
            // Отписка от других событий ServerMaster, BotPanel и т.д.
            base.Dispose();
        }

        private List<string> GetBotNames()
        {
            List<string> result = new List<string>();

            if (File.Exists(@"Engine\" + @"SettingsRealKeeper.txt"))
            {
                using (StreamReader reader = new StreamReader(@"Engine\" + @"SettingsRealKeeper.txt"))
                {
                    while (!reader.EndOfStream)
                    {
                        string[] str = reader.ReadLine().Split('@');

                        string name = str[0];

                        result.Add(name);
                    }
                }
            }

            if (File.Exists(@"Engine\" + @"SettingsTesterKeeper.txt"))
            {
                using (StreamReader reader = new StreamReader(@"Engine\" + @"SettingsTesterKeeper.txt"))
                {
                    while (!reader.EndOfStream)
                    {
                        string[] str = reader.ReadLine().Split('@');

                        string name = str[0];

                        result.Add(name);
                    }
                }
            }
            return result;
        }
    }
 }
