using System;
using System.Globalization;
using System.Windows;
using System.Windows.Data;

namespace OsEngine.Ui.New.Converters
{
    public class ChartTypeToVisibilityConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null || parameter == null)
                return Visibility.Collapsed;

            string chartType = value.ToString();
            string targetChartType = parameter.ToString();

            return chartType == targetChartType ? Visibility.Visible : Visibility.Collapsed;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}