using System;
using System.Windows.Controls;
using System.Collections.Generic;
using OsEngine.Candles;
using OsEngine.Entity;
using ScottPlot;

namespace OsEngine.Ui.New.Views.Panels
{
    /// <summary>
    /// Логика взаимодействия для SimpleChartPanel.xaml
    /// </summary>
    public partial class SimpleChartPanel : UserControl
    {
        private readonly ScottPlot.WPF.WpfPlot _wpfPlot;
        private readonly Plot _plot;
        private readonly ScottPlot.Plottables.Scatter _scatterPlot;
        private readonly ViewModels.ChartViewModel _viewModel;

        public SimpleChartPanel(ViewModels.ChartViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
            _viewModel = viewModel;

            _wpfPlot = ScatterPlot;
            _plot = _wpfPlot.Plot;
            
            // Настройка стиля графика для ScottPlot 5
            _plot.FigureBackground.Color = ScottPlot.Color.FromHex("#1E1E2E");
            _plot.DataBackground.Color = ScottPlot.Color.FromHex("#2D2D3D");
            
            _plot.ShowGrid();
            
            // Для простоты используем обычный график вместо свечей
            // ScottPlot может не иметь готового компонента для свечей в этой версии
            _scatterPlot = _plot.Add.Scatter(xs: new double[] { }, ys: new double[] { });
            
            // Обновление данных
            UpdateChartData();
        }

        private void UpdateChartData()
        {
            // Здесь должна быть логика получения данных свечей из ViewModel
            // и обновления графика
            
            // Пример: генерация тестовых данных
            var (xs, ys) = GenerateTestData();
            
            // Обновление данных на графике
            // В ScottPlot 5 Xs и Ys - readonly, нужно использовать Clear() и Add.Scatter()
            _plot.Clear();
            _plot.Add.Scatter(xs, ys);
            
            // Автоматическое масштабирование
            _plot.Axes.AutoScale();
            
            // Обновление отображения
            _wpfPlot.Refresh();
        }

        private (double[], double[]) GenerateTestData()
        {
            var xs = new List<double>();
            var ys = new List<double>();
            var random = new Random();
            double y = 100;

            for (int i = 0; i < 50; i++)
            {
                xs.Add(i);
                y += (random.NextDouble() - 0.5) * 5; // небольшие изменения
                ys.Add(y);
            }

            return (xs.ToArray(), ys.ToArray());
        }

        // Метод для обновления графика при изменении параметров
        public void UpdateChart(string newSecurityName = null, string newTimeFrame = null)
        {
            UpdateChartData();
        }
    }
}