using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Models
{
    public class RoomItemPartInRoom
    {
        public Guid RoomItemPartInRoomId { get; set; }
        public Guid RoomItemInRoomId { get; set; }
        public Guid RoomItemPartId { get; set; }
        public string Name { get; set; } = default!;
        public string? SubName { get; set; }
        public string? State { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public RoomItemInRoom RoomItemInRoom { get; set; } = default!;
        public RoomItemPart RoomItemPart { get; set; } = default!;
        public ICollection<SubItemInRoom> SubItemsInRoom { get; set; } = new List<SubItemInRoom>();
    }
}
