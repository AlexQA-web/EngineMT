using System;
using System.Windows.Controls;
using OsEngine.Ui.New.ViewModels;

namespace OsEngine.Ui.New.Views.Panels.Tabs
{
    public partial class LogTab : UserControl
    {
        public LogTab(TerminalViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel ?? throw new ArgumentNullException(nameof(viewModel));
        }

        public LogTab()
        {
            InitializeComponent();
            // When created without parameters, rely on inherited DataContext
        }
    }
}