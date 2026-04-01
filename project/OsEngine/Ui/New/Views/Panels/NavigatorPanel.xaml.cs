using System.Windows.Controls;
using OsEngine.Ui.New.ViewModels;

namespace OsEngine.Ui.New.Views.Panels
{
    /// <summary>
    /// Логика взаимодействия для NavigatorPanel.xaml
    /// </summary>
    public partial class NavigatorPanel : UserControl
    {
        public NavigatorPanel(NavigatorViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
        }
    }
}
