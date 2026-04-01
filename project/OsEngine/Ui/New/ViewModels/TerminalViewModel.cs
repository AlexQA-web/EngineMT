using System;
using System.Collections.Concurrent;
using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OsEngine.Ui.New.Infrastructure;
using OsEngine.Entity;
using OsEngine.OsTrader.Panels;
using OsEngine.Market;
using OsEngine.Logging;
using System.Linq;
using System.Collections.Generic;

namespace OsEngine.Ui.New.ViewModels
{
    public class TerminalViewModel : BaseViewModel
    {
        private readonly INavigationService _navigationService;
        private System.Windows.Threading.DispatcherTimer _positionsUpdateTimer;
        
        // Хранилище для текущих стаканов по инструментам
        private readonly ConcurrentDictionary<string, MarketDepth> _marketDepths = new ConcurrentDictionary<string, MarketDepth>();
        
        public ObservableCollection<PositionViewModel> Positions { get; } = new();
        public ObservableCollection<OrderViewModel> Orders { get; } = new();
        public ObservableCollection<TradeViewModel> TradeHistory { get; } = new();
        public ObservableCollection<LogEntryViewModel> LogEntries { get; } = new();

        public ICommand ClosePositionCommand { get; }
        public ICommand ModifyStopLossCommand { get; }
        public ICommand CancelOrderCommand { get; }
        public ICommand ModifyOrderCommand { get; }

        public TerminalViewModel(INavigationService navigationService)
        {
            _navigationService = navigationService;
            
            // Инициализация команд
            ClosePositionCommand = new RelayCommand(CloseSelectedPosition);
            ModifyStopLossCommand = new RelayCommand(ModifySelectedStopLoss);
            CancelOrderCommand = new RelayCommand(CancelSelectedOrder);
            ModifyOrderCommand = new RelayCommand(ModifySelectedOrder);
            
            // Подписка на события из OsEngine
            SubscribeToOsEngineEvents();
            
            // Инициализация таймера для обновления позиций
            InitializePositionsUpdateTimer();
        }

        private void SubscribeToOsEngineEvents()
        {
            // Подписываемся на события обновления стаканов
            var servers = ServerMaster.GetServers();
            if (servers != null)
            {
                foreach (var server in servers)
                {
                    server.NewMarketDepthEvent += Server_NewMarketDepthEvent;
                }
            }
        }
        
        private void Server_NewMarketDepthEvent(MarketDepth marketDepth)
        {
            // Обновляем стакан в хранилище
            if (marketDepth != null && !string.IsNullOrEmpty(marketDepth.SecurityNameCode))
            {
                _marketDepths.AddOrUpdate(marketDepth.SecurityNameCode, marketDepth, (key, oldValue) => marketDepth);
                
                // Обновляем цены для соответствующих позиций
                var positionVms = Positions.Where(p => p.SecurityName == marketDepth.SecurityNameCode).ToList();
                foreach (var posVm in positionVms)
                {
                    posVm.UpdatePrice(GetCurrentPriceFromMarketDepth(marketDepth));
                }
            }
        }
        
        // Методы OnOrderUpdate, OnMyTradeUpdate и OnLogEvent не используются,
        // так как в OsEngine не существует соответствующих статических событий
        // Вместо этого используется таймер для периодического обновления данных

        private void CloseSelectedPosition()
        {
            // Логика закрытия выбранной позиции
        }

        private void ModifySelectedStopLoss()
        {
            // Логика изменения стоп-лосса для выбранной позиции
        }

        private void CancelSelectedOrder()
        {
            // Логика отмены выбранного ордера
        }

        private void ModifySelectedOrder()
        {
            // Логика изменения выбранного ордера
        }

        public override void Dispose()
        {
            // Отписываемся от событий
            var servers = ServerMaster.GetServers();
            if (servers != null)
            {
                foreach (var server in servers)
                {
                    server.NewMarketDepthEvent -= Server_NewMarketDepthEvent;
                }
            }
            
            // Остановка таймера
            if (_positionsUpdateTimer != null)
            {
                _positionsUpdateTimer.Stop();
                _positionsUpdateTimer = null;
            }
            
            // В OsEngine события Order.OnOrderUpdate, MyTrade.OnTradeUpdate и Log.StartPaintLog не существуют
            // Поэтому отписка от них не требуется
            
            base.Dispose();
        }
        
        private void InitializePositionsUpdateTimer()
        {
            _positionsUpdateTimer = new System.Windows.Threading.DispatcherTimer();
            _positionsUpdateTimer.Interval = TimeSpan.FromSeconds(1); // Обновление каждую секунду
            _positionsUpdateTimer.Tick += OnPositionsUpdateTimerTick;
            _positionsUpdateTimer.Start();
        }
        
        private void OnPositionsUpdateTimerTick(object sender, EventArgs e)
        {
            // Обновление позиций из системы OsEngine
            UpdatePositionsFromOsEngine();
        }
        
        private void UpdatePositionsFromOsEngine()
        {
            try
            {
                // Получаем доступ к позициям через OsTraderMaster
                var osTraderMaster = OsEngine.OsTrader.OsTraderMaster.Master;
                if (osTraderMaster != null)
                {
                    var allJournals = osTraderMaster.PanelsArray.SelectMany(panel => panel.GetJournals()).ToList();
                    
                    var allPositions = new List<Position>();
                    foreach (var journal in allJournals)
                    {
                        var positions = journal.AllPosition;
                        if (positions != null)
                        {
                            allPositions.AddRange(positions.Where(p => p.State == PositionStateType.Open || p.State == PositionStateType.Opening));
                        }
                    }
                    
                    // Обновляем коллекцию позиций
                    System.Windows.Application.Current.Dispatcher.Invoke(() =>
                    {
                        // Обновляем существующие позиции и добавляем новые
                        foreach (var position in allPositions)
                        {
                            var positionVm = new PositionViewModel(position);
                            
                            // Устанавливаем текущую цену, если возможно
                            var currentPrice = GetCurrentPriceForSecurity(position.SecurityName);
                            if (currentPrice.HasValue)
                            {
                                positionVm.CurrentPrice = currentPrice.Value;
                            }
                            
                            var existingPosition = Positions.FirstOrDefault(p => p.Number == positionVm.Number);
                    
                            if (existingPosition != null)
                            {
                                // Обновляем существующую позицию
                                existingPosition.UpdateFromPosition(position);
                                
                                // Обновляем цену
                                if (currentPrice.HasValue)
                                {
                                    existingPosition.UpdatePrice(currentPrice.Value);
                                }
                            }
                            else
                            {
                                // Добавляем новую позицию
                                Positions.Add(positionVm);
                                
                                // Устанавливаем текущую цену для новой позиции
                                if (currentPrice.HasValue)
                                {
                                    positionVm.UpdatePrice(currentPrice.Value);
                                }
                            }
                        }
                        
                        // Удаляем позиции, которые больше не существуют
                        var positionsToRemove = Positions.Where(p =>
                            !allPositions.Any(op => p.Number == op.Number)).ToList();
                        
                        foreach (var positionToRemove in positionsToRemove)
                        {
                            Positions.Remove(positionToRemove);
                        }
                    });
                }
            }
            catch (Exception ex)
            {
                // Логируем ошибку
                var logEntry = new LogEntryViewModel(
                    DateTime.Now,
                    "Error",
                    "TerminalViewModel",
                    $"Ошибка обновления позиций: {ex.Message}");
                SafeAdd(LogEntries, logEntry);
            }
        }
        
        private decimal? GetCurrentPriceForSecurity(string securityName)
        {
            try
            {
                // Проверяем, есть ли актуальный стакан для инструмента
                if (_marketDepths.TryGetValue(securityName, out var marketDepth))
                {
                    return GetCurrentPriceFromMarketDepth(marketDepth);
                }
                
                // Если нет актуального стакана, возвращаем null
                return null;
            }
            catch (Exception ex)
            {
                // Логируем ошибку
                var logEntry = new LogEntryViewModel(
                    DateTime.Now,
                    "Error",
                    "TerminalViewModel",
                    $"Ошибка получения цены для инструмента {securityName}: {ex.Message}");
                SafeAdd(LogEntries, logEntry);
            }
            
            return null;
        }
        
        private decimal GetCurrentPriceFromMarketDepth(MarketDepth marketDepth)
        {
            if (marketDepth?.Bids?.Count > 0)
            {
                // Возвращаем лучшую цену покупки (bid)
                return (decimal)marketDepth.Bids[0].Price;
            }
            else if (marketDepth?.Asks?.Count > 0)
            {
                // Если нет bid, возвращаем лучшую цену продажи (ask)
                return (decimal)marketDepth.Asks[0].Price;
            }
            
            // Если нет ни bid, ни ask, возвращаем 0
            return 0;
        }
    }
}
