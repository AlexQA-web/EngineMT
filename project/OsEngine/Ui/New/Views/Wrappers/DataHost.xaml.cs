/*
 * Your rights to use code governed by this license http://o-s-a.net/license_simple_engine.pdf
 * Ваши права на использование кода регулируются данной лицензией http://o-s-a.net/license_simple_engine.pdf
 */

using System.Windows.Controls;
using OsEngine.OsData;

namespace OsEngine.Ui.New.Views.Wrappers
{
    /// <summary>
    /// Прокси-обёртка для OsDataUi (WPF Window).
    /// Не использует WindowsFormsHost, т.к. OsDataUi - это WPF Window.
    /// Открывает OsDataUi через .Show() как отдельное окно.
    /// </summary>
    public partial class DataHost : UserControl
    {
        private OsDataUi _osDataUi;

        public DataHost()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Показать окно OsDataUi.
        /// </summary>
        public void ShowDialog()
        {
            if (_osDataUi == null || !_osDataUi.IsLoaded)
            {
                _osDataUi = new OsDataUi();
            }

            _osDataUi.Show();
            _osDataUi.Activate();
        }

        /// <summary>
        /// Освободить ресурсы.
        /// </summary>
        public void Dispose()
        {
            if (_osDataUi != null)
            {
                _osDataUi.Close();
                _osDataUi = null;
            }
        }
    }
}
