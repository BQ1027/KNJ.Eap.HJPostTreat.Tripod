using System;
using System.Globalization;
using System.Windows.Data;

namespace KNJ.Eap.HJPostTreat.Tripod.Converters
{
    /// <summary>
    /// 布尔值取反转换器（true→false, false→true）
    /// </summary>
    public class InverseBoolConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
            => value is bool b ? !b : value;

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => value is bool b ? !b : value;
    }
}
