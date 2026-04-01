using System;
using CommunityToolkit.Mvvm.ComponentModel;
using OsEngine.Entity;

namespace OsEngine.Ui.New.ViewModels
{
    public class OrderViewModel : BaseViewModel
    {
        public string Number { get; set; }
        public string SecurityName { get; set; }
        public string Direction { get; set; }
        public string Type { get; set; }
        public decimal Price { get; set; }
        public decimal Volume { get; set; }
        public string State { get; set; }
        public DateTime Time { get; set; }
        
        public OrderViewModel()
        {
            // Конструктор по умолчанию
        }
        
        public OrderViewModel(string number, string securityName, string direction,
            string type, decimal price, decimal volume, string state, DateTime time)
        {
            Number = number;
            SecurityName = securityName;
            Direction = direction;
            Type = type;
            Price = price;
            Volume = volume;
            State = state;
            Time = time;
        }
        
        public OrderViewModel(Order order)
        {
            Number = order.NumberUser.ToString();
            SecurityName = order.SecurityNameCode;
            Direction = order.Side.ToString();
            Type = order.TypeOrder.ToString();
            Price = order.Price;
            Volume = order.Volume;
            State = order.State.ToString();
            Time = order.TimeCreate;
        }
    }
}