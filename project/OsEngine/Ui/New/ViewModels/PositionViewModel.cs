using CommunityToolkit.Mvvm.ComponentModel;
using OsEngine.Entity;

namespace OsEngine.Ui.New.ViewModels
{
    public partial class PositionViewModel : BaseViewModel
    {
        public int Number { get; set; }
        public string SecurityName { get; set; }
        public string Direction { get; set; }
        public decimal Volume { get; set; }
        public decimal EntryPrice { get; set; }
        private decimal _currentPrice;
        public decimal CurrentPrice
        {
            get => _currentPrice;
            set
            {
                if (_currentPrice != value)
                {
                    _currentPrice = value;
                    // Пересчитываем PnL на основе новой цены
                    RecalculatePnL();
                }
            }
        }
        
        [ObservableProperty] private decimal _pnL;
        [ObservableProperty] private decimal _pnLPercent;
        
        public void UpdateFromPosition(Position position)
        {
            Number = position.Number;
            SecurityName = position.SecurityName;
            Direction = position.Direction.ToString();
            Volume = position.OpenVolume;
            EntryPrice = position.EntryPrice;
            // Используем ProfitOperationAbs как PnL
            PnL = position.ProfitOperationAbs;
            // Используем ProfitOperationPercent как PnLPercent
            PnLPercent = position.ProfitOperationPercent;
        }
        
        // Метод для обновления только цены, который будет вызываться извне
        public void UpdatePrice(decimal currentPrice)
        {
            CurrentPrice = currentPrice;
            // PnL автоматически пересчитается через сеттер CurrentPrice
        }
        
        public PositionViewModel()
        {
            // Конструктор по умолчанию
        }
        
        public PositionViewModel(string securityName, string direction, decimal volume,
            decimal entryPrice, decimal currentPrice)
        {
            SecurityName = securityName;
            Direction = direction;
            Volume = volume;
            EntryPrice = entryPrice;
            CurrentPrice = currentPrice;
            RecalculatePnL();
        }
        
        public PositionViewModel(string securityName, string direction, decimal volume,
            decimal entryPrice, decimal currentPrice, decimal pnl, decimal pnlPercent)
        {
            SecurityName = securityName;
            Direction = direction;
            Volume = volume;
            EntryPrice = entryPrice;
            CurrentPrice = currentPrice;
            PnL = pnl;
            PnLPercent = pnlPercent;
        }
        
        public PositionViewModel(Position position)
        {
            Number = position.Number;
            SecurityName = position.SecurityName;
            Direction = position.Direction.ToString();
            Volume = position.OpenVolume;
            EntryPrice = position.EntryPrice;
            // Используем ProfitOperationAbs как PnL
            PnL = position.ProfitOperationAbs;
            // Используем ProfitOperationPercent как PnLPercent
            PnLPercent = position.ProfitOperationPercent;
            
            // Устанавливаем CurrentPrice в 0, так как в Position нет этой информации
            // Она будет обновлена извне, когда станет доступна текущая цена
            CurrentPrice = 0;
        }
        
        private void RecalculatePnL()
        {
            if (EntryPrice != 0)
            {
                // Пересчет PnL на основе текущей цены и объема
                var multiplier = Direction == "Buy" ? 1 : -1;
                PnL = (CurrentPrice - EntryPrice) * Volume * multiplier;
                PnLPercent = ((CurrentPrice - EntryPrice) / EntryPrice) * 100;
            }
        }
        
        public override bool Equals(object obj)
        {
            if (obj is PositionViewModel other)
            {
                return Number == other.Number;
            }
            return false;
        }
        
        public override int GetHashCode()
        {
            return Number.GetHashCode();
        }
    }
}