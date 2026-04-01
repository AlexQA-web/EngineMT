using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace OsEngine.Ui.New.Converters
{
    public class PnlToColorConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is decimal pnl)
            {
                if (pnl > 0)
                    return new SolidColorBrush(Color.FromArgb(0xFF, 0x00, 0xB0, 0x50)); // Зелёный
                else if (pnl < 0)
                    return new SolidColorBrush(Color.FromArgb(0xFF, 0xFF, 0x44, 0x44)); // Красный
                else
                    return new SolidColorBrush(Color.FromArgb(0xFF, 0xA0, 0xA0, 0xA0)); // Серый
            }
            
            if (value is double pnlDouble)
            {
                if (pnlDouble > 0)
                    return new SolidColorBrush(Color.FromArgb(0xFF, 0x00, 0xB0, 0x50)); // Зелёный
                else if (pnlDouble < 0)
                    return new SolidColorBrush(Color.FromArgb(0xFF, 0xFF, 0x44, 0x44)); // Красный
                else
                    return new SolidColorBrush(Color.FromArgb(0xFF, 0xA0, 0xA0, 0xA0)); // Серый
            }

            return new SolidColorBrush(Color.FromArgb(0xFF, 0xA0, 0xA0, 0xA0)); // Серый по умолчанию
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}