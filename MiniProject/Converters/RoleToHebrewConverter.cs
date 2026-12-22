// ממיר לתצוגה: מתרגם את התפקיד באנגלית (כפי שנשמר ב-DB) לשם בעברית.
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace MiniProject.Converters
{
    public class RoleToHebrewConverter : IValueConverter
    {
        // מחזיר את שם התפקיד בעברית, או מחרוזת ריקה לערך לא מוכר
        public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            string? role = value as string;

            switch (role)
            {
                case "Donor":
                    return "מוסר";
                case "Receiver":
                    return "מקבל";
                case "Organization":
                    return "עמותה";
                default:
                    return string.Empty;
            }
        }

        // המרה הפוכה לא נדרשת (תצוגה בלבד)
        public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}
