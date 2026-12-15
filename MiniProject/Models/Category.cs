using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace MiniProject.Models
{
    [Table("Categories")]
    public class Category: BaseEntity
    {
        [NotNull,Unique,MaxLength(50)]
        public string Name {  get; set; } = string.Empty;
    }
}
