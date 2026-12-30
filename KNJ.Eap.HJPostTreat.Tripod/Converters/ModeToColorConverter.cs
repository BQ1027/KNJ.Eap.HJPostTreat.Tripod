using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Media;

namespace KNJ.Eap.HJPostTreat.Tripod.Converters
{
    public class ModeToColorConverter : IMultiValueConverter
    {
        public object Convert(object[] values, Type targetType, object parameter, CultureInfo culture)
        {
            if (values.Length != 2) return Brushes.Transparent;

            string currentMode = values[0] as string;  // CurrentMode
            string buttonMode = values[1] as string;   // 按钮的模式名

            if (currentMode == buttonMode)
                return new SolidColorBrush(Color.FromRgb(0x50,0xA0,0xFF)); // 蓝色
            else
                return new SolidColorBrush(Colors.Transparent);
        }
        public object[] ConvertBack(object value, Type[] targetTypes, object parameter, CultureInfo culture)
        {
            // 不需要反向转换，因为按钮颜色不会反向影响 CurrentMode
            throw new NotImplementedException();
        }
    }
}
