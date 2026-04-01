/*
 * Your rights to use code governed by this license http://o-s-a.net/license_simple_engine.pdf
 * Ваши права на использование кода регулируются данной лицензией http://o-s-a.net/license_simple_engine.pdf
*/

using System.Windows.Controls;
using OsEngine.Market;

namespace OsEngine.Ui.New.Views.Wrappers
{
    /// <summary>
    /// Прокси-обёртка для ServerMasterUi (WPF Window).
    /// Не использует WindowsFormsHost, т.к. ServerMasterUi - это WPF Window.
    /// Открывает ServerMasterUi через .Show() как отдельное окно.
    /// </summary>
    public partial class ServerMasterHost : UserControl
    {
        private ServerMasterUi _serverMasterUi;

        public ServerMasterHost()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Показать окно ServerMasterUi.
        /// Вызывается из кнопки "Подключиться" в тулбаре.
        /// </summary>
        public void ShowDialog()
        {
            if (_serverMasterUi == null || !_serverMasterUi.IsLoaded)
            {
                _serverMasterUi = new ServerMasterUi(false);
            }

            _serverMasterUi.Show();
            _serverMasterUi.Activate();
        }

        /// <summary>
        /// Освободить ресурсы.
        /// </summary>
        public void Dispose()
        {
            if (_serverMasterUi != null)
            {
                _serverMasterUi.Close();
                _serverMasterUi = null;
            }
        }
    }
}
