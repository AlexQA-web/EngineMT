using System;
using System.Windows.Controls;
using OsEngine.Ui.New.ViewModels;

namespace OsEngine.Ui.New.Views.Panels.Tabs
{
    public partial class TradeHistoryTab : UserControl
    {
        public TradeHistoryTab(TerminalViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel ?? throw new ArgumentNullException(nameof(viewModel));
        }

        public TradeHistoryTab()
        {
            InitializeComponent();
            // When created without parameters, rely on inherited DataContext
        }
    }
}