using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.Models
{
    public class RoomItemInRoom
    {
        public Guid RoomItemInRoomId { get; set; }
        public Guid RoomId { get; set; }
        public Guid RoomItemId { get; set; }
        public float? X { get; set; }
        public float? Y { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public Room Room { get; set; } = default!;
        public RoomItem RoomItem { get; set; } = default!;
        public ICollection<RoomItemPartInRoom> PartsInRoom { get; set; } = new List<RoomItemPartInRoom>();
    }

}
