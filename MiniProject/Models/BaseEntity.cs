using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace MiniProject.Models
{
    public abstract class BaseEntity
    {
        [PrimaryKey,AutoIncrement]
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
