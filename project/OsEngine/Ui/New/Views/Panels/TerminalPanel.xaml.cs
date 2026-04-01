using System;
using System.Windows.Controls;
using OsEngine.Ui.New.ViewModels;

namespace OsEngine.Ui.New.Views.Panels
{
    /// <summary>
    /// Панель Terminal (заглушка).
    /// </summary>
    public partial class TerminalPanel : UserControl
    {
        public TerminalPanel(TerminalViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel ?? throw new ArgumentNullException(nameof(viewModel));
        }
    }
}
