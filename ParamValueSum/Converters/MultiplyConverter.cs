using System;
using System.Globalization;
using System.Windows.Data;

namespace ParamValueSum.Converters {
  public class MultiplyConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
      if (values[0] is double value && values[1] is double multiplier && values[2] is int roundBy) {
        return (Math.Round(value, roundBy) * multiplier).ToString();
      }
      return 0.0;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
