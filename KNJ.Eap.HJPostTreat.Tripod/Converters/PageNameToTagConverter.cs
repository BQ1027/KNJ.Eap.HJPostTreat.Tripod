using System;
using System.Globalization;
using System.Windows.Data;

namespace KNJ.Eap.HJPostTreat.Tripod.Converters
{
    /// <summary>
    /// 将当前页面名称和按钮参数比较，返回 "Selected" 或 null
    /// </summary>
    public class PageNameToTagConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length == 2 && values[0] is string currentPage && values[1] is string buttonPage)
            {
                return currentPage == buttonPage ? "Selected" : null;
            }
            return null;
        }

        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
