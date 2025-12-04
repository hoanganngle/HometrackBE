using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessObject.DTO.RoomItemInRoom
{
    public class RoomItemInRoomToolDto
    {
        public Guid RoomItemInRoomId { get; set; }
        public Guid RoomItemId { get; set; }
        public string Name { get; set; } = "";
        public string? SubName { get; set; }
        public float? X { get; set; }
        public float? Y { get; set; }
    }

}
