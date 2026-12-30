using System;
using System.Globalization;
using System.Windows.Data;
using System.Windows.Media;

namespace KNJ.Eap.HJPostTreat.Tripod.Converters
{
    public class StatusToColorConverter : IValueConverter
    {
        private static readonly LinearGradientBrush ConnectedBrush = new LinearGradientBrush
        {
            StartPoint = new System.Windows.Point(0.5, 0),
            EndPoint = new System.Windows.Point(0.5, 1),
            GradientStops = new GradientStopCollection
            {
                new GradientStop(Color.FromRgb(255, 249, 196), 0),
                new GradientStop(Color.FromRgb(255, 183, 77), 0.5),
                new GradientStop(Color.FromRgb(245, 124, 0), 1)
            }
        };

        private static readonly LinearGradientBrush AlarmBrush = new LinearGradientBrush
        {
            StartPoint = new System.Windows.Point(0.5, 0),
            EndPoint = new System.Windows.Point(0.5, 1),
            GradientStops = new GradientStopCollection
            {
                new GradientStop(Color.FromRgb(255, 205, 210), 0),
                new GradientStop(Color.FromRgb(239, 83, 80), 0.5),
                new GradientStop(Color.FromRgb(198, 40, 40), 1)
            }
        };

        private static readonly LinearGradientBrush DisconnectedBrush = new LinearGradientBrush
        {
            StartPoint = new System.Windows.Point(0.5, 0),
            EndPoint = new System.Windows.Point(0.5, 1),
            GradientStops = new GradientStopCollection
            {
                new GradientStop(Color.FromRgb(227, 242, 253), 0),
                new GradientStop(Color.FromRgb(100, 181, 246), 0.5),
                new GradientStop(Color.FromRgb(25, 118, 210), 1)
            }
        };

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            if (value is string status)
            {
                return status switch
                {
                    "CONNECT" => ConnectedBrush,
                    "RUN" => ConnectedBrush,
                    "IDLE" => ConnectedBrush,
                    "ALARM" => AlarmBrush,
                    _ => DisconnectedBrush
                };
            }
            return DisconnectedBrush;
        }


        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
