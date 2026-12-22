// ממיר לתצוגה: קובע צבע לפי סטטוס החפץ (ירוק לזמין, אפור לנמסר).
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace MiniProject.Converters
{
    public class ItemStatusToColorConverter : IValueConverter
    {
        // "Available" מחזיר ירוק, כל סטטוס אחר מחזיר אפור
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if(value is string status && status == "Available")
                return Color.FromArgb("#2E7D32");   

            return Color.FromArgb("#9E9E9E");       
        }

        // המרה הפוכה לא נדרשת (תצוגה בלבד)
        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
