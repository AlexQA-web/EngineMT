using System.Windows.Controls;
using System.Windows.Input;
using CommunityToolkit.Mvvm.Input;
using OsEngine.Ui.New.ViewModels;

namespace OsEngine.Ui.New.Views.Panels
{
    /// <summary>
    /// Панель Market Watch.
    /// </summary>
    public partial class MarketWatchPanel : UserControl
    {
        private MarketWatchViewModel _viewModel;

        public MarketWatchPanel(MarketWatchViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
            _viewModel = viewModel;
        }

        private void Row_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (sender is DataGridRow row && row.Item is SecurityViewModel security)
            {
                _viewModel.OpenChartCommand.Execute(security);
            }
        }
    }
}
