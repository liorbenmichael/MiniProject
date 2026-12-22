// הגדרות קבועות של מסד הנתונים המקומי (SQLite).
// שם הקובץ, מצב הפתיחה והנתיב שבו הוא נשמר במכשיר.
using SQLite;
using System;
using System.Collections.Generic;
using System.Text;

namespace MiniProject
{
    internal class DBSettings
    {
        // שם קובץ מסד הנתונים
        public const string DatabaseFilename = "DonationsProj.db";
        // אפשרויות פתיחה: קריאה/כתיבה, יצירה אם לא קיים, ומטמון משותף
        public const SQLiteOpenFlags Flags = SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache;
        // הנתיב המלא לקובץ בתיקיית הנתונים של האפליקציה
        public static string DatabasePath => Path.Combine(FileSystem.AppDataDirectory, DatabaseFilename);
    }
}
