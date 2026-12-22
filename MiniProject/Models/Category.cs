// מודל של קטגוריית חפצים (למשל: ריהוט, ביגוד).
// נשמר בטבלת Categories.
using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace MiniProject.Models
{
    [Table("Categories")]
    public class Category: BaseEntity
    {
        // שם הקטגוריה – חובה, ייחודי, עד 50 תווים
        [NotNull,Unique,MaxLength(50)]
        public string Name {  get; set; } = string.Empty;
    }
}
