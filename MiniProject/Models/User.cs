using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace MiniProject.Models
{
    [Table("Users")]
    public class User: BaseEntity
    {
        [NotNull,Unique,MaxLength(30)]
        public string UserName { get; set; } = string.Empty;
        [NotNull, Unique, MaxLength(100)]
        public string Email { get; set; } = string.Empty;
        [NotNull]
        public string Password { get; set; } = string.Empty;
        [NotNull]
        public string Role { get; set; } = "Donor";//ערכים אפשריים יהיו תורם נזקק ועמותה, כאשר תורם מוגדר כרגע בתור ברירת מחדל 
        public bool IsBlocked { get; set; } = false;
    }
}
