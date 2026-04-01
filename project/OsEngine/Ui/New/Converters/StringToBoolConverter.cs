using System;
using System.Globalization;
using System.Windows.Data;

namespace OsEngine.Ui.New.Converters
{
    /// <summary>
    /// Конвертер для преобразования строки в булевое значение и обратно.
    /// Используется для RadioButton'ов, связанных с одной строковой переменной.
    /// </summary>
    public class StringToBoolConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null || parameter == null)
                return false;

            string stringValue = value.ToString();
            string parameterValue = parameter.ToString();

            return stringValue.Equals(parameterValue, StringComparison.OrdinalIgnoreCase);
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value == null || parameter == null)
                return null;

            bool boolValue = (bool)value;
            string parameterValue = parameter.ToString();

            if (boolValue)
                return parameterValue;

            // Если значение false, возвращаем null или текущее значение, чтобы не перезаписывать
            return Binding.DoNothing;
        }
    }
}