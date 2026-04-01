using System;
using CommunityToolkit.Mvvm.ComponentModel;
using OsEngine.Entity;

namespace OsEngine.Ui.New.ViewModels
{
    public class TradeViewModel : BaseViewModel
    {
        public DateTime Time { get; set; }
        public string SecurityName { get; set; }
        public string Direction { get; set; }
        public decimal Volume { get; set; }
        public decimal Price { get; set; }
        public decimal Commission { get; set; }
        public decimal PnL { get; set; }
        
        public TradeViewModel()
        {
            // Конструктор по умолчанию
        }
        
        public TradeViewModel(DateTime time, string securityName, string direction,
            decimal volume, decimal price, decimal commission, decimal pnl)
        {
            Time = time;
            SecurityName = securityName;
            Direction = direction;
            Volume = volume;
            Price = price;
            Commission = commission;
            PnL = pnl;
        }
        
        public TradeViewModel(MyTrade trade)
        {
            Time = trade.Time;
            SecurityName = trade.SecurityNameCode;
            Direction = trade.Side.ToString();
            Volume = trade.Volume;
            Price = trade.Price;
            Commission = 0; // MyTrade doesn't have Commission property
            PnL = 0; // MyTrade doesn't have Profit property
        }
    }
}