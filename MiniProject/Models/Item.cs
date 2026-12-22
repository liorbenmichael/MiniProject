// מודל של חפץ שנמסר לתרומה.
// נשמר בטבלת Items ומקושר לקטגוריה ולתורם.
using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace MiniProject.Models
{
    [Table("Items")]
    public class Item: BaseEntity
    {
        // כותרת החפץ – חובה, עד 60 תווים
        [NotNull,MaxLength(60)]
        public string Title { get; set; } = string.Empty;
        // תיאור חופשי של החפץ
        [MaxLength(300)]
        public string Description { get; set; } = string.Empty;
        // מזהה הקטגוריה שהחפץ שייך אליה
        [Indexed]
        public int CategoryId { get; set; }
        // מזהה המשתמש (התורם) שהעלה את החפץ
        [Indexed]
        public int DonorId { get; set; }
        // סטטוס החפץ: זמין או נמסר
        [NotNull]
        public string Status { get; set; } = "Available";//Available - Delivered
        // מועד המסירה (ריק כל עוד החפץ זמין)
        public DateTime? DeliveredAt { get; set; }
        // שם הקטגוריה לתצוגה בלבד – לא נשמר ב-DB
        [Ignore]
        public string CategoryName { get; set; } = string.Empty;
    }
}
