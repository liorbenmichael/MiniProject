// מחלקת עזר לסטטיסטיקות: שם + כמות.
// משמשת בדשבורד (למשל: כמה חפצים בכל קטגוריה). לא טבלה ב-DB.
using System;
using System.Collections.Generic;
using System.Text;

namespace MiniProject.Models
{
    public class NameCount
    {
        // השם שמוצג (למשל שם קטגוריה)
        public string Name {  get; set; } = string.Empty;
        // הכמות המתאימה לשם
        public int Count { get; set; }
    }
}
