using System;
using System.Globalization;
using System.Windows.Data;

namespace ParamValueSum.Converters {
  public class RoundConverter : IMultiValueConverter {
    public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture) {
      if (values[0] is double value && values[1] is int digits) {
        return Math.Round(value, digits).ToString();
      }
      return values[0].ToString() ?? "";
    }

    public object[] ConvertBack(object value, Type[] targetTypes, object parameter,
                                CultureInfo culture) {
      throw new NotImplementedException();
    }
  }
}
