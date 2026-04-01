using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OsEngine.Charts.CandleChart;
using OsEngine.Entity;

namespace OsEngine.Ui.New.ViewModels
{
    public partial class ChartViewModel : BaseViewModel
    {
        [ObservableProperty]
        private string _securityName;

        [ObservableProperty]
        private string _selectedTimeFrame;

        [ObservableProperty]
        private string _chartType;

        private ChartCandleMaster _chartCandleMaster;

        public ChartViewModel()
        {
            _selectedTimeFrame = "M5";
            _chartType = "WinForms";
        }

        [RelayCommand]
        private void ChangeTimeFrame() { }

        [RelayCommand]
        private void AddIndicator() { }

        [RelayCommand]
        private void RemoveIndicator() { }

        public void Initialize(string securityName)
        {
            SecurityName = securityName;
            InitializeChartCandleMaster();
        }

        private void InitializeChartCandleMaster()
        {
            if (string.IsNullOrEmpty(SecurityName)) return;

            // IsOsTrader — правильное значение из StartProgram.cs
            _chartCandleMaster = new ChartCandleMaster(SecurityName, StartProgram.IsOsTrader);
        }

        private OsEngine.Entity.TimeFrame GetTimeFrameEnum(string timeFrameString)
        {
            switch (timeFrameString?.ToUpper())
            {
                case "M1":  return OsEngine.Entity.TimeFrame.Min1;
                case "M5":  return OsEngine.Entity.TimeFrame.Min5;
                case "M15": return OsEngine.Entity.TimeFrame.Min15;
                case "M30": return OsEngine.Entity.TimeFrame.Min30;
                case "H1":  return OsEngine.Entity.TimeFrame.Hour1;
                case "H4":  return OsEngine.Entity.TimeFrame.Hour4;
                case "D1":  return OsEngine.Entity.TimeFrame.Day;
                // TODO: загрузить TimeFrame.cs и проверить — Week и Month отсутствуют в этой версии
                // case "W1":  return OsEngine.Entity.TimeFrame.Week;
                // case "MN1": return OsEngine.Entity.TimeFrame.Month;
                default:    return OsEngine.Entity.TimeFrame.Min5;
            }
        }

        public ChartCandleMaster GetChartCandleMaster()
        {
            return _chartCandleMaster;
        }

        public override void Dispose()
        {
            if (_chartCandleMaster != null)
            {
                _chartCandleMaster.StopPaint(); // остановить отрисовку перед очисткой
                _chartCandleMaster.Clear();     // Clear() существует — проверено по исходнику
                _chartCandleMaster = null;
            }
            base.Dispose();
        }
    }
}
