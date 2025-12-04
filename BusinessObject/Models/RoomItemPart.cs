using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Models
{
    public class RoomItemPart
    {
        public Guid RoomItemPartId { get; set; }
        public Guid RoomItemId { get; set; }
        public string Name { get; set; } = default!;
        public string? SubName { get; set; }
        public string RoomItemType { get; set; } = default!;
        public float? MaxSubItem { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public RoomItem RoomItem { get; set; } = default!;
        public ICollection<RoomItemPartInRoom> PartInRooms { get; set; } = new List<RoomItemPartInRoom>();
    }
}
