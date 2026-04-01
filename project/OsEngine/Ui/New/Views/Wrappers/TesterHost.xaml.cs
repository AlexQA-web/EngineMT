/*
 * Your rights to use code governed by this license http://o-s-a.net/license_simple_engine.pdf
 * Ваши права на использование кода регулируются данной лицензией http://o-s-a.net/license_simple_engine.pdf
*/

using System.Windows.Controls;
using OsEngine.Logging;
using OsEngine.Market.Servers.Tester;

namespace OsEngine.Ui.New.Views.Wrappers
{
    /// <summary>
    /// Прокси-обёртка для TesterServerUi (WPF Window).
    /// Не использует WindowsFormsHost, т.к. TesterServerUi - это WPF Window.
    /// Открывает TesterServerUi через .Show() как отдельное окно.
    /// </summary>
    public partial class TesterHost : UserControl
    {
        private TesterServerUi _testerServerUi;

        public TesterHost()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Показать окно TesterServerUi.
        /// </summary>
        /// <param name="server">Сервер тестирования</param>
        /// <param name="log">Лог</param>
        public void ShowDialog(TesterServer server, Log log)
        {
            if (_testerServerUi == null || !_testerServerUi.IsLoaded)
            {
                _testerServerUi = new TesterServerUi(server, log);
            }

            _testerServerUi.Show();
            _testerServerUi.Activate();
        }

        /// <summary>
        /// Освободить ресурсы.
        /// </summary>
        public void Dispose()
        {
            if (_testerServerUi != null)
            {
                _testerServerUi.Close();
                _testerServerUi = null;
            }
        }
    }
}
