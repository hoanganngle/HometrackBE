using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Models
{
    public class SubItemInRoom
    {
        public Guid SubItemInRoomId { get; set; }
        public Guid RoomItemPartInRoomId { get; set; }
        public Guid SubItemId { get; set; }
        public string Name { get; set; } = default!;
        public string? ImageUrl { get; set; }
        public string? Color { get; set; } // override
        public string? State { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public RoomItemPartInRoom RoomItemPartInRoom { get; set; } = default!;
        public SubItem SubItem { get; set; } = default!;
    }
}
