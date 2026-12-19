using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace MiniProject.Converters
{
    public class BlockedToTextConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is bool isBlocked && isBlocked)
                return "חסום";

            return "פעיל";
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
