/*
 * Your rights to use code governed by this license http://o-s-a.net/license_simple_engine.pdf
 * Ваши права на использование кода регулируются данной лицензией http://o-s-a.net/license_simple_engine.pdf
*/

using System.Windows.Controls;
using OsEngine.Charts.CandleChart;
using OsEngine.Entity;

namespace OsEngine.Ui.New.Views.Wrappers
{
    /// <summary>
    /// Обёртка для WinFormsChartPainter (WinForms Chart).
    /// Использует WindowsFormsHost для интеграции WinForms Chart в WPF.
    /// WinFormsChartPainter уже создаёт WindowsFormsHost программно,
    /// поэтому здесь мы просто предоставляем контейнер.
    /// </summary>
    public partial class ChartHost : UserControl
    {
        private WinFormsChartPainter _chartPainter;

        public ChartHost()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Инициализировать график для указанного робота.
        /// </summary>
        /// <param name="robotName">Имя робота</param>
        /// <param name="startProgram">Программа запуска</param>
        public void InitializeChart(string robotName, StartProgram startProgram)
        {
            if (_chartPainter != null)
            {
                _chartPainter.StopPaint();
                _chartPainter.Delete();
            }

            _chartPainter = new WinFormsChartPainter(robotName, startProgram);
            
            // WinFormsChartPainter создаёт WindowsFormsHost программно
            // и размещает его в переданном Grid
            // Здесь мы просто предоставляем контейнер
        }

        /// <summary>
        /// Получить экземпляр WinFormsChartPainter.
        /// </summary>
        public WinFormsChartPainter GetChartPainter()
        {
            return _chartPainter;
        }

        /// <summary>
        /// Остановить прорисовку графика.
        /// </summary>
        public void StopPaint()
        {
            _chartPainter?.StopPaint();
        }

        /// <summary>
        /// Освободить ресурсы.
        /// </summary>
        public void Dispose()
        {
            if (_chartPainter != null)
            {
                _chartPainter.StopPaint();
                _chartPainter.Delete();
                _chartPainter = null;
            }
        }
    }
}
