// מודל של משתמש באפליקציה (תורם / נזקק / עמותה).
// נשמר בטבלת Users.
using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace MiniProject.Models
{
    [Table("Users")]
    public class User: BaseEntity
    {
        // שם משתמש – חובה וייחודי
        [NotNull,Unique,MaxLength(30)]
        public string UserName { get; set; } = string.Empty;
        // כתובת מייל – חובה וייחודית
        [NotNull, Unique, MaxLength(100)]
        public string Email { get; set; } = string.Empty;
        // סיסמת המשתמש
        [NotNull]
        public string Password { get; set; } = string.Empty;
        // תפקיד המשתמש במערכת
        [NotNull]
        public string Role { get; set; } = "Donor";//ערכים אפשריים יהיו תורם נזקק ועמותה, כאשר תורם מוגדר כרגע בתור ברירת מחדל 
        // האם המשתמש חסום ע"י העמותה
        public bool IsBlocked { get; set; } = false;
    }
}
