using System;
using System.Collections.Generic;
using System.Text;
using SQLite;

namespace MiniProject.Models
{
    [Table("Items")]
    public class Item: BaseEntity
    {
        [NotNull,MaxLength(60)]
        public string Title { get; set; } = string.Empty;
        [MaxLength(300)]
        public string Description { get; set; } = string.Empty;
        [Indexed]
        public int CategoryId { get; set; }
        [Indexed]
        public int DonorId { get; set; }
        [NotNull]
        public string Status { get; set; } = "Available";//Available - Delivered
        public DateTime? DeliveredAt { get; set; }
        [Ignore]
        public string CategoryName { get; set; } = string.Empty;
    }
}
