using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Models
{
    [Table("RoomItem")]
    public class RoomItem
    {
        public Guid RoomItemId { get; set; }
        public string Item { get; set; } = default!;
        public string? SubName { get; set; }
        public string RoomType { get; set; } = default!;
        public float? DefaultX { get; set; }
        public float? DefaultY { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public ICollection<RoomItemPart> Parts { get; set; } = new List<RoomItemPart>();
        public ICollection<RoomItemInRoom> InRooms { get; set; } = new List<RoomItemInRoom>();
    }
}
