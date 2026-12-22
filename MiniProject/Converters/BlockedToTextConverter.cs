// ממיר לתצוגה: הופך את הערך IsBlocked של משתמש לטקסט "חסום" / "פעיל".
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace MiniProject.Converters
{
    public class BlockedToTextConverter : IValueConverter
    {
        // true מחזיר "חסום", כל ערך אחר מחזיר "פעיל"
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            if (value is bool isBlocked && isBlocked)
                return "חסום";

            return "פעיל";
        }

        // המרה הפוכה לא נדרשת (תצוגה בלבד)
        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
