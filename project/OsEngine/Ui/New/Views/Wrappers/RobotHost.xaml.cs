/*
 * Your rights to use code governed by this license http://o-s-a.net/license_simple_engine.pdf
 * Ваши права на использование кода регулируются данной лицензией http://o-s-a.net/license_simple_engine.pdf
 */

using System.Windows.Controls;
using OsEngine.OsTrader.Gui;

namespace OsEngine.Ui.New.Views.Wrappers
{
    /// <summary>
    /// Прокси-обёртка для RobotUi (WPF Window).
    /// Не использует WindowsFormsHost, т.к. RobotUi - это WPF Window.
    /// Открывает RobotUi через .Show() как отдельное окно.
    /// </summary>
    public partial class RobotHost : UserControl
    {
        private RobotUi _robotUi;

        public RobotHost()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Показать окно RobotUi.
        /// </summary>
        public void ShowDialog()
        {
            if (_robotUi == null || !_robotUi.IsLoaded)
            {
                _robotUi = new RobotUi();
            }

            _robotUi.Show();
            _robotUi.Activate();
        }

        /// <summary>
        /// Освободить ресурсы.
        /// </summary>
        public void Dispose()
        {
            if (_robotUi != null)
            {
                _robotUi.Close();
                _robotUi = null;
            }
        }
    }
}
