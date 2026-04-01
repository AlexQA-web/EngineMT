using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms.Integration;
using System.Windows.Shapes;
using System.Windows.Threading;
using OsEngine.Charts.CandleChart;
using ScottPlot.WPF;
namespace OsEngine.Ui.New.Views.Panels
{
    /// <summary>
    /// ChartCandleMaster управляет хостом сам через StartPaint().
    /// XAML должен содержать:
    ///   <Grid x:Name="ChartGrid">
    ///     <WindowsFormsHost x:Name="ChartHost" />
    ///     <Rectangle x:Name="ChartRectangle" />
    ///   </Grid>
    ///
    /// Также XAML содержит:
    ///   <wpf:WpfPlot x:Name="ScatterPlot" />
    /// </summary>
    public partial class ChartPanel : UserControl
    {
        private ViewModels.ChartViewModel _viewModel;
        private ChartCandleMaster _chartCandleMaster;
        private WpfPlot _scatterPlot;
        
        // Для ограничения частоты обновлений (максимум 60 FPS)
        private DateTime _lastUpdate = DateTime.MinValue;
        private const int _minUpdateIntervalMs = 16; // ~60 FPS (1000ms / 60 ≈ 16.67ms)

        public ChartPanel(ViewModels.ChartViewModel viewModel)
        {
            InitializeComponent();
            DataContext = viewModel;
            _viewModel = viewModel;

            _viewModel.PropertyChanged += ViewModel_PropertyChanged;

            // Получаем ссылку на ScottPlot элемент из XAML
            _scatterPlot = this.FindName("ScatterPlot") as WpfPlot;

            InitializeChart();
        }

        private void InitializeChart()
        {
            // Определяем текущий тип графика
            string chartType = _viewModel.ChartType;

            if (chartType == "WinForms")
            {
                // Инициализируем WinForms график
                _chartCandleMaster = _viewModel.GetChartCandleMaster();
                if (_chartCandleMaster == null) return;

                // StartPaint принимает Grid, WindowsFormsHost, Rectangle — все из XAML.
                // ChartCandleMaster сам размещает WinFormsChartPainter внутри хоста.
                _chartCandleMaster.StartPaint(ChartGrid, ChartHost, ChartRectangle);
            }
            else if (chartType == "ScottPlot")
            {
                // Инициализируем ScottPlot график
                InitializeScottPlot();
            }
        }

        private void InitializeScottPlot()
        {
            if (_scatterPlot == null) return;

            // Пример простого графика для демонстрации
            double[] xs = { 1, 2, 3, 4, 5 };
            double[] ys = { 1, 4, 2, 5, 3 };

            // В ScottPlot 5 Xs и Ys - readonly, нужно использовать Clear() и Add.Scatter()
            _scatterPlot.Plot.Clear();
            _scatterPlot.Plot.Add.Scatter(xs, ys);
            _scatterPlot.Refresh();
        }

        private void UpdateScottPlotSafely(Action updateAction)
        {
            // Ограничение частоты обновлений (максимум 60 FPS)
            TimeSpan elapsed = DateTime.Now - _lastUpdate;
            if (elapsed.TotalMilliseconds < _minUpdateIntervalMs)
                return;

            _lastUpdate = DateTime.Now;

            // Обновление через Dispatcher для потокобезопасности
            Dispatcher.InvokeAsync(() =>
            {
                if (_scatterPlot != null)
                {
                    // Обновляем график безопасно
                    updateAction?.Invoke();
                    _scatterPlot.Refresh();
                }
            });
        }
        private void StopChart()
        {
            _chartCandleMaster?.StopPaint();
        }

        private void ViewModel_PropertyChanged(object sender,
            System.ComponentModel.PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(_viewModel.ChartType))
            {
                // При смене типа графика останавливаем текущий и инициализируем новый
                StopChart();
                
                // Очищаем ScottPlot если он был активен
                if (_scatterPlot != null && _viewModel.ChartType == "WinForms")
                {
                    _scatterPlot.Plot.Clear();
                    _scatterPlot.Refresh();
                }
                
                InitializeChart();
            }
            else if (e.PropertyName == nameof(_viewModel.SecurityName))
            {
                // При смене инструмента пересоздаем график
                StopChart();
                
                if (_scatterPlot != null)
                {
                    _scatterPlot.Plot.Clear();
                    _scatterPlot.Refresh();
                }
                
                InitializeChart();
            }
        }

        protected override void OnVisualParentChanged(
            System.Windows.DependencyObject oldParent)
        {
            base.OnVisualParentChanged(oldParent);

            if (this.Parent == null)
            {
                StopChart();
                _viewModel.PropertyChanged -= ViewModel_PropertyChanged;
            }
        }
    }
}
