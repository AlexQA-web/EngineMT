/*
 * Your rights to use code governed by this license http://o-s-a.net/license_simple_engine.pdf
 * Ваши права на использование кода регулируются данной лицензией http://o-s-a.net/license_simple_engine.pdf
*/

using System.Windows.Controls;
using OsEngine.OsOptimizer;

namespace OsEngine.Ui.New.Views.Wrappers
{
    /// <summary>
    /// Прокси-обёртка для OptimizerUi (WPF Window).
    /// Не использует WindowsFormsHost, т.к. OptimizerUi - это WPF Window.
    /// Открывает OptimizerUi через .Show() как отдельное окно.
    /// </summary>
    public partial class OptimizerHost : UserControl
    {
        private OptimizerUi _optimizerUi;

        public OptimizerHost()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Показать окно OptimizerUi.
        /// </summary>
        public void ShowDialog()
        {
            if (_optimizerUi == null || !_optimizerUi.IsLoaded)
            {
                _optimizerUi = new OptimizerUi();
            }

            _optimizerUi.Show();
            _optimizerUi.Activate();
        }

        /// <summary>
        /// Освободить ресурсы.
        /// </summary>
        public void Dispose()
        {
            if (_optimizerUi != null)
            {
                _optimizerUi.Close();
                _optimizerUi = null;
            }
        }
    }
}
