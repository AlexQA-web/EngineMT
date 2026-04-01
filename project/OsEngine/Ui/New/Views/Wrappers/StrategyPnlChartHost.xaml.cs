/*
 * Your rights to use code governed by this license http://o-s-a.net/license_simple_engine.pdf
 * Ваши права на использование кода регулируются данной лицензией http://o-s-a.net/license_simple_engine.pdf
 */

using System.Collections.Generic;
using System.Windows.Controls;
using OsEngine.OsTrader.Panels.Tab;
using static OsEngine.OsTrader.Panels.Tab.BotTabOptions;

namespace OsEngine.Ui.New.Views.Wrappers
{
    /// <summary>
    /// Обёртка для StrategyPnlChartUi (WinForms Form).
    /// Использует WindowsFormsHost для интеграции WinForms Form в WPF.
    /// </summary>
    public partial class StrategyPnlChartHost : UserControl
    {
        private StrategyPnlChartUi _strategyPnlChartUi;

        public StrategyPnlChartHost()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Инициализировать график PnL для стратегии.
        /// </summary>
        /// <param name="strategyLegs">Ноги стратегии</param>
        /// <param name="uaData">Данные базового актива</param>
        public void InitializeChart(List<OptionDataRow> strategyLegs, UnderlyingAssetDataRow uaData)
        {
            if (_strategyPnlChartUi != null)
            {
                _strategyPnlChartUi.Close();
            }

            _strategyPnlChartUi = new StrategyPnlChartUi(strategyLegs, uaData);
            WinFormsHostChart.Child = _strategyPnlChartUi;
        }

        /// <summary>
        /// Освободить ресурсы.
        /// </summary>
        public void Dispose()
        {
            if (_strategyPnlChartUi != null)
            {
                _strategyPnlChartUi.Close();
                _strategyPnlChartUi = null;
            }
        }
    }
}
