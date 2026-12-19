using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace MiniProject.Converters
{
    public class ItemStatusToColorConverter : IValueConverter
    {
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if(value is string status && status == "Available")
                return Color.FromArgb("#2E7D32");   

            return Color.FromArgb("#9E9E9E");       
        }

        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
