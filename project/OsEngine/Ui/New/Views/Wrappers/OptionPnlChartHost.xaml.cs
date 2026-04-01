/*
 * Your rights to use code governed by this license http://o-s-a.net/license_simple_engine.pdf
 * Ваши права на использование кода регулируются данной лицензией http://o-s-a.net/license_simple_engine.pdf
 */

using System.Windows.Controls;
using OsEngine.OsTrader.Panels.Tab;
using static OsEngine.OsTrader.Panels.Tab.BotTabOptions;

namespace OsEngine.Ui.New.Views.Wrappers
{
    /// <summary>
    /// Обёртка для OptionPnlChartUi (WinForms Form).
    /// Использует WindowsFormsHost для интеграции WinForms Form в WPF.
    /// </summary>
    public partial class OptionPnlChartHost : UserControl
    {
        private OptionPnlChartUi _optionPnlChartUi;

        public OptionPnlChartHost()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Инициализировать график PnL для опциона.
        /// </summary>
        /// <param name="optionData">Данные опциона</param>
        /// <param name="uaData">Данные базового актива</param>
        public void InitializeChart(OptionDataRow optionData, UnderlyingAssetDataRow uaData)
        {
            if (_optionPnlChartUi != null)
            {
                _optionPnlChartUi.Close();
            }

            _optionPnlChartUi = new OptionPnlChartUi(optionData, uaData);
            WinFormsHostChart.Child = _optionPnlChartUi;
        }

        /// <summary>
        /// Освободить ресурсы.
        /// </summary>
        public void Dispose()
        {
            if (_optionPnlChartUi != null)
            {
                _optionPnlChartUi.Close();
                _optionPnlChartUi = null;
            }
        }
    }
}
