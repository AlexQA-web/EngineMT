using System;
using System.Windows.Controls;
using OsEngine.Ui.New.ViewModels;

namespace OsEngine.Ui.New.Views.Panels.Tabs
{
    public partial class PositionsTab : UserControl
    {
        public PositionsTab(TerminalViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel ?? throw new ArgumentNullException(nameof(viewModel));
        }

        public PositionsTab()
        {
            InitializeComponent();
            // When created without parameters, rely on inherited DataContext
        }
    }
}