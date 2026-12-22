// מחלקת בסיס לכל הטבלאות במסד הנתונים.
// מכילה את השדות המשותפים לכל ישות: מזהה ותאריך יצירה.
using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace MiniProject.Models
{
    public abstract class BaseEntity
    {
        // מפתח ראשי שנוצר אוטומטית ע"י ה-DB
        [PrimaryKey,AutoIncrement]
        public int Id { get; set; }
        // מועד יצירת הרשומה (ברירת מחדל: עכשיו)
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
