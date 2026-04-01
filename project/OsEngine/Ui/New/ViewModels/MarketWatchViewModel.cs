using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using OsEngine.Entity;
using OsEngine.Market;
using OsEngine.Market.Servers;
using OsEngine.Ui.New.Infrastructure;

namespace OsEngine.Ui.New.ViewModels
{
    public partial class MarketWatchViewModel : BaseViewModel
    {
        private readonly INavigationService _navigationService;
        private readonly DispatcherTimer _filterTimer;
        private readonly List<IServer> _subscribedServers = new List<IServer>();

        public MarketWatchViewModel(INavigationService navigationService)
        {
            _navigationService = navigationService ?? throw new ArgumentNullException(nameof(navigationService));

            Securities = new ObservableCollection<SecurityViewModel>();
            FilteredSecurities = new ObservableCollection<SecurityViewModel>();

            _filterTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(300)
            };
            _filterTimer.Tick += OnFilterTimerTick;

            InitializeSecurities();
        }

        public ObservableCollection<SecurityViewModel> Securities { get; }
        public ObservableCollection<SecurityViewModel> FilteredSecurities { get; }

        private string _filterText = string.Empty;
        public string FilterText
        {
            get => _filterText;
            set
            {
                if (_filterText != value)
                {
                    _filterText = value;
                    OnPropertyChanged();
                    _filterTimer.Stop();
                    _filterTimer.Start();
                }
            }
        }

        [RelayCommand]
        private void ClearFilter()
        {
            FilterText = string.Empty;
        }

        private void InitializeSecurities()
        {
            var servers = ServerMaster.GetServers();
            if (servers == null) return;

            foreach (var server in servers)
            {
                SubscribeToServer(server);

                if (server.Securities == null) continue;
                foreach (var security in server.Securities)
                {
                    AddSecurity(security);
                }
            }
        }

        private void SubscribeToServer(IServer server)
        {
            if (_subscribedServers.Contains(server)) return;
            _subscribedServers.Add(server);

            server.SecuritiesChangeEvent += OnSecuritiesChange;
            server.NewBidAskIncomeEvent += OnNewBidAsk;
            server.NewTradeEvent += OnNewTrade;
        }

        private void OnSecuritiesChange(List<Security> securities)
        {
            if (securities == null) return;
            foreach (var security in securities)
            {
                AddSecurity(security);
            }
            ApplyFilter();
        }

        private void OnNewBidAsk(decimal bid, decimal ask, Security security)
        {
            if (security == null) return;
            var vm = Securities.FirstOrDefault(s => s.Name == security.Name);
            if (vm != null)
            {
                vm.Bid = bid;
                vm.Ask = ask;
            }
        }

        private void OnNewTrade(Trade trade)
        {
            if (trade == null || trade.SecurityNameCode == null) return;
            var vm = Securities.FirstOrDefault(s => s.Name == trade.SecurityNameCode);
            if (vm != null)
            {
                vm.Last = trade.Price;
                vm.Volume = trade.Volume;
            }
        }

        private void AddSecurity(Security security)
        {
            if (security == null) return;
            if (Securities.Any(s => s.Name == security.Name)) return;

            var vm = new SecurityViewModel
            {
                Name = security.Name,
                Class = security.NameClass ?? string.Empty
            };

            SafeAdd(Securities, vm);
        }

        private void ApplyFilter()
        {
            _filterTimer.Stop();
            var searchText = FilterText?.ToLowerInvariant() ?? string.Empty;

            SafeClear(FilteredSecurities);

            var filtered = Securities.Where(s =>
                string.IsNullOrEmpty(searchText) ||
                s.Name.ToLowerInvariant().Contains(searchText) ||
                s.Class.ToLowerInvariant().Contains(searchText)
            ).ToList();

            foreach (var security in filtered)
            {
                SafeAdd(FilteredSecurities, security);
            }
        }

        private void OnFilterTimerTick(object sender, EventArgs e)
        {
            _filterTimer.Stop();
            ApplyFilter();
        }

        public override void Dispose()
        {
            _filterTimer.Stop();
            _filterTimer.Tick -= OnFilterTimerTick;

            foreach (var server in _subscribedServers)
            {
                server.SecuritiesChangeEvent -= OnSecuritiesChange;
                server.NewBidAskIncomeEvent -= OnNewBidAsk;
                server.NewTradeEvent -= OnNewTrade;
            }
            _subscribedServers.Clear();

            base.Dispose();
        }

        [RelayCommand]
        private void OpenChart(SecurityViewModel security)
        {
            if (security != null)
            {
                var chartVm = new ChartViewModel();
                chartVm.Initialize(security.Name);

                _navigationService.OpenDocument(
                    contentId: $"chart_{security.Name}_M5",
                    title: security.Name,
                    viewFactory: () => new Views.Panels.ChartPanel(chartVm)
                );
            }
        }
    }

    public class SecurityViewModel : BaseViewModel
    {
        public string Name { get; set; } = string.Empty;
        public string Class { get; set; } = string.Empty;

        private decimal _bid;
        public decimal Bid
        {
            get => _bid;
            set { if (_bid != value) { _bid = value; OnPropertyChanged(); OnPropertyChanged(nameof(Spread)); } }
        }

        private decimal _ask;
        public decimal Ask
        {
            get => _ask;
            set { if (_ask != value) { _ask = value; OnPropertyChanged(); OnPropertyChanged(nameof(Spread)); } }
        }

        public decimal Spread => Ask - Bid;

        private decimal _last;
        public decimal Last
        {
            get => _last;
            set { if (_last != value) { _last = value; OnPropertyChanged(); } }
        }

        private decimal _volume;
        public decimal Volume
        {
            get => _volume;
            set { if (_volume != value) { _volume = value; OnPropertyChanged(); } }
        }
    }
}
